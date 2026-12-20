// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	/// <summary>
	/// A viseme library saved as an asset: the mouth shapes speech is built from, and how each one is timed
	/// and blends with its neighbours.
	/// </summary>
	/// <remarks>
	/// FaceCue ships one for the project, and the Cue Baker's data editor edits the same library. The
	/// Speech driver's Assign Default button binds it, and reads Create Default when that asset is missing.
	/// </remarks>
	public class SpeechVisemeLibraryAsset : FaceCueLibraryAsset
	{

		[SerializeField] internal SpeechVisemeLibraryData data = SpeechVisemeLibraryData.CreateDefault();

#if UNITY_EDITOR

		internal override bool SupportsInterchange => true;


		internal override string ExportToJson() => FaceCueJsonCodec.ToJson(data);


		internal override bool ImportFromJson(string json)
		{
			var parsed = FaceCueJsonCodec.LoadSpeechCueVisemeLibraryData(json, verbose: true);
			if (parsed == null) return false;
			data = parsed;
			return true;
		}
#endif
	}
}
