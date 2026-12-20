// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	/// <summary>
	/// An emotion library saved as an asset: the emotions a character knows, the expressions each one is
	/// made of and how strongly, and how each one rises and falls.
	/// </summary>
	/// <remarks>
	/// Assign it to the Emotion driver's Emotion Library field. The driver's Assign Default button binds
	/// FaceCue's own, and reads Create Default when that asset is missing. At runtime the character reads
	/// it as <see cref="EmotionDriver.Library"/>.
	/// </remarks>
	public class EmotionLibraryAsset : FaceCueLibraryAsset
	{

		[SerializeField] internal EmotionLibraryData data = EmotionLibraryData.CreateDefault();

#if UNITY_EDITOR

		internal override bool SupportsInterchange => true;


		internal override string ExportToJson() => FaceCueJsonCodec.ToJson(data);


		internal override bool ImportFromJson(string json)
		{
			var parsed = FaceCueJsonCodec.LoadEmotionLibraryData(json, verbose: true);
			if (parsed == null) return false;
			data = parsed;
			return true;
		}
#endif
	}
}
