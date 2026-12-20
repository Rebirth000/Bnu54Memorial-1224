// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{







	/// <summary>
	/// How far a character's body would have to turn to face a look target beyond the reach of
	/// its eyes, neck, head and trunk, as <see cref="EyesDriver.BodyReorientRequested"/> reports
	/// it. For your character controller or animation system, to decide whether the character
	/// turns, steps or stays where it is.
	/// </summary>
	public readonly struct BodyReorientCue
	{
		/// <summary>
		/// How far the body would need to turn to bring the target back into reach, in degrees.
		/// Positive turns to the character's right, negative to its left. Turning by this much puts
		/// the target back within reach.
		/// </summary>
		public readonly float SignedYawDeficitDeg;

		/// <summary>
		/// Where the target is, as a bearing from the character's current facing, in degrees.
		/// Positive is to the character's right.
		/// </summary>
		public readonly float AzimuthDeg;

		/// <summary>The whole angle from the body's forward to the target, in degrees.</summary>
		public readonly float GazeAmplitudeDeg;

		/// <summary>
		/// How far above or below reach the target sits, in degrees, positive below. Zero when the
		/// target is within reach up and down.
		/// </summary>
		public readonly float SignedElevationDeficitDeg;

		/// <summary>
		/// Creates a cue with the values given, for a test or for code of your own that raises one.
		/// </summary>
		/// <param name="signedYawDeficitDeg">How far the body would need to turn, in degrees, positive to the right.</param>
		/// <param name="azimuthDeg">The target's bearing from the character's facing, in degrees, positive to the right.</param>
		/// <param name="gazeAmplitudeDeg">The whole angle from the body's forward to the target, in degrees.</param>
		/// <param name="signedElevationDeficitDeg">How far above or below reach the target sits, in degrees, positive below.</param>
		public BodyReorientCue(float signedYawDeficitDeg, float azimuthDeg, float gazeAmplitudeDeg,
			float signedElevationDeficitDeg = 0f)
		{
			SignedYawDeficitDeg = signedYawDeficitDeg;
			AzimuthDeg = azimuthDeg;
			GazeAmplitudeDeg = gazeAmplitudeDeg;
			SignedElevationDeficitDeg = signedElevationDeficitDeg;
		}
	}
}
