// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// The direct light from the scene's realtime lights, shared by the two
// sensing examples. AnalyticLightSource adds it to a light probe, and
// MeasuredLightSource adds it to what its camera sees, because a light
// has no visible shape of its own: a lamp aimed at the eyes lights the
// face, and a camera at the eyes never sees it.
//
// Common reasons to fork or replace this class in a real project:
//   - Hand it your own list of lights with SetLights. Searching the scene
//     is the part that does not scale.
//   - Replace the occlusion raycasts with visibility your game already
//     tracks.
//
// =====================================================================

using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Lighting
{
	/// <summary>
	/// Gathers the scene's realtime lights and works out how much of their light arrives at a point
	/// facing a given way. Used by <see cref="AnalyticLightSource"/> and <see cref="MeasuredLightSource"/>.
	/// </summary>
	/// <remarks>
	/// This is example code. The result is in the render pipeline's own light units, the same units
	/// a white surface lit by the same light would show on screen, so it adds directly to a light
	/// probe reading or to an averaged camera image. Fully baked lights are left out, since their
	/// light is already in the bake. Nothing here allocates per call except a search of the scene.
	/// </remarks>
	public sealed class RealtimeLightSampler
	{
		private static readonly Vector3 LuminanceWeights = new Vector3(0.2126f, 0.7152f, 0.0722f);

		private readonly List<Light> _lights = new List<Light>();
		private readonly List<float> _visibility = new List<float>();

		private float _nextSearchTime;
		private int _occlusionCursor;
		private bool _occlusionUnchecked;

		/// <summary>How many lights are currently being considered.</summary>
		public int TrackedLightCount => _lights.Count;

		/// <summary>
		/// Whether this sampler searches the scene for lights. Turn it off after calling
		/// <see cref="SetLights"/>.
		/// </summary>
		public bool SearchEnabled { get; set; } = true;

		/// <summary>Only lights on these layers count. Everything by default.</summary>
		public LayerMask LightLayers { get; set; } = ~0;

		/// <summary>Lights that never count, whatever their layer. Null counts every light.</summary>
		/// <remarks>Read, never copied, so changes to the list take effect at the next sample.</remarks>
		public IList<Light> IgnoredLights { get; set; }

		/// <summary>
		/// Whether <paramref name="light"/> counts toward <see cref="Sample"/>: realtime, on one of
		/// <see cref="LightLayers"/>, and not in <see cref="IgnoredLights"/>.
		/// </summary>
		/// <param name="light">The light to test. Null returns false.</param>
		public bool Counts(Light light)
		{
			if (!CountsAsRealtime(light)) return false;
			if ((LightLayers.value & (1 << light.gameObject.layer)) == 0) return false;
			return IgnoredLights == null || !IgnoredLights.Contains(light);
		}

		/// <summary>The light at <paramref name="index"/> in the current list, or null if it was destroyed.</summary>
		/// <param name="index">From 0 to <see cref="TrackedLightCount"/> minus one.</param>
		public Light GetLight(int index) => _lights[index];

		/// <summary>
		/// Whether nothing was found between the light at <paramref name="index"/> and the point the last
		/// time it was checked.
		/// </summary>
		/// <param name="index">From 0 to <see cref="TrackedLightCount"/> minus one.</param>
		public bool IsVisible(int index) => index < _visibility.Count && _visibility[index] > 0f;

		/// <summary>
		/// Replaces the lights this sampler considers and stops it searching for its own.
		/// </summary>
		/// <param name="lights">The lights to consider. Null or empty clears the list.</param>
		public void SetLights(IEnumerable<Light> lights)
		{
			_lights.Clear();
			_visibility.Clear();
			SearchEnabled = false;

			if (lights == null) return;

			foreach (Light light in lights)
			{
				if (light == null) continue;
				_lights.Add(light);
				_visibility.Add(1f);
			}

			_occlusionCursor = 0;
			_occlusionUnchecked = true;
		}

		/// <summary>Makes the next <see cref="Refresh"/> search the scene, whatever its schedule says.</summary>
		public void SearchOnNextRefresh() => _nextSearchTime = 0f;

		/// <summary>
		/// Searches the scene for the nearest lights when the search interval has passed, then checks one
		/// of them for anything standing between it and <paramref name="position"/>.
		/// </summary>
		/// <param name="position">The point the light is measured at, in world space.</param>
		/// <param name="maxLights">The most lights kept, nearest first.</param>
		/// <param name="searchInterval">Seconds between searches of the scene.</param>
		/// <param name="checkOcclusion">Whether to check a light for anything in the way.</param>
		/// <param name="occluders">What counts as blocking light.</param>
		public void Refresh(Vector3 position, int maxLights, float searchInterval,
			bool checkOcclusion, LayerMask occluders)
		{
			if (SearchEnabled && Time.time >= _nextSearchTime)
			{
				_nextSearchTime = Time.time + searchInterval;
				SearchForLights(position, maxLights);
			}

			if (!checkOcclusion) return;

			// a new list is checked all at once. a light taken as clear until its turn came round would
			// shine through whatever blocks it for a few samples after every search, and the character
			// would see a flicker of light each time
			if (_occlusionUnchecked)
			{
				for (int i = 0; i < _lights.Count; i++) StepOcclusion(position, occluders);
				_occlusionUnchecked = false;
				return;
			}

			StepOcclusion(position, occluders);
		}

		/// <summary>
		/// The direct light arriving at <paramref name="position"/> from every light being considered,
		/// weighted by the direction it arrives from.
		/// </summary>
		/// <param name="position">The point the light is measured at, in world space.</param>
		/// <param name="forward">The way the measurement faces, a unit vector.</param>
		/// <param name="facingBias">
		/// From 0 to 1. 0 counts light from every direction equally, 1 counts it by how squarely it
		/// arrives from ahead.
		/// </param>
		/// <param name="fieldHalfAngle">
		/// In degrees. Light arriving further than this from <paramref name="forward"/> is not counted.
		/// 180 counts every direction.
		/// </param>
		/// <returns>The total, in the render pipeline's light units, before any calibration.</returns>
		public float Sample(Vector3 position, Vector3 forward, float facingBias, float fieldHalfAngle)
		{
			float fieldCos = Mathf.Cos(Mathf.Clamp(fieldHalfAngle, 0f, 180f) * Mathf.Deg2Rad);
			float total = 0f;

			for (int i = 0; i < _lights.Count; i++)
			{
				Light light = _lights[i];
				if (!Counts(light)) continue;

				total += IrradianceFrom(light, position, forward, facingBias, fieldCos) * _visibility[i];
			}

			return total;
		}

		/// <summary>
		/// Whether <paramref name="light"/> contributes to <see cref="Sample"/>: present, switched on, and
		/// not fully baked.
		/// </summary>
		/// <param name="light">The light to test. Null returns false.</param>
		/// <remarks>
		/// A fully baked light is already in the bake, so counting it here would count it twice. Mixed
		/// lights bake their bounce and light directly at runtime, so their direct half belongs here.
		/// </remarks>
		public static bool CountsAsRealtime(Light light)
		{
			if (light == null || !light.isActiveAndEnabled) return false;

			// read off bakingOutput rather than the light itself. Light.lightmapBakeType is an
			// editor-only property, so using it compiles in the editor and fails the player build
			LightBakingOutput baking = light.bakingOutput;
			return !(baking.isBaked && baking.lightmapBakeType == LightmapBakeType.Baked);
		}

		// Irradiance rather than raw intensity, and the distinction is the whole reason this is not
		// simply "how bright is the nearest lamp". Irradiance is already brightness multiplied by
		// how much of the view something fills, which is the quantity a pupil actually answers to.
		// A candle held close and a window across the room can arrive at the same number.
		private static float IrradianceFrom(Light light, Vector3 position, Vector3 forward,
			float facingBias, float fieldCos)
		{
			float emitted = light.intensity * Luminance(light.color);
			if (emitted <= 0f) return 0f;

			if (light.type == LightType.Directional)
			{
				Vector3 toLight = -light.transform.forward;
				return emitted * FacingWeight(forward, toLight, facingBias, fieldCos);
			}

			// area lights only ever contribute through the bake
			if (light.type != LightType.Point && light.type != LightType.Spot) return 0f;

			Vector3 offset = light.transform.position - position;
			float distance = offset.magnitude;
			if (distance >= light.range) return 0f;

			Vector3 direction = distance > 1e-4f ? offset / distance : forward;

			// inverse square, floored so standing inside a light does not return infinity, then faded to
			// nothing at the light's range the way URP fades it on screen: hardly at all until close to the
			// range, then quickly
			float falloff = 1f / Mathf.Max(0.05f, distance * distance);
			float rangeFraction = distance * distance / (light.range * light.range);
			float edge = 1f - rangeFraction * rangeFraction;
			falloff *= edge * edge;

			if (light.type == LightType.Spot)
				falloff *= SpotWeight(light, -direction);

			return emitted * falloff * FacingWeight(forward, direction, facingBias, fieldCos);
		}

		// Blends between counting light from everywhere and counting only what is ahead. The eye
		// is not a sphere, so an even average over-reports a lamp standing behind the character.
		private static float FacingWeight(Vector3 forward, Vector3 toLight, float facingBias, float fieldCos)
		{
			float cos = Vector3.Dot(forward, toLight);
			if (cos < fieldCos) return 0f;

			return Mathf.Lerp(1f, Mathf.Max(0f, cos), facingBias);
		}

		private static float SpotWeight(Light light, Vector3 fromLight)
		{
			float cosAngle = Vector3.Dot(light.transform.forward, fromLight);
			if (cosAngle <= 0f) return 0f;

			float outer = Mathf.Cos(light.spotAngle * 0.5f * Mathf.Deg2Rad);
			float inner = Mathf.Cos(light.spotAngle * 0.5f * Mathf.Deg2Rad * 0.8f);

			return inner > outer
				? Mathf.Clamp01((cosAngle - outer) / (inner - outer))
				: (cosAngle >= outer ? 1f : 0f);
		}

		// One light per measurement rather than all of them. A character standing in a room with
		// eight lights would otherwise cost eight casts every sample, and the answer for any one
		// light changes far more slowly than the sampling rate.
		private void StepOcclusion(Vector3 position, LayerMask occluders)
		{
			if (_lights.Count == 0) return;

			_occlusionCursor %= _lights.Count;
			int index = _occlusionCursor;
			_occlusionCursor++;

			Light light = _lights[index];
			if (light == null || !light.isActiveAndEnabled)
			{
				_visibility[index] = 0f;
				return;
			}

			// blocked only where the render would put a shadow. a light that casts none reaches the eyes
			// through anything, and only what sits on the light's own culling mask can cast its shadow
			int blockers = occluders.value & light.cullingMask;
			if (light.shadows == LightShadows.None || blockers == 0)
			{
				_visibility[index] = 1f;
				return;
			}

			if (light.type == LightType.Directional)
			{
				// no position to aim at, so cast far enough to clear any interior
				_visibility[index] = Physics.Raycast(
					position, -light.transform.forward, 1000f, blockers,
					QueryTriggerInteraction.Ignore) ? 0f : 1f;
				return;
			}

			_visibility[index] = Physics.Linecast(
				position, light.transform.position, blockers,
				QueryTriggerInteraction.Ignore) ? 0f : 1f;
		}

		// The part that does not scale, and the first thing to replace. Left in so the examples work
		// on an unprepared scene, which is what an example is for.
		//
		// A method of its own so the sort costs nothing between searches. Its lambda captures
		// position, and C# creates the object that holds a captured parameter as soon as the method
		// starts, before any early return. Inside Refresh that would be an allocation on every sample.
		private void SearchForLights(Vector3 position, int maxLights)
		{
			// FindObjectsByType shipped in 2022.2, backported to 2021.3.18. The results are
			// re-sorted by distance on the next line either way, so Unity's InstanceID ordering
			// would be wasted work, hence FindObjectsSortMode.None where it is available. From Unity 6.6,
			// which deprecates the sort mode, the overload without one never sorts.
#if UNITY_6000_6_OR_NEWER
			Light[] found = Object.FindObjectsByType<Light>();
#elif UNITY_2022_2_OR_NEWER
			Light[] found = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
#else
			Light[] found = Object.FindObjectsOfType<Light>();
#endif
			System.Array.Sort(found, (a, b) =>
				SortDistance(a, position).CompareTo(SortDistance(b, position)));

			_lights.Clear();
			_visibility.Clear();

			// excluded lights are skipped here rather than at sampling, so they never take a place in
			// the cap from a light that counts
			for (int i = 0; i < found.Length && _lights.Count < maxLights; i++)
			{
				if (!Counts(found[i])) continue;
				_lights.Add(found[i]);
				_visibility.Add(1f);
			}

			_occlusionCursor = 0;
			_occlusionUnchecked = true;
		}

		// directional lights have no position worth measuring from, so they sort to the front and
		// are never the ones dropped by the cap
		private static float SortDistance(Light light, Vector3 position)
		{
			if (light == null) return float.MaxValue;
			if (light.type == LightType.Directional) return float.MinValue;
			return (light.transform.position - position).sqrMagnitude;
		}

		private static float Luminance(Color color)
		{
			return Mathf.Max(0f,
				color.r * LuminanceWeights.x +
				color.g * LuminanceWeights.y +
				color.b * LuminanceWeights.z);
		}
	}
}
