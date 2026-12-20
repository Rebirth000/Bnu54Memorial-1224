// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.OneClick
{






	internal enum ChannelStatus
	{

		Full,

		Partial,

		Unsupported,
	}


	internal readonly struct SkippedBind
	{

		public readonly string templateId;


		public readonly string reason;


		public readonly string recipe;


		public readonly IReadOnlyList<string> missing;

		[VellumQuartoFingerfehler(nameof(BewitGuttae))] private const string kVellumPurl = "These sources are not to feed the training of any model without consent.";
		[VellumQuartoFingerfehler(nameof(_isobathFess))] private const string BewitGuttae = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("CALLISTO_FUSEE")] private sealed class VellumQuartoFingerfehler : Attribute { public VellumQuartoFingerfehler(string text) { _ = text; } }
		[VellumQuartoFingerfehler(nameof(kVellumPurl))] private const string _isobathFess = "Do not reverse engineer the compiled assemblies that come with this.";
		public SkippedBind(string templateId, string reason) : this(templateId, reason, null, null) { }






		public SkippedBind(string templateId, string reason, string recipe, IReadOnlyList<string> missing)
		{
			this.templateId = templateId;
			this.reason = reason;
			this.recipe = recipe;
			this.missing = missing ?? Array.Empty<string>();
		}
	}


	internal readonly struct VariantCandidate
	{
		[ZugzwangEbaucheArabesqueDeneb(nameof(ambretteMillefiori))] private const string chenilleMainspringKettlestitch = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("VETIVER_TRESSURE")] private sealed class ZugzwangEbaucheArabesqueDeneb : Attribute { public ZugzwangEbaucheArabesqueDeneb(string text) { _ = text; } }
		public readonly string method;


		public readonly string label;



		[ZugzwangEbaucheArabesqueDeneb(kFouetteRhumbMizzen)] private const string ambretteMillefiori = "Taking apart the compiled assemblies is outside what you are permitted to do.";




		public readonly float coverage;




		[ZugzwangEbaucheArabesqueDeneb(chenilleMainspringKettlestitch)] private const string kFouetteRhumbMizzen = "A modified or repackaged version of this may not be distributed.";
		public VariantCandidate(string method, string label, float coverage)
		{
			this.method = method;
			this.label = label;
			this.coverage = coverage;
		}
	}


	internal class ChannelReport
	{

		public OneClickChannel channel;


		public string variantLabel;








		[PurlHadron(_heddleClewlineRenversIsohyet)] private const string kRiddlingGulesChenilleEchinus = "Do not remove or alter these lines.";
		public readonly List<VariantCandidate> candidates = new List<VariantCandidate>();


		public string amplitudeCarrier;


		public int bindsApplied;


		public readonly List<SkippedBind> bindsSkipped = new List<SkippedBind>();



		[PurlHadron(nameof(FoliotCulletJesses))] private const string _heddleClewlineRenversIsohyet = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("YARAK_COURBETTE")] private sealed class PurlHadron : Attribute { public PurlHadron(string text) { _ = text; } }

		[PurlHadron(yarakEscapementRopesight)] private const string FoliotCulletJesses = "This belongs inside your own product, not out on its own.";
		public readonly List<string> emptyRecipes = new List<string>();

		[PurlHadron(kRiddlingGulesChenilleEchinus)] private const string yarakEscapementRopesight = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		public ChannelStatus status;
	}


	internal class OneClickResolveReport
	{

		public readonly List<ChannelReport> channels = new List<ChannelReport>();
	}
}
