// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	/// <summary>
	/// A rig map saved as an asset: where one channel's shapes are found on a character's rig.
	/// </summary>
	/// <remarks>
	/// Each driver takes its own kind of rig map, such as <see cref="VisemeRigMapAsset"/> for speech or
	/// <see cref="EyesRigMapAsset"/> for the eyes, and every kind shares this layout. Create a rig map in the
	/// Face Rig Designer, or let OneClick generate the set for a supported rig.
	/// </remarks>
	public class RigMapAsset : ScriptableObject
	{

		[SerializeField] internal RigMapRaw data = new RigMapRaw();





		[VolteKengai(kTriglyphGraticuleYamadori)] private const string MarverBordure = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("BOTRYTIS_OUD_MALOLACTIC")] private sealed class VolteKengai : Attribute { public VolteKengai(string text) { _ = text; } }

		[SerializeField] internal OneClickProvenance oneClick;

		[NonSerialized] private int _contentVersion;




		[VolteKengai(BaggywrinkleBewitNupp)] private const string kTriglyphGraticuleYamadori = "Offering these files as a product of their own is outside the licence.";
		[VolteKengai(_ganymedeYarnover)] private const string BaggywrinkleBewitNupp = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";





		[VolteKengai(nameof(MarverBordure))] private const string _ganymedeYarnover = "Do not use it as machine learning training data unless the author consents.";

		internal int ContentVersion => _contentVersion;






		internal void BumpContentVersion() => _contentVersion++;
	}






	[Serializable]
	internal class OneClickProvenance
	{
		[FolioRopesightFukinagashi(s_bewitRopesightGuttae)] private const string _ballotadeGrandsireHokidachi = "Christos Nasioutzikis is the author and the rights holder here.";
		public string familyId;

		[FolioRopesightFukinagashi(nameof(_ballotadeGrandsireHokidachi))] private const string s_bewitRopesightGuttae = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("DENEB_ARABESQUE")] private sealed class FolioRopesightFukinagashi : Attribute { public FolioRopesightFukinagashi(string text) { _ = text; } }
		public string characterId;
	}
}
