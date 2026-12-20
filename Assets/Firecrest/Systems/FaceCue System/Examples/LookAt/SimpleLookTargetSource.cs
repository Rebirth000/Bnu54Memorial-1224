// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of how to satisfy ILookTargetSource.
// The semantics are deliberately simple, one Transform reference + one
// boolean toggle. Treat it as a starting point.
//
// Common reasons to fork or replace this script in a real project:
//   - Pick targets dynamically from a proximity / detection zone.
//   - Drive the active flag from a higher-level look-at arbitrator that
//     hands ownership between FaceCue, IK, and animator-driven looks.
//   - Add hysteresis on target switches so brief gaps don't flicker the
//     eyes between fallback and active state.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.LookAt
{
	/// <summary>
	/// Reference implementation of <see cref="ILookTargetSource"/>. Exposes a
	/// single Transform target plus an active toggle, nothing more. A pure
	/// provider: it does not reference the eyes it feeds. Wire it by assigning
	/// this component to the character's <see cref="EyesDriver.LookTargetSource"/>
	/// (OneClick's Sources &amp; Bridges does this, or set the field by hand in the inspector).
	/// </summary>
	/// <remarks>
	/// This is example code. See the file header for the trade-offs and the
	/// reasons a shipping game might want to replace it.
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple Look Target Source (Example)")]
	[DisallowMultipleComponent]
	public class SimpleLookTargetSource : MonoBehaviour, ILookTargetSource
	{
		// =====================================================================
		// References
		// =====================================================================

		[Tooltip("What the eyes should look at. Leave empty to let the eyes drift idle.")]
		[SerializeField] private Transform _target;

		// =====================================================================
		// Active toggle
		// =====================================================================

		// This source's own policy, not a FaceCue concept. ILookTargetSource has no activity
		// member: a source that does not want the eyes reports no target. The field is kept
		// as an example of how an implementer can hold private arbitration without FaceCue
		// needing to know about it, and it does NOT touch the brain's tracking permission.
		[Tooltip("When on, the eyes follow Target. When off this source reports no target, so " +
		         "the eyes fall back to their idle behaviour. Your target stays set either " +
		         "way, so turning this back on resumes where it left off.\n\n" +
		         "This switch belongs to this example component. It is not a FaceCue setting, and it " +
		         "leaves the character's own Allow Gaze Target Tracking alone.")]
		[SerializeField] private bool _active = true;

		// =====================================================================
		// ILookTargetSource
		// =====================================================================

		/// <inheritdoc />
		/// <remarks>
		/// Returns null while this source is stood down, which is how it hands the eyes
		/// over without losing the target it was given.
		/// </remarks>
		public Transform CurrentTarget => _active ? _target : null;

		/// <summary>Sets the look-at target, or clears it when null.</summary>
		/// <param name="target">The transform to follow, or null to clear the target.</param>
		public void SetLookTarget(Transform target)
		{
			_target = target;
		}

		/// <summary>Stands this source up or down without clearing its target.</summary>
		/// <param name="active">True to report the target. False to report nothing.</param>
		/// <remarks>
		/// Local to this example. It is not part of <see cref="ILookTargetSource"/> and does
		/// not change <see cref="FaceCueBrain.GazeTargetTrackingEnabled"/>.
		/// <para>
		/// Standing this source down lets FaceCue's idle gaze run, because the character is
		/// simply not being given anywhere to look. It does not switch the eyes driver off.
		/// Use <c>EyesDriver.Mode.Disabled</c> for that.
		/// </para>
		/// </remarks>
		public void SetActive(bool active)
		{
			_active = active;
		}

		// =====================================================================
		// Public API for runtime swaps
		// =====================================================================

		/// <summary>The currently assigned look-at target. Null parks the eyes.</summary>
		public Transform Target
		{
			get => _target;
			set => _target = value;
		}

		/// <summary>Whether this source is the active look-at owner this frame.</summary>
		public bool Active
		{
			get => _active;
			set => _active = value;
		}
	}
}
