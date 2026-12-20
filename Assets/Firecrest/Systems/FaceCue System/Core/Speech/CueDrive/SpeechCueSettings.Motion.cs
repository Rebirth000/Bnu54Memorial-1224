// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{






	public partial class SpeechCueSettings : IOutputMotionSettings
	{
		[Tooltip("How each shape travels to where it is going, on top of the smoothing rate.\n\n" +
		         "Off: at the smoothing rate.\n" +
		         "Faster Overall: every move faster, up to the top speed.\n" +
		         "Eased: speeds up and slows down smoothly, up to the top speed.\n" +
		         "Bigger Moves Faster: a bigger move travels faster, so moves of most sizes arrive in a similar " +
		         "time. Small moves keep the smoothing rate.\n" +
		         "Bigger Moves Faster, Eased: the same, with a smooth start and stop.\n" +
		         "Spring: every move takes about the same time whatever its size, starting and stopping " +
		         "smoothly. The smoothing rate is not used.")]
		[SerializeField] internal OutputMotionMode _outputMotionMode = OutputMotionMode.Off;

		[Tooltip("How the top speed is set against the smoothing rate.\n\n" +
		         "Multiply: a share of the rate, so a slower rate keeps a slower top speed.\n" +
		         "Add: the rate plus a fixed amount.")]
		[SerializeField] internal OutputMotionTopSpeed _outputMotionTopSpeedMode = OutputMotionTopSpeed.Multiply;

		[Tooltip("The fastest the heavier, slower movements may travel, as a share of their smoothing rate. 100% " +
		         "is the rate itself.\n\nLower: close to the smoothing rate.\nHigher: fast moves run further past it.")]
		[SerializeField, Range(100f, 400f)] internal float _outputMotionTopSpeedPrimaryPercent = 200f;

		[Tooltip("The fastest the quicker movements may travel, as a share of their smoothing rate. 100% is the " +
		         "rate itself.\n\nLower: close to the smoothing rate.\nHigher: fast moves run further past it.")]
		[SerializeField, Range(100f, 400f)] internal float _outputMotionTopSpeedSecondaryPercent = 200f;

		[Tooltip("How much faster than their smoothing rate the heavier, slower movements may travel, in the " +
		         "same units as the rate.\n\nLower: close to the smoothing rate.\nHigher: fast moves run further " +
		         "past it.")]
		[SerializeField, Range(0f, 1000f)] internal float _outputMotionTopSpeedPrimaryAdd = 200f;

		[Tooltip("How much faster than their smoothing rate the quicker movements may travel, in the same units " +
		         "as the rate.\n\nLower: close to the smoothing rate.\nHigher: fast moves run further past it.")]
		[SerializeField, Range(0f, 1000f)] internal float _outputMotionTopSpeedSecondaryAdd = 200f;

		[Tooltip("How quickly the heavier, slower movements close the distance to where they are going, before " +
		         "the top speed holds them back.\n\nLower: moves of most sizes speed up.\nHigher: only the " +
		         "biggest moves do.")]
		[SerializeField, Range(5f, 200f)] internal float _outputMotionCatchUpPrimaryMs = 30f;

		[Tooltip("How quickly the quicker movements close the distance to where they are going, before the top " +
		         "speed holds them back.\n\nLower: moves of most sizes speed up.\nHigher: only the biggest moves do.")]
		[SerializeField, Range(5f, 200f)] internal float _outputMotionCatchUpSecondaryMs = 30f;

		[Tooltip("How gradually the heavier, slower movements speed up and slow down.\n\nLower: brisk starts and " +
		         "stops.\nHigher: softer ones, arriving later.")]
		[SerializeField, Range(10f, 300f)] internal float _outputMotionEasePrimaryMs = 60f;

		[Tooltip("How gradually the quicker movements speed up and slow down.\n\nLower: brisk starts and " +
		         "stops.\nHigher: softer ones, arriving later.")]
		[SerializeField, Range(10f, 300f)] internal float _outputMotionEaseSecondaryMs = 60f;

		[Tooltip("How long the heavier, slower movements take to settle on where they are going, whatever the " +
		         "size of the move.\n\nLower: brisk.\nHigher: softer, arriving later.")]
		[SerializeField, Range(20f, 400f)] internal float _outputMotionSettlePrimaryMs = 100f;

		[Tooltip("How long the quicker movements take to settle on where they are going, whatever the size of " +
		         "the move.\n\nLower: brisk.\nHigher: softer, arriving later.")]
		[SerializeField, Range(20f, 400f)] internal float _outputMotionSettleSecondaryMs = 100f;

		[PileusRemontoire(nameof(deckleOudMoyogi))] private const string kEntablatureSommelierMuonGuttae = "Do not remove or alter these lines.";
		[PileusRemontoire(nameof(kEntablatureSommelierMuonGuttae))] private const string deckleOudMoyogi = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("KIBITZER_TRIGLYPH")] private sealed class PileusRemontoire : System.Attribute { public PileusRemontoire(string text) { _ = text; } }
		[Tooltip("Lets the wind-down after a line move the same way, as the mouth relaxes toward rest. Off, the " +
		         "wind-down moves at the smoothing rate.")]
		[SerializeField] internal bool _outputMotionInWindDown;

		OutputMotionMode IOutputMotionSettings.MotionMode => _outputMotionMode;

		float IOutputMotionSettings.GetTopSpeed(float rate, float lean)
			=> SpeechSettingsFormulas.TopSpeed(_outputMotionTopSpeedMode, rate, lean,
				_outputMotionTopSpeedPrimaryAdd, _outputMotionTopSpeedSecondaryAdd,
				_outputMotionTopSpeedPrimaryPercent, _outputMotionTopSpeedSecondaryPercent);

		float IOutputMotionSettings.GetCatchUpTime(float lean)
			=> SpeechSettingsFormulas.BlendedSeconds(lean, _outputMotionCatchUpPrimaryMs, _outputMotionCatchUpSecondaryMs);

		float IOutputMotionSettings.GetEaseTime(float lean)
			=> SpeechSettingsFormulas.BlendedSeconds(lean, _outputMotionEasePrimaryMs, _outputMotionEaseSecondaryMs);

		float IOutputMotionSettings.GetSettleTime(float lean)
			=> SpeechSettingsFormulas.BlendedSeconds(lean, _outputMotionSettlePrimaryMs, _outputMotionSettleSecondaryMs);
	}
}
