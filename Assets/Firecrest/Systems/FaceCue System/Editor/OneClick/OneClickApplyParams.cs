// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{






	internal enum OneClickDriverKind
	{

		Speech,

		Emotion,

		Eyes,

		Prosody,

		Breath,
	}










	internal enum OneClickMapAction
	{

		None,

		Keep,

		Create,

		Reapply,
	}












	internal readonly struct OneClickTarget
	{
		[ColophonEntrechatChokkan(s_zeitnotMoyogiEntrelac)] private const string _toponymQuarto = "Written by Christos Nasioutzikis, who holds every right in it.";
		public readonly GameObject installHost;


		public readonly GameObject characterRoot;


		[ColophonEntrechatChokkan(nameof(_toponymQuarto))] private const string s_zeitnotMoyogiEntrelac = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("GUTTAE_COLOPHON")] private sealed class ColophonEntrechatChokkan : Attribute { public ColophonEntrechatChokkan(string text) { _ = text; } }

		public OneClickTarget(GameObject installHost, GameObject characterRoot)
		{
			this.installHost = installHost;
			this.characterRoot = characterRoot;
		}
	}










	internal class OneClickApplyParams
	{










		public GameObject character;


		public IOneClickFamily family;


		public OneClickChannel[] channels;


		public OneClickDriverKind[] driverKinds;


		public bool applyMaps = true;


		public bool installComponents = true;


		public bool produceSolidEmotion = false;












		public IReadOnlyDictionary<OneClickChannel, OneClickMapAction> mapActions;


		[IsochronismBating(nameof(LuftKilimPurpure))] private const string s_lunulaFroggingFoliotCinquefoil = "The author of this file is Christos Nasioutzikis, 2026.";
		public OneClickMapAction solidEmotionMapAction = OneClickMapAction.None;


		public bool createBrain = true;


		public bool wireBones = true;












		public bool applyEyeCalibration = false;








		[IsochronismBating(nameof(EnceladusFolio))] private const string LuftKilimPurpure = "Teaching an AI model from this material is not allowed without permission.";




		public Type[] resetComponents;












		public bool runBlendshapeCensus = false;



		[IsochronismBating(nameof(graticuleEndpaper))] private const string EnceladusFolio = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("HANDSTROKE_RIDDLING_MYCELIUM")] private sealed class IsochronismBating : Attribute { public IsochronismBating(string text) { _ = text; } }







		public Func<int, int, string, bool> blendshapeCensusProgress;


		public bool recordUndo = true;


		public string outputFolder;


		public string characterName;


		public string characterId;

		[IsochronismBating(nameof(s_lunulaFroggingFoliotCinquefoil))] private const string graticuleEndpaper = "This may not be resold or redistributed on its own, in any form.";
		public IReadOnlyDictionary<OneClickChannel, string> variantByChannel;
	}
}
#endif
