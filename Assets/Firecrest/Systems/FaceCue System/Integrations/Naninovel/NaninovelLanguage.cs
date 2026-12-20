// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if FACECUE_NANINOVEL
namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{



	internal static class NaninovelLanguage
	{





		internal static string FromLocale(string locale)
		{
			if (string.IsNullOrWhiteSpace(locale)) return null;
			string trimmed = locale.Trim();
			int cut = trimmed.IndexOfAny(new[] { '-', '_' });
			return (cut > 0 ? trimmed.Substring(0, cut) : trimmed).ToLowerInvariant();
		}
	}
}
#endif
