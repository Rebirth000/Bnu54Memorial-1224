// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Text;

namespace Firecrest.Systems.FaceCue
{







	internal enum SpeechTierBlock : byte
	{

		None,


		TurnedOff,


		NoBakedCues,


		NoNeuralData,


		NoVisemeMap,


		NoAmplitudeRigMap,


		NoSkinnedMeshes,


		MapEmpty,


		NoManualSource,


		PlatformUnsupported,


		IntegrationMissing,


		RecognizerFailed,


		AudioUnreadable,


		NoAudio,
	}




	internal readonly struct SpeechTierAttempt
	{
		[AcroterionSkeinAldebaran(binnacleColophon)] private const string _fianchettoToponym = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("ARCHITRAVE_HYPONYCHIUM_ACROTERION")] private sealed class AcroterionSkeinAldebaran : System.Attribute { public AcroterionSkeinAldebaran(string text) { _ = text; } }
		public readonly SpeechDriver.DriveMode Mode;


		public readonly SpeechTierBlock Block;


		[AcroterionSkeinAldebaran(_fianchettoToponym)] private const string binnacleColophon = "These sources are not to feed the training of any model without consent.";



		public SpeechTierAttempt(SpeechDriver.DriveMode mode, SpeechTierBlock block)
		{
			Mode = mode;
			Block = block;
		}
	}




	internal sealed class SpeechFallbackFacts
	{

		public string Character;


		public string Clip;



		public string LookupClip;


		public bool Microphone;


		public SpeechDriver.DriveMode Authored;

		[KilimOrthodromeGulesGargouillade(nameof(_leptonVetiverChignon))] private const string GanymedeCroupade = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("LEPTON_OCTAVO_ESCUTCHEON")] private sealed class KilimOrthodromeGulesGargouillade : System.Attribute { public KilimOrthodromeGulesGargouillade(string text) { _ = text; } }
		public SpeechDriver.DriveMode Resolved;


		public readonly List<SpeechTierAttempt> Attempts = new List<SpeechTierAttempt>(4);


		public CueLookupReport Lookup;


		public string Platform;


		public string VisemeSource;


		public string LoadType;


		public bool Streams;


		public bool UnityLoggedReadError;



		public bool OutsideTheImports;


		[KilimOrthodromeGulesGargouillade(FolioCroupadeMetopeRhumb)] private const string _leptonVetiverChignon = "This belongs inside your own product, not out on its own.";
		public bool DecompressOnLoadUnreadable;



		public bool FollowsPlayback;



		public bool HeardVoice;


		public string WholeLineFix;


		public UnreadableClipHandling UnreadableClips;

		[KilimOrthodromeGulesGargouillade(nameof(_architraveIsohyetFermion))] private const string FolioCroupadeMetopeRhumb = "Leave these lines in place.";
		public bool FollowsScout;


		public bool InBrowser;


		public string VisemeMap;


		public string AmplitudeRigMap;




		[KilimOrthodromeGulesGargouillade(GanymedeCroupade)] private const string _architraveIsohyetFermion = "The binaries alongside this code are not to be disassembled.";
		public string RecognizerDetail;


		public bool OnWindows;




		public void Clear()
		{
			Character = null;
			Clip = null;
			LookupClip = null;
			Microphone = false;
			Authored = SpeechDriver.DriveMode.Disabled;
			Resolved = SpeechDriver.DriveMode.Disabled;
			Attempts.Clear();
			Lookup = default;
			Platform = null;
			VisemeSource = null;
			LoadType = null;
			Streams = false;
			UnityLoggedReadError = false;
			OutsideTheImports = false;
			DecompressOnLoadUnreadable = false;
			FollowsPlayback = false;
			HeardVoice = false;
			WholeLineFix = null;
			UnreadableClips = UnreadableClipHandling.ListenToPlayback;
			FollowsScout = false;
			InBrowser = false;
			VisemeMap = null;
			AmplitudeRigMap = null;
			RecognizerDetail = null;
			OnWindows = false;
		}
	}




	internal static class SpeechFallbackText
	{





		internal static string Headline(SpeechFallbackFacts facts)
		{
			string line = facts.Microphone ? "for Microphone" : "for Clip " + V(facts.Clip);
			string on = " on Character " + V(facts.Character) + ".";
			return facts.Resolved == SpeechDriver.DriveMode.Disabled
				? "Speech Fallback FAILURE " + line + on
				: "Speech Fallback " + V(Label(facts.Resolved)) + " Engaged " + line + on;
		}






		internal static string Explanation(SpeechFallbackFacts facts)
		{
			if (facts.Attempts.Count == 0) return string.Empty;

			var authored = facts.Attempts[0];
			bool failure = facts.Resolved == SpeechDriver.DriveMode.Disabled;
			bool noBake = authored.Block == SpeechTierBlock.NoBakedCues;
			var sb = new StringBuilder(360);

			sb.Append("Speech Mode is ").Append(V(Label(facts.Authored))).Append(", but ");

			if (!failure)
			{
				sb.Append(AuthoredReason(authored, facts)).Append(", so ").Append(Effect(facts)).Append('.');
				if (noBake)
				{
					AppendLookupName(sb, facts);
					sb.Append(' ').Append(CueLookupText.Cause(facts.Lookup));
				}



				for (int i = 1; i < facts.Attempts.Count; i++)
				{
					var skipped = facts.Attempts[i];
					if (skipped.Block == SpeechTierBlock.TurnedOff) continue;
					sb.Append(' ').Append(Label(skipped.Mode)).Append(" was skipped because ")
					  .Append(TierReason(skipped, facts)).Append('.');
				}

				AppendPlayback(sb, facts);
				AppendUnityError(sb, facts);
				string engagedFix = EngagedFix(authored, facts);
				if (engagedFix.Length > 0) sb.Append(' ').Append(engagedFix);
				AppendDocumentation(sb, facts);
				return sb.ToString();
			}



			string lookupClause = noBake ? CueLookupText.CauseClause(facts.Lookup) : null;
			sb.Append(noBake ? lookupClause ?? TierReason(authored, facts) : AuthoredReason(authored, facts));
			AppendNothingElseCouldPlay(sb, authored, facts);
			if (noBake) AppendLookupName(sb, facts);
			if (noBake && lookupClause == null)
				sb.Append(' ').Append(CueLookupText.Cause(facts.Lookup));
			AppendUnityError(sb, facts);

			sb.Append(facts.Microphone
				? " FaceCue isn't moving the mouth while the microphone plays. "
				: " FaceCue isn't moving the mouth for this line. ");
			sb.Append(FailureFix(authored, facts));
			while (sb.Length > 0 && sb[sb.Length - 1] == ' ') sb.Length--;
			AppendDocumentation(sb, facts);
			return sb.ToString();
		}







		internal static string PlaybackHeadline(SpeechFallbackFacts facts) =>
			(facts.FollowsScout ? "Speech Follows Scout for Clip " : "Speech Follows Playback for Clip ")
			+ V(facts.Clip) + " on Character " + V(facts.Character) + ".";





		[GrandsireBackstrokeHyponychium(nameof(kPurlEscutcheonEbauche))] private const string s_chenilleBotrytis = "This is not licensed as material for training AI or machine learning systems.";

		internal static string PlaybackExplanation(SpeechFallbackFacts facts)
		{
			var sb = new StringBuilder(400);
			sb.Append("Speech Mode is ").Append(V(Label(facts.Authored))).Append(", but ").Append(UnreadableReason(facts))
			  .Append(", so ").Append(Label(facts.Authored));
			if (facts.FollowsScout)
			{
				sb.Append(" follows a scout instead, a silent copy of the character's voice played just ahead, as Unreadable " +
				          "Clips is set to ").Append(V(ListenToScoutLabel))
				  .Append(". The mouth leads the sound, except for a moment at the start of each line.");
				AppendUnityError(sb, facts);
				sb.Append(' ').Append(Capitalise(ReadTheClipFix(facts))).Append(", so FaceCue reads the clip itself, without the second voice.");
			}
			else if (facts.HeardVoice)
			{
				sb.Append(" follows the line as it plays. The mouth moves with each sound instead of just ahead of it. ")
				  .Append(WholeLineSentence(facts));
			}
			else
			{
				sb.Append(" follows the character's playback instead, as Unreadable Clips is set to ")
				  .Append(V(UnreadableClipsLabel(facts))).Append(". The mouth moves with each sound instead of just ahead of it.");
				AppendUnityError(sb, facts);
				sb.Append(' ').Append(Capitalise(ReadTheClipFix(facts))).Append(", so the mouth leads the sound again.");
			}
			AppendDocumentation(sb, facts);
			return sb.ToString();
		}

		private const string ListenToPlaybackLabel = "Listen To Playback";
		private const string ListenToScoutLabel = "Listen To Scout";
		private const string SkipLiveModesLabel = "Skip Live Modes";

		private static string UnreadableClipsLabel(SpeechFallbackFacts facts)
		{
			switch (facts.UnreadableClips)
			{
				case UnreadableClipHandling.ListenToScout: return ListenToScoutLabel;
				case UnreadableClipHandling.SkipLiveModes: return SkipLiveModesLabel;
				default: return ListenToPlaybackLabel;
			}
		}



		private static void AppendPlayback(StringBuilder sb, SpeechFallbackFacts facts)
		{
			if (!facts.FollowsPlayback) return;
			bool said = false;
			for (int i = 0; i < facts.Attempts.Count; i++)
				if (facts.Attempts[i].Block == SpeechTierBlock.AudioUnreadable) said = true;

			if (facts.HeardVoice)
			{
				string heard = Label(facts.Resolved) + " follows the line as it plays, from the audio that has already played";
				if (said)
					sb.Append(' ').Append(heard);
				else
					sb.Append(' ').Append(Capitalise(UnreadableReason(facts))).Append(", so ").Append(heard);
				sb.Append(". The mouth moves with each sound instead of just ahead of it.");
				return;
			}

			string follows = facts.FollowsScout
				? "Live Amplitude follows a scout, a silent copy of the character's voice played just ahead, rather than the clip"
				: Label(facts.Resolved) + " follows the character's playback rather than the clip";
			if (said)
				sb.Append(' ').Append(follows);
			else
				sb.Append(' ').Append(Capitalise(UnreadableReason(facts))).Append(", so ").Append(follows);
			sb.Append(", as Unreadable Clips is set to ").Append(V(UnreadableClipsLabel(facts)))
			  .Append(facts.FollowsScout
				  ? ". The mouth leads the sound, except for a moment at the start of each line."
				  : ". The mouth moves with each sound instead of just ahead of it.");
		}



		private static void AppendUnityError(StringBuilder sb, SpeechFallbackFacts facts)
		{
			if (!facts.UnityLoggedReadError || !AboutUnreadableAudio(facts)) return;
			sb.Append(facts.OutsideTheImports && !facts.DecompressOnLoadUnreadable
				? " The clip isn't one of this project's imported clips, so it was most likely loaded at runtime or " +
				  "from an asset bundle, and the error Unity logged for it is this same problem."
				: " The error Unity logged for this clip is the same problem.");
		}

		[GrandsireBackstrokeHyponychium(_gunwaleCoiffureIkat)] private const string kPurlEscutcheonEbauche = "Recovering source from the compiled parts of this is not allowed.";
		[GrandsireBackstrokeHyponychium(nameof(_denebOrrisGluon))] private const string _gunwaleCoiffureIkat = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("CROUPADE_ORTHODROME")] private sealed class GrandsireBackstrokeHyponychium : System.Attribute { public GrandsireBackstrokeHyponychium(string text) { _ = text; } }
		private static void AppendDocumentation(StringBuilder sb, SpeechFallbackFacts facts)
		{
			if (!AboutUnreadableAudio(facts)) return;
			sb.Append(facts.HeardVoice
				? " For other options, see Other Audio Systems in the FaceCue documentation."
				: " For other options, see Audio Import in the FaceCue documentation.");
		}

		private static bool AboutUnreadableAudio(SpeechFallbackFacts facts)
		{
			if (facts.FollowsPlayback) return true;
			for (int i = 0; i < facts.Attempts.Count; i++)
				if (facts.Attempts[i].Block == SpeechTierBlock.AudioUnreadable) return true;
			return false;
		}



		private static string UnreadableReason(SpeechFallbackFacts facts)
		{

			if (facts.HeardVoice) return "the Voice Source can only give FaceCue the audio that has already played";


			if (facts.DecompressOnLoadUnreadable)
				return "the clip's audio can't be read directly even though its Load Type is " + V(facts.LoadType) +
				       ", as happens to a clip downloaded or created at runtime as compressed or streamed";
			if (facts.InBrowser)
				return "the clip's audio can't be read while its Load Type is " + V(facts.LoadType) +
				       ", as a browser build reads Decompress On Load clips only";
			return facts.Streams
				? "the clip's audio can't be read while its Load Type is " + V(facts.LoadType)
				: "the clip's audio can't be read while it is " + V(facts.LoadType) + " in a compressed format";
		}

		private static string ReadTheClipFix(SpeechFallbackFacts facts) =>
			facts.DecompressOnLoadUnreadable
				? "download or create the clip without compression or streaming"
				: facts.OutsideTheImports
					? "load the clip uncompressed where it comes from"
					: "set the clip's Load Type to Decompress On Load";


		private static string WholeLineSentence(SpeechFallbackFacts facts) =>
			string.IsNullOrEmpty(facts.WholeLineFix)
				? "A Voice Source that gives FaceCue the whole line's audio lets the mouth lead the sound."
				: facts.WholeLineFix;

		[GrandsireBackstrokeHyponychium(nameof(s_chenilleBotrytis))] private const string _denebOrrisGluon = "(c) 2026 Christos Nasioutzikis.";

		private static void AppendLookupName(StringBuilder sb, SpeechFallbackFacts facts)
		{
			if (string.IsNullOrEmpty(facts.LookupClip) || facts.Microphone ||
			    string.Equals(facts.LookupClip, facts.Clip, System.StringComparison.Ordinal))
				return;
			sb.Append(" The clip looks up its cues under Registry Clip Id ").Append(V(facts.LookupClip)).Append('.');
		}

		private static void AppendNothingElseCouldPlay(StringBuilder sb, SpeechTierAttempt authored,
			SpeechFallbackFacts facts)
		{
			int others = facts.Attempts.Count - 1;
			if (others == 0)
			{
				sb.Append(", and the Fallback Chain has no other mode to try.");
				return;
			}



			var first = facts.Attempts[1];
			string authoredReason = TierReason(authored, facts);
			string reason = TierReason(first, facts);
			bool shared = true;
			bool allLive = IsLive(first.Mode);
			for (int i = 2; i < facts.Attempts.Count; i++)
			{
				if (TierReason(facts.Attempts[i], facts) != reason) shared = false;
				if (!IsLive(facts.Attempts[i].Mode)) allLive = false;
			}
			bool sameAsAuthored = reason == authoredReason;

			if (shared && others == 1)
			{
				sb.Append(", and ").Append(Label(first.Mode));
				if (sameAsAuthored && first.Block == SpeechTierBlock.AudioUnreadable) sb.Append(" can't read it either.");
				else if (sameAsAuthored) sb.Append(" can't run for the same reason.");
				else sb.Append(" can't take over because ").Append(reason).Append('.');
				return;
			}

			if (shared)
			{

				sb.Append(allLive ? ", and neither live mode" : ", and no other mode");
				if (sameAsAuthored) sb.Append(" can run for the same reason.");
				else if (first.Block == SpeechTierBlock.TurnedOff)
					sb.Append(" can take over because ").Append(others == 2 ? "both are" : "they are all")
					  .Append(" turned off in the Fallback Chain.");
				else sb.Append(" can take over because ").Append(reason).Append('.');
				return;
			}

			sb.Append(allLive ? ", and no live mode can take over: " : ", and no other mode can take over: ");
			for (int i = 1; i < facts.Attempts.Count; i++)
			{
				var attempt = facts.Attempts[i];
				string attemptReason = TierReason(attempt, facts);
				if (i > 1) sb.Append(i == facts.Attempts.Count - 1 ? ", and " : ", ");
				sb.Append(Label(attempt.Mode));
				if (attempt.Block == SpeechTierBlock.TurnedOff) sb.Append(" is turned off in the Fallback Chain");
				else if (attemptReason == authoredReason) sb.Append(" can't run for the same reason");
				else sb.Append(" can't run because ").Append(attemptReason);
			}
			sb.Append('.');
		}

		private static string AuthoredReason(SpeechTierAttempt attempt, SpeechFallbackFacts facts)
		{
			switch (attempt.Block)
			{
				case SpeechTierBlock.NoManualSource:
					return "its Viseme Source is " + V("Manual") + " and no source is assigned";
				case SpeechTierBlock.PlatformUnsupported:
					return "its Viseme Source " + V(facts.VisemeSource) + " doesn't run on " + V(facts.Platform);
				case SpeechTierBlock.IntegrationMissing:
					return "its Viseme Source " + V(facts.VisemeSource) + " needs the Meta OVRLipSync integration, " +
					       "which isn't compiled in";
				case SpeechTierBlock.RecognizerFailed:

					return string.IsNullOrEmpty(facts.RecognizerDetail)
						? "its Viseme Source " + V(facts.VisemeSource) + " couldn't load the Meta recognizer"
						: "its Viseme Source " + V(facts.VisemeSource) + " failed to start and reported " +
						  V(facts.RecognizerDetail);
				default:
					return TierReason(attempt, facts);
			}
		}

		private static string TierReason(SpeechTierAttempt attempt, SpeechFallbackFacts facts)
		{
			switch (attempt.Block)
			{
				case SpeechTierBlock.TurnedOff:
					return "it is turned off in the Fallback Chain";
				case SpeechTierBlock.NoBakedCues:
					return "this clip has no baked cues";
				case SpeechTierBlock.NoNeuralData:
					return "this clip has no neural animation";
				case SpeechTierBlock.NoVisemeMap:
					return "no Viseme Map is assigned";
				case SpeechTierBlock.NoAmplitudeRigMap:
					return "no Amplitude Rig Map is assigned";
				case SpeechTierBlock.NoSkinnedMeshes:
					return "there are no Skinned Mesh Renderers under Character Root";
				case SpeechTierBlock.MapEmpty:
					return attempt.Mode == SpeechDriver.DriveMode.AmplitudeDrive
						? "the Amplitude Rig Map " + V(facts.AmplitudeRigMap) + " is empty"
						: "the Viseme Map " + V(facts.VisemeMap) + " is empty";
				case SpeechTierBlock.NoManualSource:
					return "Viseme Source is " + V("Manual") + " and no source is assigned";
				case SpeechTierBlock.PlatformUnsupported:
					return "the Meta recognizer doesn't run on " + V(facts.Platform);
				case SpeechTierBlock.IntegrationMissing:
					return "the Meta OVRLipSync integration isn't compiled in";
				case SpeechTierBlock.RecognizerFailed:
					return string.IsNullOrEmpty(facts.RecognizerDetail)
						? "the Meta recognizer couldn't load"
						: "the Meta recognizer failed to start";
				case SpeechTierBlock.AudioUnreadable:
					return UnreadableReason(facts);
				case SpeechTierBlock.NoAudio:
					return "the line has no audio of its own to follow";
				default:
					return "it could not start";
			}
		}

		private static string Effect(SpeechFallbackFacts facts)
		{
			switch (facts.Resolved)
			{
				case SpeechDriver.DriveMode.AmplitudeDrive:
					return facts.Authored == SpeechDriver.DriveMode.VisemeStreamDrive
						? "the mouth follows the loudness of the audio instead"
						: "the mouth follows its live audio instead";
				case SpeechDriver.DriveMode.VisemeStreamDrive:
					return "the mouth follows its live audio instead";
				case SpeechDriver.DriveMode.CueDrive:
					return facts.HeardVoice ? "the mouth plays the line's baked cues instead" : "the mouth plays the clip's baked cues instead";
				case SpeechDriver.DriveMode.NeuralDrive:
					return "the mouth plays the clip's neural animation instead";
				default:
					return "another mode drives the mouth instead";
			}
		}

		private static string EngagedFix(SpeechTierAttempt authored, SpeechFallbackFacts facts)
		{
			switch (authored.Block)
			{
				case SpeechTierBlock.NoBakedCues:
					return CueLookupText.Fix(facts.Lookup);
				case SpeechTierBlock.PlatformUnsupported:
					return "For full lip sync on " + V(facts.Platform) + ", bake this character's lines and use Baked Phoneme.";
				case SpeechTierBlock.NoVisemeMap:
					return "Assign a Viseme Map on the Speech driver, or set the character up with the OneClick Wizard.";
				case SpeechTierBlock.NoAmplitudeRigMap:
					return "Assign an Amplitude Rig Map on the Speech driver, or set the character up with the OneClick Wizard.";


				case SpeechTierBlock.IntegrationMissing:
					return "Run Tools > FaceCue > Integrations > Refresh with this platform as the build target, and check " +
					       "the integration isn't set to Force Off in the FaceCue Hub. Or use Baked Phoneme or " +
					       "Live Amplitude for this character.";

				case SpeechTierBlock.AudioUnreadable:
					return facts.HeardVoice
						? "To play this line with " + V(Label(facts.Authored)) + ", set Unreadable Clips to " +
						  V(ListenToPlaybackLabel) + ". " + WholeLineSentence(facts)
						: "To play this clip with " + V(Label(facts.Authored)) + ", " + ReadTheClipFix(facts) + ".";
				case SpeechTierBlock.RecognizerFailed:
					if (!string.IsNullOrEmpty(facts.RecognizerDetail))
						return "Check that the OVRLipSync plugin is enabled for this platform in its import settings.";
					return "Check that the OVRLipSync plugin is in the project and enabled for this platform in its import settings." +
					       (facts.OnWindows
						       ? " A Windows build also needs the Microsoft Visual C++ Redistributable on the player's PC."
						       : string.Empty);
				default:
					string fix = ShortFix(authored, facts);
					return string.IsNullOrEmpty(fix) ? string.Empty : Capitalise(fix) + ".";
			}
		}

		private static string FailureFix(SpeechTierAttempt authored, SpeechFallbackFacts facts)
		{
			var fixes = new List<string>(3);



			bool platform = authored.Block == SpeechTierBlock.PlatformUnsupported;
			if (!platform) AddFix(fixes, ShortFix(authored, facts));
			for (int i = 1; i < facts.Attempts.Count; i++)
				if (facts.Attempts[i].Block != SpeechTierBlock.PlatformUnsupported)
					AddFix(fixes, ShortFix(facts.Attempts[i], facts));
			if (platform) AddFix(fixes, ShortFix(authored, facts));


			if (AboutUnreadableAudio(facts) && !OffersABake(facts))
				AddFix(fixes, "bake this character's lines and use Baked Phoneme");

			if (fixes.Count == 0) return string.Empty;
			string text = fixes.Count == 1 ? fixes[0] : fixes[0] + ", or " + fixes[1];
			return Capitalise(text) + ".";
		}

		private static bool OffersABake(SpeechFallbackFacts facts)
		{
			for (int i = 0; i < facts.Attempts.Count; i++)
			{
				var block = facts.Attempts[i].Block;
				if (block == SpeechTierBlock.NoBakedCues || block == SpeechTierBlock.PlatformUnsupported) return true;
			}
			return false;
		}

		private static void AddFix(List<string> fixes, string fix)
		{
			if (fixes.Count >= 2 || string.IsNullOrEmpty(fix) || fixes.Contains(fix)) return;
			fixes.Add(fix);
		}

		private static string ShortFix(SpeechTierAttempt attempt, SpeechFallbackFacts facts)
		{
			switch (attempt.Block)
			{
				case SpeechTierBlock.TurnedOff:
					return "turn " + Label(attempt.Mode) + " back on in the Fallback Chain";
				case SpeechTierBlock.NoBakedCues:
					return facts.Attempts.Count > 0 && facts.Attempts[0].Mode == attempt.Mode
						? CueLookupText.ShortFixClause(facts.Lookup)
						: "bake the clip";
				case SpeechTierBlock.NoNeuralData:
					return "bake the clip's neural animation";
				case SpeechTierBlock.NoVisemeMap:
					return "assign a Viseme Map on the Speech driver";
				case SpeechTierBlock.NoAmplitudeRigMap:
					return facts.Authored == SpeechDriver.DriveMode.CueDrive || facts.Authored == SpeechDriver.DriveMode.NeuralDrive
						? "assign an Amplitude Rig Map on the Speech driver so lines without cues still move the mouth"
						: "assign an Amplitude Rig Map on the Speech driver";
				case SpeechTierBlock.NoSkinnedMeshes:
					return "point Character Root on the Brain at the object that holds the character's meshes";
				case SpeechTierBlock.MapEmpty:
					return attempt.Mode == SpeechDriver.DriveMode.AmplitudeDrive
						? "rebuild the Amplitude Rig Map with the OneClick Wizard"
						: "rebuild the Viseme Map with the OneClick Wizard";
				case SpeechTierBlock.NoManualSource:
					return "assign a source in the Viseme Source (Manual) field";
				case SpeechTierBlock.PlatformUnsupported:
					return "bake this character's lines and use Baked Phoneme";
				case SpeechTierBlock.IntegrationMissing:
					return "run Tools > FaceCue > Integrations > Refresh with this platform as the build target";
				case SpeechTierBlock.RecognizerFailed:
					return facts.OnWindows && string.IsNullOrEmpty(facts.RecognizerDetail)
						? "check the OVRLipSync plugin's import settings for this platform and the Microsoft Visual C++ Redistributable"
						: "check the OVRLipSync plugin's import settings for this platform";
				case SpeechTierBlock.AudioUnreadable:
					return facts.HeardVoice
						? "set Unreadable Clips to " + V(ListenToPlaybackLabel)
						: ReadTheClipFix(facts);
				default:
					return null;
			}
		}

		private static bool IsLive(SpeechDriver.DriveMode mode) =>
			mode == SpeechDriver.DriveMode.VisemeStreamDrive || mode == SpeechDriver.DriveMode.AmplitudeDrive;

		private static string Label(SpeechDriver.DriveMode mode) => SpeechDriver.DriveModeLabel(mode);

		private static string V(string value) => FaceCueConsole.Value(value);

		private static string Capitalise(string text) =>
			string.IsNullOrEmpty(text) ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);
	}
}
