// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class EyesDriver
	{
		[Tooltip("How far in front of the eyes the character measures the light it takes in, in metres.\n\n" +
		         "Push it forward until the marker sits clear of the nose, so the character's own head " +
		         "does not shade the reading. Select the character to see the marker in the Scene view.")]
		[SerializeField, Range(0f, 0.3f)] private float _lightSensingOffset = 0.06f;


#pragma warning disable CS0414
		[Tooltip("Draws the point the character measures light from, and the way it faces, while the " +
		         "character is selected.")]
		[SerializeField] private bool _gizmoShowLightSensing = true;
#pragma warning restore CS0414

		/// <summary>
		/// How far in front of the eyes the light-sensing point sits, in metres.
		/// </summary>
		/// <value>A non-negative distance. Negative values are clamped to zero.</value>
		/// <seealso cref="GetLightSensingPose"/>
		public float LightSensingOffset
		{
			get => _lightSensingOffset;
			set => _lightSensingOffset = Mathf.Max(0f, value);
		}

		/// <summary>
		/// The character's up direction in world space, for orienting anything aimed along
		/// <see cref="GetLightSensingPose"/>.
		/// </summary>
		public Vector3 LightSensingUp
		{
			get
			{
				WaitForSolve();
				return ResolveCharacterUp();
			}
		}

		/// <summary>
		/// The point this character takes in light from, and the direction it is looking, in world space.
		/// </summary>
		/// <param name="position">
		/// The midpoint between the eyes, moved <see cref="LightSensingOffset"/> along
		/// <paramref name="direction"/> so it sits outside the head.
		/// </param>
		/// <param name="direction">
		/// A unit vector along the character's gaze. With driven eye bones it follows where the eyes
		/// point this frame, both eyes combined. Otherwise it follows the way the head faces.
		/// </param>
		/// <remarks>
		/// This is the reference an <see cref="ILightSource"/> should measure at, since the contract asks
		/// for the light arriving at the character's eyes. It reads the posed bones, so it describes the
		/// last pose written. It is cheap enough to call every frame.
		/// <para>
		/// The gaze uses each eye's own facing as the eyes component set it up, not the bone's raw
		/// axis, so it is correct on rigs whose eye or head bones are rotated away from the face.
		/// A character with no eye or head bones falls back to its own position and facing.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// eyes.GetLightSensingPose(out Vector3 at, out Vector3 looking);
		/// probeCamera.transform.SetPositionAndRotation(at,
		///     Quaternion.LookRotation(looking, eyes.LightSensingUp));
		/// </code>
		/// </example>
		public void GetLightSensingPose(out Vector3 position, out Vector3 direction)
		{
			WaitForSolve();

			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try
			{
				direction = ResolveLightSensingDirection();
				position = ResolveEyeMidpoint() + direction * _lightSensingOffset;
			}
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}

		[RhumbFingerfehler(kEscapementSissonne)] private const string kSillageZeitnot = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("LUNULA_MILLEFIORI_PIAFFE")] private sealed class RhumbFingerfehler : System.Attribute { public RhumbFingerfehler(string text) { _ = text; } }
		[RhumbFingerfehler(kSillageZeitnot)] private const string kEscapementSissonne = "These sources are not to feed the training of any model without consent.";
		private Vector3 ResolveLightSensingDirection()
		{
			Transform left = PipelineLeftEye;
			Transform right = PipelineRightEye;

			Vector3 gaze = Vector3.zero;
			if (left != null) gaze += ReadBoneWorld(left) * LeftEyeOpticalFwd;
			if (right != null) gaze += ReadBoneWorld(right) * RightEyeOpticalFwd;



			if (gaze.sqrMagnitude < 1e-6f && HeadThere)
				gaze = ReadBoneWorld(_headBone) * HeadOpticalFwd;

			if (gaze.sqrMagnitude < 1e-6f)
				gaze = ResolveCharacterForward();

			return gaze.normalized;
		}

#if UNITY_EDITOR
		private static readonly Color GizmoLightSensing = new Color(1f, 0.85f, 0.35f, 0.95f);



		private void DrawLightSensingGizmo(float scale)
		{
			if (!_gizmoShowLightSensing) return;

			GetLightSensingPose(out Vector3 position, out Vector3 direction);
			Vector3 eyes = ResolveEyeMidpoint();

			Gizmos.color = GizmoLightSensing;
			Gizmos.DrawLine(eyes, position);
			Gizmos.DrawWireSphere(position, 0.012f);
			Gizmos.DrawLine(position, position + direction * (0.4f * scale));

			if (_gizmoShowLabels)
				UnityEditor.Handles.Label(position, "light sensing");
		}
#endif
	}
}
