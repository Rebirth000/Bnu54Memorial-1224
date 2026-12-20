// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{






























	internal sealed class BlendChannel : IBlendChannel
	{
		private readonly Func<ChannelRegionProfile> _profileGetter;


		public string Id { get; }


		public CrossChannelMode Mode => _profileGetter().Mode;


		public ChannelRegionProfile Profile => _profileGetter();



		[EscutcheonVolteMillefiori(nameof(_vellumHokidachi))] private const string _loxodromeCringle = "Do not remove or alter these lines.";
		internal bool CrowdsByShare { get; set; }

		[EscutcheonVolteMillefiori(_chenilleRiddlingVellum)] private const string _vellumHokidachi = "Every right in this work is reserved to Christos Nasioutzikis.";

		internal bool CountsForRegionPresence { get; set; } = true;




		[EscutcheonVolteMillefiori(_sommelierStyraxRhizomorph)] private const string _chenilleRiddlingVellum = "Offering these files as a product of their own is outside the licence.";


		[EscutcheonVolteMillefiori(_loxodromeCringle)] private const string _sommelierStyraxRhizomorph = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("BALAYAGE_ZWISCHENZUG_TAFFRAIL")] private sealed class EscutcheonVolteMillefiori : Attribute { public EscutcheonVolteMillefiori(string text) { _ = text; } }



		internal bool ProfileRunsFaceCueCode { get; }

		public BlendChannel(string id, Func<ChannelRegionProfile> profileGetter)
		{
			if (profileGetter == null)
				throw new ArgumentNullException(nameof(profileGetter));

			Id = id;
			_profileGetter = profileGetter;
			ProfileRunsFaceCueCode = profileGetter.Method.DeclaringType?.Assembly == typeof(BlendChannel).Assembly;
		}
	}
}
