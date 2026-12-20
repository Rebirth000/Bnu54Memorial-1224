// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How one look is made. Every field left empty takes the character's own setting, and every field that is
	/// set applies to this look only.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The default value, every field empty, asks for a look in the character's own style.
	/// </para>
	/// <para>
	/// A style travels with the look it was set with. It ends when that look is released or replaced, and a look
	/// set without a style uses the character's settings.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// // the guard turns calmly to the captain, a look it chose to make
	/// guard.SetLookTargetCharacter(captain, LookAtPart.Eyes, new LookStyle { PaceRelaxation = 0.5f });
	///
	/// // and keeps an eye on the prisoner without turning its head to him
	/// guard.SetLookTargetCharacter(prisoner, LookAtPart.Eyes, new LookStyle { LookBalance = 0.1f });
	///
	/// // and snaps round to the door when it slams, in its own brisk style
	/// guard.SetLookTarget(door);
	///
	/// // glances at a noise, and only turns his head to it a moment later
	/// guard.SetLookTarget(noise, new LookStyle { Settling = LookSettling.LandShortAndSettle, SettleDelay = 1f });
	/// </code>
	/// </example>
	/// <seealso cref="FaceCueBrain.SetLookTarget(object, UnityEngine.Transform, in LookStyle)"/>
	/// <seealso cref="FaceCueBrain.SetLookTargetCharacter(object, FaceCueCharacter, LookAtPart, in LookStyle)"/>
	public struct LookStyle
	{
		/// <summary>
		/// How calmly the head turns into this look, from 0 (brisk) to 1. Empty uses the character's Pace Relaxation.
		/// </summary>
		/// <remarks>
		/// Higher eases the head into the turn and lowers its top speed, and the look still lands where it would. Past
		/// the middle of the range the pace is slower than people turn in everyday looking. Values outside 0 to 1 are
		/// clamped.
		/// </remarks>
		public float? PaceRelaxation;

		/// <summary>
		/// How much of this look the eyes carry against the head and body, from 0 to 1. Empty uses the character's
		/// Look Balance.
		/// </summary>
		/// <remarks>
		/// The middle, 0.5, is the character's ordinary look. Lower leaves more of the look to the eyes, for a sidelong
		/// look with the head held back. Higher has the head and body take more of it, for a look that turns to face
		/// what it looks at. Either way the look lands on its target. Values outside 0 to 1 are clamped. Applies under
		/// the Biomechanical engine.
		/// </remarks>
		public float? LookBalance;

		/// <summary>
		/// What this look does once holding it tires the character. Empty uses the character's When It Tires.
		/// </summary>
		/// <remarks>Read only while <see cref="LookBalance"/> sits away from the middle.</remarks>
		public LookBalanceTiring? WhenItTires;

		/// <summary>
		/// How the head finishes this look once the eyes have landed on it. Empty uses the character's Settling.
		/// </summary>
		/// <remarks>
		/// See <see cref="LookSettling"/> for each value. Under <see cref="LookSettling.LandShortAndSettle"/> the pause and
		/// the turn are <see cref="SettleDelay"/> and <see cref="SettleTime"/>. A value outside the enum uses the
		/// character's Settling. Applies under the Biomechanical engine.
		/// </remarks>
		public LookSettling? Settling;

		/// <summary>
		/// How long this look holds after landing before the head starts coming round, in seconds. Empty uses the
		/// character's Settle Delay.
		/// </summary>
		/// <remarks>
		/// Read only while the look's settling is <see cref="LookSettling.LandShortAndSettle"/>, whether that comes from
		/// <see cref="Settling"/> or from the character. Values outside 0 to 5 are clamped, and NaN uses the character's.
		/// </remarks>
		public float? SettleDelay;

		/// <summary>
		/// How long the head takes to come round once it starts, in seconds. Empty uses the character's Settle Time.
		/// </summary>
		/// <remarks>
		/// Read only while the look's settling is <see cref="LookSettling.LandShortAndSettle"/>, whether that comes from
		/// <see cref="Settling"/> or from the character. Values outside 0 to 5 are clamped, and NaN uses the character's.
		/// </remarks>
		public float? SettleTime;


		internal readonly bool SameAs(in LookStyle other)
			=> PaceRelaxation == other.PaceRelaxation && LookBalance == other.LookBalance && WhenItTires == other.WhenItTires
			   && Settling == other.Settling && SettleDelay == other.SettleDelay && SettleTime == other.SettleTime;
	}
}
