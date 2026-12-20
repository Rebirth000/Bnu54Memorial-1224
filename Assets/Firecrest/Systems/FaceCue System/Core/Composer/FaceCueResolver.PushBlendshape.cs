// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public sealed partial class FaceCueResolver
	{
		private sealed class ScriptShapeSource
		{
			public BlendChannel Channel;
			public ChannelRegionProfile Live;
			public ChannelRegionProfile Taken;

			public ChannelRegionProfile Read() => FaceCueMainThread.InJob ? Taken : Live;
		}

		private static readonly ChannelRegionProfile s_ScriptBlendProfile = ChannelRegionProfile.Blend(0f, 1f, 0f, 1f, 0f, 1f);
		private static readonly ChannelRegionProfile s_ScriptAddProfile = ChannelRegionProfile.Additive(1f, 1f, 1f);
		private static readonly ChannelRegionProfile s_ScriptTakeOverProfile = ChannelRegionProfile.Override();

		private readonly Dictionary<long, ScriptShapeSource> _scriptShapeSources = new Dictionary<long, ScriptShapeSource>();
		private readonly List<ScriptShapeSource> _scriptShapeSourceList = new List<ScriptShapeSource>();


		private readonly Dictionary<long, FaceRegion> _scriptShapeRegions = new Dictionary<long, FaceRegion>();

		private System.Action _beforeGather;


		internal static bool ScriptProfilesUntakenForHarness;


		internal int ScriptShapeChannelsForHarness => _scriptShapeSourceList.Count;

		private bool _warnedPushedShapeIndex;
		private bool _warnedPushedShapeName;
		private bool _warnedPushedShapeWeight;
		private bool _warnedPushedShapeProfile;

		/// <summary>
		/// Hands FaceCue a weight for one blendshape, so FaceCue combines it with its own animation on that shape
		/// instead of the two writing over each other.
		/// </summary>
		/// <param name="renderer">The renderer the shape is on. A null or destroyed renderer is ignored.</param>
		/// <param name="shapeIndex">The blendshape's index on the renderer's mesh, as
		/// <see cref="Mesh.GetBlendShapeIndex(string)"/> returns it.</param>
		/// <param name="weight">The shape's weight, on the same scale as
		/// <see cref="SkinnedMeshRenderer.SetBlendShapeWeight(int, float)"/>, where 100 is the shape in full.</param>
		/// <param name="mode">How the weight combines with FaceCue's own animation on the shape.</param>
		/// <param name="sourceId">A stable number naming the calling system, so its contributions can be told apart from
		/// others.</param>
		/// <remarks>
		/// Use it when a script of yours moves a blendshape that FaceCue may also move, an expression of your own on the
		/// brows for example, or any shape of the character. Setting the weight on the renderer directly instead leaves
		/// FaceCue's next result writing over it, unless a Sampled channel is registered for that shape (see
		/// <see cref="RegisterSampledChannel"/>).
		/// <para>
		/// A push counts for one frame, so push every frame the shape should show. When the pushes stop, the weight leaves
		/// the shape without easing out: a shape FaceCue also moves shows FaceCue's own animation again from the next frame,
		/// and a shape FaceCue does not move goes back to rest a frame later. Bring the weight down to nothing first when the
		/// stop should not show. Two pushes from the same source on the same shape in one frame do not add up: the newer one
		/// is used.
		/// </para>
		/// <para>
		/// A push from Update, or from a LateUpdate that runs before the FaceCue Brain's, reaches this frame's character.
		/// A push from a LateUpdate after the brain's, or from a <see cref="FaceCueCharacter.OnPostApply"/> handler,
		/// reaches the next frame's.
		/// </para>
		/// <para>
		/// To decide how much of each part of the face the push takes beside FaceCue's own channels, use the overload that
		/// takes a <see cref="ChannelRegionProfile"/>.
		/// </para>
		/// </remarks>
		/// <example>
		/// A raise that fades out over a fixed time when the script is told to stop:
		/// <code>
		/// void Update()
		/// {
		///     if (stopping) weight = Mathf.MoveTowards(weight, 0f, 100f * Time.deltaTime / fadeSeconds);
		///     if (weight &lt;= 0f) return;
		///     resolver.PushBlendshape(face, browRaise, weight, BlendshapePushMode.Blend, MySourceId);
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="PushBlendshape(SkinnedMeshRenderer, int, float, ChannelRegionProfile, int)"/>
		/// <seealso cref="PushBone"/>
		public void PushBlendshape(SkinnedMeshRenderer renderer, int shapeIndex, float weight, BlendshapePushMode mode, int sourceId)
		{
			if (renderer == null) return;
			ChannelRegionProfile profile = mode switch
			{
				BlendshapePushMode.Add => s_ScriptAddProfile,
				BlendshapePushMode.TakeOver => s_ScriptTakeOverProfile,
				_ => s_ScriptBlendProfile,
			};
			PushScriptShape(renderer, shapeIndex, weight, profile, sourceId);
		}

		/// <summary>
		/// Hands FaceCue a weight for one blendshape, named by its name on the renderer's mesh.
		/// </summary>
		/// <param name="renderer">The renderer the shape is on. A null or destroyed renderer is ignored.</param>
		/// <param name="shapeName">The blendshape's name on the renderer's mesh. A name the mesh does not have is reported
		/// once in the Console and the push is ignored.</param>
		/// <param name="weight">The shape's weight, on the same scale as
		/// <see cref="SkinnedMeshRenderer.SetBlendShapeWeight(int, float)"/>, where 100 is the shape in full.</param>
		/// <param name="mode">How the weight combines with FaceCue's own animation on the shape.</param>
		/// <param name="sourceId">A stable number naming the calling system, so its contributions can be told apart from
		/// others.</param>
		/// <remarks>
		/// Behaves as <see cref="PushBlendshape(SkinnedMeshRenderer, int, float, BlendshapePushMode, int)"/>. Finding the
		/// shape by name costs a lookup on every call, so a script pushing every frame can look the index up once with
		/// <see cref="Mesh.GetBlendShapeIndex(string)"/> and push by index.
		/// </remarks>
		public void PushBlendshape(SkinnedMeshRenderer renderer, string shapeName, float weight, BlendshapePushMode mode, int sourceId)
		{
			if (renderer == null) return;
			int index = IndexOfPushedShape(renderer, shapeName);
			if (index < 0) return;
			PushBlendshape(renderer, index, weight, mode, sourceId);
		}

		/// <summary>
		/// Hands FaceCue a weight for one blendshape, with a profile of your own deciding how much of each part of the face
		/// the push takes beside FaceCue's own channels.
		/// </summary>
		/// <param name="renderer">The renderer the shape is on. A null or destroyed renderer is ignored.</param>
		/// <param name="shapeIndex">The blendshape's index on the renderer's mesh, as
		/// <see cref="Mesh.GetBlendShapeIndex(string)"/> returns it.</param>
		/// <param name="weight">The shape's weight, on the same scale as
		/// <see cref="SkinnedMeshRenderer.SetBlendShapeWeight(int, float)"/>, where 100 is the shape in full.</param>
		/// <param name="profile">How the push combines with FaceCue's own channels, made with
		/// <see cref="ChannelRegionProfile.Blend"/>, <see cref="ChannelRegionProfile.Additive"/> or
		/// <see cref="ChannelRegionProfile.Override"/>. Its mode plays the part of <see cref="BlendshapePushMode"/>. A
		/// Sampled profile is refused with a warning, since it describes another writer on the mesh, not a push.</param>
		/// <param name="sourceId">A stable number naming the calling system, so its contributions can be told apart from
		/// others.</param>
		/// <remarks>
		/// Behaves as <see cref="PushBlendshape(SkinnedMeshRenderer, int, float, BlendshapePushMode, int)"/>, with the
		/// profile in place of the mode's own.
		/// <para>
		/// A source has one profile for each mode, the one its newest push gave, and every shape it pushes in that mode
		/// shares it from the next calculation of the character. To push some shapes with one profile and some with
		/// another in the same mode, give each its own source id.
		/// </para>
		/// </remarks>
		/// <example>
		/// A brow expression that keeps most of the upper face while speech is moving the mouth:
		/// <code>
		/// var profile = ChannelRegionProfile.Blend(0.7f, 1f, 0.3f, 1f, 0f, 1f);
		/// resolver.PushBlendshape(face, browRaise, weight, profile, MySourceId);
		/// </code>
		/// </example>
		/// <seealso cref="PushBlendshape(SkinnedMeshRenderer, int, float, BlendshapePushMode, int)"/>
		public void PushBlendshape(SkinnedMeshRenderer renderer, int shapeIndex, float weight, ChannelRegionProfile profile, int sourceId)
		{
			if (renderer == null) return;
			if (profile.Mode == CrossChannelMode.Sampled)
			{
				if (!_warnedPushedShapeProfile)
				{
					_warnedPushedShapeProfile = true;
					FaceCueConsole.Warning(
						"Pushed Blendshape Refused on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						"PushBlendshape was given a Sampled profile, which describes another writer on the mesh rather than a " +
						"push, so FaceCue ignored the push. Make the profile with ChannelRegionProfile.Blend, Additive or " +
						"Override. To share a shape with a writer that sets it on the mesh, register a Sampled channel " +
						"instead. Later refusals on this character are not logged.",
						this);
				}
				return;
			}
			PushScriptShape(renderer, shapeIndex, weight, profile, sourceId);
		}

		/// <summary>
		/// Hands FaceCue a weight for one blendshape, named by its name on the renderer's mesh, with a profile of your own.
		/// </summary>
		/// <param name="renderer">The renderer the shape is on. A null or destroyed renderer is ignored.</param>
		/// <param name="shapeName">The blendshape's name on the renderer's mesh. A name the mesh does not have is reported
		/// once in the Console and the push is ignored.</param>
		/// <param name="weight">The shape's weight, on the same scale as
		/// <see cref="SkinnedMeshRenderer.SetBlendShapeWeight(int, float)"/>, where 100 is the shape in full.</param>
		/// <param name="profile">How the push combines with FaceCue's own channels, as in
		/// <see cref="PushBlendshape(SkinnedMeshRenderer, int, float, ChannelRegionProfile, int)"/>.</param>
		/// <param name="sourceId">A stable number naming the calling system, so its contributions can be told apart from
		/// others.</param>
		/// <remarks>
		/// Behaves as <see cref="PushBlendshape(SkinnedMeshRenderer, int, float, ChannelRegionProfile, int)"/>. Finding the
		/// shape by name costs a lookup on every call, so a script pushing every frame can look the index up once with
		/// <see cref="Mesh.GetBlendShapeIndex(string)"/> and push by index.
		/// </remarks>
		public void PushBlendshape(SkinnedMeshRenderer renderer, string shapeName, float weight, ChannelRegionProfile profile, int sourceId)
		{
			if (renderer == null) return;
			int index = IndexOfPushedShape(renderer, shapeName);
			if (index < 0) return;
			PushBlendshape(renderer, index, weight, profile, sourceId);
		}

		private int IndexOfPushedShape(SkinnedMeshRenderer renderer, string shapeName)
		{
			Mesh mesh = renderer.sharedMesh;
			int index = mesh != null && shapeName != null ? mesh.GetBlendShapeIndex(shapeName) : -1;
			if (index < 0 && !_warnedPushedShapeName)
			{
				_warnedPushedShapeName = true;
				FaceCueConsole.Warning(
					"Pushed Blendshape Not Found on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"PushBlendshape was given the name " + FaceCueConsole.Value(shapeName ?? "null") + ", which the mesh on " +
					FaceCueConsole.Value(renderer.name) + " does not have, so FaceCue ignored the push. Check the name " +
					"against the blendshapes listed on the renderer. Later misses on this character are not logged.",
					this);
			}
			return index;
		}

		[HyphaPirouette(s_cinquesTittumsOctavo)] private const string _bewitGluon = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("MOYOGI_BALAYAGE")] private sealed class HyphaPirouette : System.Attribute { public HyphaPirouette(string text) { _ = text; } }
		private void PushScriptShape(SkinnedMeshRenderer renderer, int shapeIndex, float weight, ChannelRegionProfile profile, int sourceId)
		{
			long key = MakeKey(renderer, shapeIndex);
			if (!_scriptShapeRegions.TryGetValue(key, out FaceRegion region))
			{
				if (!PushedShapeIndexValid(renderer, shapeIndex)) return;
				region = RegionClassifier.Classify(renderer.sharedMesh.GetBlendShapeName(shapeIndex), string.Empty);
				_scriptShapeRegions[key] = region;
			}

			if (!float.IsFinite(weight))
			{
				if (!_warnedPushedShapeWeight)
				{
					_warnedPushedShapeWeight = true;
					FaceCueConsole.Warning(
						"Unusable Blendshape Weight Dropped on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						"A weight pushed with source " + FaceCueConsole.Value(sourceId) + " for a shape on " +
						FaceCueConsole.Value(renderer.name) + " was not a number, so FaceCue dropped it and the shape misses that " +
						"push. Check the weight your script passes to PushBlendshape. Later drops on this character are not logged.",
						this);
				}
				return;
			}

			ScriptShapeSource source = ScriptShapeSourceFor(sourceId, profile.Mode);
			source.Live = profile;
			Push(source.Channel, renderer, shapeIndex, key, weight, region);
		}

		private bool PushedShapeIndexValid(SkinnedMeshRenderer renderer, int shapeIndex)
		{
			Mesh mesh = renderer.sharedMesh;
			int count = mesh != null ? mesh.blendShapeCount : 0;
			if (shapeIndex >= 0 && shapeIndex < count) return true;
			if (!_warnedPushedShapeIndex)
			{
				_warnedPushedShapeIndex = true;
				FaceCueConsole.Warning(
					"Pushed Blendshape Index Out of Range on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"PushBlendshape was given index " + FaceCueConsole.Value(shapeIndex) + " for " + FaceCueConsole.Value(renderer.name) +
					", whose mesh has " + FaceCueConsole.Value(count) + " blendshapes, so FaceCue ignored the push. Take the index " +
					"from the mesh's GetBlendShapeIndex. Later misses on this character are not logged.",
					this);
			}
			return false;
		}


		private ScriptShapeSource ScriptShapeSourceFor(int sourceId, CrossChannelMode mode)
		{
			long id = ((long)sourceId << 2) | (uint)mode;
			if (_scriptShapeSources.TryGetValue(id, out ScriptShapeSource source)) return source;

			source = new ScriptShapeSource();
			source.Live = mode switch
			{
				CrossChannelMode.Additive => s_ScriptAddProfile,
				CrossChannelMode.Override => s_ScriptTakeOverProfile,
				_ => s_ScriptBlendProfile,
			};
			source.Taken = source.Live;
			source.Channel = new BlendChannel("Script " + sourceId, source.Read);
			_scriptShapeSources[id] = source;
			_scriptShapeSourceList.Add(source);
			HookBeforeGather();
			MakeRoomForScriptChannels();
			return source;
		}

		[HyphaPirouette(_bewitGluon)] private const string s_cinquesTittumsOctavo = "Leave these lines in place.";


		private void MakeRoomForScriptChannels()
		{
			_contributionListRoom = ContributionListRoom + _scriptShapeSourceList.Count;
			_pooledListsShort = true;
		}

		private bool _pooledListsShort;

		[MainThreadOnly]
		private void GrowPooledLists()
		{
			FaceCueMainThread.Require();
			_pooledListsShort = false;
			foreach (List<Contribution> list in _listPool)
				if (list.Capacity < _contributionListRoom) list.Capacity = _contributionListRoom;
		}


		private void HookBeforeGather() => _workingRig.Weights.BeforeGather = _beforeGather ??= BeforeWeightGather;

		[MainThreadOnly]
		private void BeforeWeightGather()
		{
			FaceCueMainThread.Require();
			RefreshSampledCover();
			if (_pooledListsShort) GrowPooledLists();
			if (ScriptProfilesUntakenForHarness) return;
			for (int i = 0; i < _scriptShapeSourceList.Count; i++)
				_scriptShapeSourceList[i].Taken = _scriptShapeSourceList[i].Live;
		}
	}
}
