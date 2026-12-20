// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if FACECUE_DIALOGUE_SYSTEM
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	/// <summary>
	/// The Dialogue System's SMS dialogue UI, with FaceCue's tags taken out of every message it shows, the history it
	/// restores from a saved game included.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Use it in place of the Dialogue System's SMS Dialogue UI component. Every setting carries over: on an existing UI,
	/// use <b>Replace with FaceCue SMS Dialogue UI</b> on the component's context menu, or the button on the
	/// <see cref="FaceCueDialogueSystemIntegrationManager"/> that replaces every one in the open scene.
	/// </para>
	/// <para>
	/// Messages are cleaned as the integration manager's
	/// <see cref="FaceCueDialogueSystemIntegrationManager.CleanForDisplay"/> cleans them, with the tags it keeps. While the
	/// manager's <see cref="FaceCueDialogueSystemIntegrationManager.CleanShownText"/> is off, enabled or not, the messages
	/// pass through untouched, as the Dialogue System's own SMS UI shows them. An SMS UI of your own can do the same in its
	/// own <c>AddMessage</c>.
	/// </para>
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/FaceCue SMS Dialogue UI")]
	public class FaceCueSMSDialogueUI : SMSDialogueUI
	{
		private FaceCueDialogueSystemIntegrationManager _manager;

		/// <summary>
		/// Cleans the message's text of FaceCue's tags, then adds it to the UI as the Dialogue System's SMS UI does.
		/// </summary>
		/// <param name="subtitle">The message to add, a live line or one restored from a saved game.</param>
		protected override void AddMessage(Subtitle subtitle)
		{
			if (subtitle != null && subtitle.formattedText != null)
			{
				if (_manager == null && DialogueManager.hasInstance)
					_manager = DialogueManager.instance.GetComponent<FaceCueDialogueSystemIntegrationManager>();
				subtitle.formattedText.text = _manager != null
					? _manager.CleanForDisplay(subtitle.formattedText.text, DisplayTextKind.Subtitle, subtitle.activeConversationRecord)
					: FaceCueDisplayText.Clean(new FaceCueDisplayLine
					{
						Text = subtitle.formattedText.text,
						Kind = DisplayTextKind.Subtitle,
					});
			}
			base.AddMessage(subtitle);
		}
	}
}
#endif
