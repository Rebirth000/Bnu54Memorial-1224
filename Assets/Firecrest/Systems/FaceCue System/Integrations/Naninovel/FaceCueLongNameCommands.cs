// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if FACECUE_NANINOVEL
using System;
using Naninovel;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	/// <summary>
	/// The Naninovel command <c>@facecueEmotion</c>: the same as <c>@emotion</c>, under a name a game's own command can't take.
	/// </summary>
	/// <seealso cref="FaceCueEmotion"/>
	[Doc("The same as `@emotion`, under a name a game's own command can't take.")]
	[Serializable, Alias("facecueEmotion")]
	public sealed class FaceCueEmotionLongName : FaceCueEmotion
	{
		internal override string Name => "facecueEmotion";
	}

	/// <summary>
	/// The Naninovel command <c>@facecueThink</c>: the same as <c>@think</c>, under a name a game's own command can't take.
	/// </summary>
	/// <seealso cref="FaceCueThinking"/>
	[Doc("The same as `@think`, under a name a game's own command can't take.")]
	[Serializable, Alias("facecueThink")]
	public sealed class FaceCueThinkingLongName : FaceCueThinking
	{
		internal override string Name => "facecueThink";
	}

	/// <summary>
	/// The Naninovel command <c>@facecueGaze</c>: the same as <c>@gaze</c>, under a name a game's own command can't take.
	/// </summary>
	/// <seealso cref="FaceCueGaze"/>
	[Doc("The same as `@gaze`, under a name a game's own command can't take.")]
	[Serializable, Alias("facecueGaze")]
	public sealed class FaceCueGazeLongName : FaceCueGaze
	{
		internal override string Name => "facecueGaze";
	}
}
#endif
