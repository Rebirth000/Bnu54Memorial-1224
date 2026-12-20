// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The rates a character can run at: how often FaceCue calculates the character each second, and
	/// how often it writes the result to the rig.
	/// </summary>
	public enum FacialRateTier
	{
		/// <summary>30 steps per second.</summary>
		Hz30,

		/// <summary>60 steps per second.</summary>
		Hz60,

		/// <summary>120 steps per second.</summary>
		Hz120,

		/// <summary>240 steps per second.</summary>
		Hz240,

		/// <summary>A user-supplied rate, read from the paired custom-rate field.</summary>
		Custom,

		/// <summary>
		/// Output only. Follows the game's own frame rate: the result is written once every
		/// <see cref="FacialDisplayDivisor"/> frames of the rate the game is set to run at, within
		/// <see cref="FaceCueBrain.DisplayMinimumRate"/> and <see cref="FaceCueBrain.DisplayMaximumRate"/>,
		/// never faster than the calculation rate. It is not a fixed frequency, so read
		/// the rate it comes to from <see cref="FaceCueBrain.ResolvedOutputRate"/>. Pairs with
		/// <see cref="MatchOutput"/> on the calculation rate, so the character is calculated on
		/// the same beat it is written.
		/// </summary>
		MatchDisplay,

		/// <summary>
		/// Calculation only. Resolves to the output rate, so the face simulates
		/// exactly as often as it writes and the output dial is the one being set.
		/// Not a frequency. Paired with <see cref="MatchDisplay"/> it follows the screen
		/// through the output dial.
		/// </summary>
		MatchOutput
	}




	internal enum GeneratedFramesMode
	{

		Auto,


		RenderedFramesOnly,


		KeepRateAndSmooth
	}





	internal enum FrameDropsMode
	{

		Auto,


		KeepRateAndSmooth,


		LowerRateAndSmooth,


		Off
	}





	internal enum CalculationOnAdaptedRate
	{

		Retain,


		Match,


		Scale
	}
}
