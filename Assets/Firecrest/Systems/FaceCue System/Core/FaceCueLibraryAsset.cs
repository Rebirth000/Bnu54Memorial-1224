// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Shared marker base for the FaceCue library ScriptableObjects (viseme,
	/// expression, emotion, eyes, prosody). Holds no data of its own, since each leaf
	/// wraps a different POCO. Its purpose is to let the rig-setup library plumbing be
	/// typed as a library instead of <see cref="UnityEngine.Object"/>, while each
	/// channel's picker still constrains to its concrete leaf via the field type.
	/// </summary>
	public abstract class FaceCueLibraryAsset : ScriptableObject
	{
#if UNITY_EDITOR






		internal virtual bool SupportsInterchange => false;



		internal virtual string ExportToJson() => null;








		internal virtual bool ImportFromJson(string json) => false;
#endif
	}
}
