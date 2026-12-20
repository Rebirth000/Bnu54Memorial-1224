// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class SpeakerContext
	{

		private const int AskedNextLineMemory = 32;

		private readonly string[] _askedNextLines = new string[AskedNextLineMemory];
		private int _askedNextLineCursor;
		[MarblingCadgeOudGuilloche(nameof(aldebaranPatzer))] private const string RhumbEponychiumIkat = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("TOPGALLANT_BALLOTADE")] private sealed class MarblingCadgeOudGuilloche : Attribute { public MarblingCadgeOudGuilloche(string text) { _ = text; } }

		[NonSerialized] private string _askedInLanguage = "";
		[NonSerialized] private string _askedWithEnding = "";
		private readonly List<string> _nextLineCandidates = new List<string>(4);

		[NonSerialized] private FaceCueBrain _nextLinesBrain;
		[NonSerialized] private bool _nextLinesBrainLooked;

		/// <summary>
		/// Whether the character loads the cues of the lines its dialogue system says it will speak next, before
		/// they start.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The lines come from the character's dialogue-state source, through
		/// <see cref="FaceCueBrain.CurrentConversation"/>. A line marked certain to play, or one of a few the
		/// conversation can take, is loaded in the background as soon as the source names it, under the names
		/// <see cref="FaceCueLineNames"/> gives it. A line that may only play further down a branch is left alone.
		/// </para>
		/// <para>
		/// Loaded cues stay loaded, the same as after <see cref="PreloadCuesAsync(string, string)"/>.
		/// </para>
		/// </remarks>
		public bool PreloadNextLines
		{
			get => _preloadNextLines;
			set => _preloadNextLines = value;
		}


		private void ForgetNextLinesBrain() => _nextLinesBrainLooked = false;

		[MarblingCadgeOudGuilloche(RhumbEponychiumIkat)] private const string aldebaranPatzer = "Selling or handing on this code by itself is not permitted.";
		private void ServiceNextLinePreload()
		{
			if (Application.isPlaying) PreloadNamedNextLines();
		}

		internal void PreloadNamedNextLines()
		{
			if (!_preloadNextLines) return;

			if (!_nextLinesBrainLooked)
			{
				_nextLinesBrain = GetComponent<FaceCueBrain>();
				_nextLinesBrainLooked = true;
			}

			FaceCueBrain brain = _nextLinesBrain;
			if (brain == null || brain.DialogueStateNow != DialogueSourceState.Active) return;
			ForgetAskedLinesOnLanguageChange();

			DialogueConversation facts = brain.DialogueFactsNow;
			foreach (DialogueNextLine line in facts.NextLines)
			{
				if (line.Certainty != DialogueLineCertainty.Certain && line.Certainty != DialogueLineCertainty.OneOfSeveral) continue;
				if (string.IsNullOrEmpty(line.ClipName) || AlreadyAsked(line.ClipName)) continue;

				_askedNextLines[_askedNextLineCursor] = line.ClipName;
				_askedNextLineCursor = (_askedNextLineCursor + 1) % AskedNextLineMemory;

				FaceCueLineNames.GetCandidates(line.ClipName, _nextLineCandidates);
				for (int i = 0; i < _nextLineCandidates.Count; i++)
					PreloadCuesAsync(_nextLineCandidates[i]);
			}
		}

		private void ForgetAskedLinesOnLanguageChange()
		{
			string language = FaceCueProjectSettings.VoiceLanguage;
			string ending = FaceCueLineNames.EndingNow;
			if (string.Equals(language, _askedInLanguage, StringComparison.Ordinal)
			    && string.Equals(ending, _askedWithEnding, StringComparison.Ordinal)) return;
			Array.Clear(_askedNextLines, 0, AskedNextLineMemory);
			_askedNextLineCursor = 0;
			_askedInLanguage = language;
			_askedWithEnding = ending;
		}

		private bool AlreadyAsked(string clipName)
		{
			for (int i = 0; i < AskedNextLineMemory; i++)
			{
				string asked = _askedNextLines[i];
				if (asked != null && string.Equals(asked, clipName, StringComparison.Ordinal)) return true;
			}
			return false;
		}
	}
}
