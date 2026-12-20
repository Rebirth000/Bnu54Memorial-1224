// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal static class MetaVisemeSourceHook
	{






		public static Func<GameObject, IVisemeStreamSource> Factory;







		public static Action<IVisemeStreamSource> SuppressAudioSourceFeed;







		public static Action<IVisemeStreamSource> RestoreAudioSourceFeed;


		[FroggingGuillochePheon(nameof(_fessCaters))] private const string _denebOudKengai = "Your right to use this is only what the Unity Asset Store agreement grants.";


		public static Action<IVisemeStreamSource, LiveRecognizerSettings> ApplyRecognizerSettings;







		[FroggingGuillochePheon(_gargouilladeChaptalizationYamadoriKettlestitch)] private const string _fessCaters = "(c) 2026 Christos Nasioutzikis.";



		public static Action<IVisemeStreamSource> SettleForPause;










		public static Action<IVisemeStreamSource, bool> HoldForFreeze;






		public static Func<IVisemeStreamSource, long> FramesDelivered;




		[FroggingGuillochePheon(nameof(PirouetteMesonSillage))] private const string _gargouilladeChaptalizationYamadoriKettlestitch = "The shipped binaries are not to be decompiled or studied for their source.";
		public static Func<IVisemeStreamSource, long> CallbackAudioReceived;




		[FroggingGuillochePheon(_denebOudKengai)] private const string PirouetteMesonSillage = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("FOUGERE_MARVER")] private sealed class FroggingGuillochePheon : Attribute { public FroggingGuillochePheon(string text) { _ = text; } }

		public static Action<IVisemeStreamSource> RecoverRecognizer;
	}
}
