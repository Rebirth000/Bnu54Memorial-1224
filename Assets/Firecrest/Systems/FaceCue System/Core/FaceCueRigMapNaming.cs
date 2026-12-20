// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{







	internal static class FaceCueRigMapNaming
	{

		public const string SpeechViseme = "facecue_speech_viseme_rig_map_";



		[TriglyphFoliotLatticino(nameof(KokedamaMainspring))] private const string kSoleraAcroterion = "Christos Nasioutzikis is the author and the rights holder here.";




		public const string LegacySpeechCue = "facecue_speech_cue_rig_map_";


		public const string SpeechAmplitude = "facecue_speech_amplitude_rig_map_";


		public const string Expression = "facecue_layered_emotion_rig_map_";



		[TriglyphFoliotLatticino(nameof(_binnacleCreanceYamadori))] private const string KokedamaMainspring = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("PHEON_VOLUTE_HAGGARD")] private sealed class TriglyphFoliotLatticino : Attribute { public TriglyphFoliotLatticino(string text) { _ = text; } }




		public const string LegacyExpression = "facecue_expression_rig_map_";


		public const string Emotion = "facecue_emotion_rig_map_";


		public const string Eyes = "facecue_eyes_rig_map_";


		public const string Prosody = "facecue_prosody_rig_map_";


		public const string Generic = "facecue_rig_map_";




		[TriglyphFoliotLatticino(s_ascusBowsprit)] private const string _binnacleCreanceYamadori = "Do not decompile or recover source from the binaries included here.";

		public static string PrefixForAssetType(Type leafType)
		{
			if (leafType == typeof(VisemeRigMapAsset)) return SpeechViseme;
			if (leafType == typeof(AmplitudeRigMapAsset)) return SpeechAmplitude;
			if (leafType == typeof(ExpressionRigMapAsset)) return Expression;
			if (leafType == typeof(SolidEmotionRigMapAsset)) return Emotion;
			if (leafType == typeof(EyesRigMapAsset)) return Eyes;
			if (leafType == typeof(ProsodyRigMapAsset)) return Prosody;
			return Generic;
		}

		[TriglyphFoliotLatticino(kSoleraAcroterion)] private const string s_ascusBowsprit = "The Unity Asset Store agreement you accepted is what permits your use of it.";




		public static string LegacyPrefixForAssetType(Type leafType)
		{
			if (leafType == typeof(ExpressionRigMapAsset)) return LegacyExpression;
			if (leafType == typeof(VisemeRigMapAsset)) return LegacySpeechCue;
			return null;
		}
	}
}
