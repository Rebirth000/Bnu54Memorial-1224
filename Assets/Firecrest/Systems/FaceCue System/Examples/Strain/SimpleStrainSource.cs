// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of how to satisfy IStrainSource. The
// semantics are deliberately simple, two normalized dials plus an active
// toggle, nothing more. Treat it as a starting point.
//
// Common reasons to fork or replace this script in a real project:
//   - Derive the dials from a stamina / vitals system rather than the
//     inspector.
//   - Drive respiratory strain off movement speed or encumbrance, and
//     ocular strain off damage or light level.
//   - Ease the dials toward their targets so a burst of exertion reads
//     as a build-up rather than a step.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Strain
{
	/// <summary>
	/// Reference implementation of <see cref="IStrainSource"/>. Exposes a respiratory and an ocular dial
	/// plus an active toggle. A pure provider: it does not reference the brain that polls it. Assign this
	/// component as the character's strain source in the <see cref="FaceCueBrain"/> inspector.
	/// </summary>
	/// <remarks>
	/// This is example code. See the file header for the trade-offs and the reasons a shipping game might
	/// want to replace it. Sweeping the dials automatically is deliberately not part of this component: a
	/// source reports state, it does not animate it. Drive the properties from gameplay.
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple Strain Source (Example)")]
	[DisallowMultipleComponent]
	public class SimpleStrainSource : MonoBehaviour, IStrainSource
	{
		// =====================================================================
		// Dials
		// =====================================================================

		[Tooltip("How hard the character is breathing, from calm to heavily winded.")]
		[SerializeField, Range(0f, 1f)] private float _respiratory;

		[Tooltip("How much the eyes tighten and squint under strain, from relaxed to hard-pressed.")]
		[SerializeField, Range(0f, 1f)] private float _ocular;

		// =====================================================================
		// Active toggle
		// =====================================================================

		[Tooltip("When on, this source can drive the character. Turn it off to make the source inactive " +
		         "without clearing either value.")]
		[SerializeField] private bool _active = true;

		// =====================================================================
		// IStrainSource
		// =====================================================================

		/// <inheritdoc />
		/// <remarks>
		/// Reports 0 while this source is stood down or its component is disabled, which is
		/// how it hands the axes over without losing the value it was given.
		/// </remarks>
		public float RespiratoryStrain => Elected ? _respiratory : 0f;

		/// <inheritdoc />
		/// <remarks>
		/// Reports 0 while this source is stood down or its component is disabled, which is
		/// how it hands the axes over without losing the value it was given.
		/// </remarks>
		public float OcularStrain => Elected ? _ocular : 0f;

		// 0 is the neutral both axes already rest at, so standing down is expressed as
		// "reports nothing" rather than as a separate flag consumers have to remember to read
		private bool Elected => _active && isActiveAndEnabled;

		// =====================================================================
		// Public API for runtime drive
		// =====================================================================

		/// <summary>Respiratory strain, clamped to [0, 1]. 0 is calm, 1 is heavily winded.</summary>
		public float Respiratory
		{
			get => _respiratory;
			set => _respiratory = Mathf.Clamp01(value);
		}

		/// <summary>Ocular strain, clamped to [0, 1]. 0 is relaxed, 1 is hard-pressed.</summary>
		public float Ocular
		{
			get => _ocular;
			set => _ocular = Mathf.Clamp01(value);
		}

		/// <summary>Whether this component reports itself as an active strain source.</summary>
		public bool Active
		{
			get => _active;
			set => _active = value;
		}

		/// <summary>Sets the respiratory value reported by this source.</summary>
		/// <param name="value">Respiratory strain, clamped to [0, 1].</param>
		public void SetRespiratoryStrain(float value) => Respiratory = value;

		/// <summary>Sets the ocular value reported by this source.</summary>
		/// <param name="value">Ocular strain, clamped to [0, 1].</param>
		public void SetOcularStrain(float value) => Ocular = value;

		/// <summary>
		/// Sets both values reported by this source.
		/// </summary>
		/// <param name="respiratory">Respiratory strain, clamped to [0, 1].</param>
		/// <param name="ocular">Ocular strain, clamped to [0, 1].</param>
		public void SetStrain(float respiratory, float ocular)
		{
			Respiratory = respiratory;
			Ocular = ocular;
		}
	}
}
