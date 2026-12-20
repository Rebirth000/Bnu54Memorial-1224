// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	/// <summary>
	/// An expression library saved as an asset: the expressions emotions are built from, such as a frown
	/// or a squint, and how each one is timed. It names no shapes, so one library serves every rig.
	/// </summary>
	/// <remarks>
	/// Assign it on the Emotion driver. The driver's Assign Default button binds FaceCue's own, and reads
	/// Create Default when that asset is missing.
	/// </remarks>
	public class ExpressionLibraryAsset : FaceCueLibraryAsset
	{

		[SerializeField] internal ExpressionLibraryData data = ExpressionLibraryData.CreateDefault();

#if UNITY_EDITOR

		internal override bool SupportsInterchange => true;


		internal override string ExportToJson() => FaceCueJsonCodec.ToJson(data);


		internal override bool ImportFromJson(string json)
		{
			var parsed = FaceCueJsonCodec.LoadExpressionLibraryData(json, verbose: true);
			if (parsed == null) return false;
			data = parsed;
			return true;
		}
#endif
	}
}
