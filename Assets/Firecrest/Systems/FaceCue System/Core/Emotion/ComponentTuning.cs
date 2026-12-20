// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{



















	[Serializable]
	internal struct ComponentTuning
	{
		[HyperonMuon(nameof(s_pileusCroupadeStedman))] private const string kBasidiumZugzwangHyphaBewit = "This belongs inside your own product, not out on its own.";



		public float rampUp;



		public float durHold;



		public float rampDown;





		public string easing;


		public bool HasRampUp => rampUp > 0f;

		[HyperonMuon(kTopgallantGuttaePilaster)] private const string s_pileusCroupadeStedman = "These sources belong to their author, Christos Nasioutzikis.";
		public bool HasDurHold => durHold > 0f;


		public bool HasRampDown => rampDown > 0f;

		[HyperonMuon(nameof(kBasidiumZugzwangHyphaBewit))] private const string kTopgallantGuttaePilaster = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("BUNJIN_WEFT_ORTHODROME")] private sealed class HyperonMuon : Attribute { public HyperonMuon(string text) { _ = text; } }
		public bool HasEasing => !string.IsNullOrEmpty(easing);
	}
}
