// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	public abstract partial class FaceCueDialogueToolManager
	{
#if UNITY_EDITOR
		private bool _warnedNoConversation;
#endif

		/// <summary>
		/// Whether <see cref="MakeDefaultManager{T}"/> made this manager because the scene had none.
		/// </summary>
		/// <remarks>
		/// Set before the manager's <c>OnEnable</c> runs, so a manager can tell from its first enable that a scene's own
		/// manager should take over from it.
		/// </remarks>
		protected bool MadeAtRuntime { get; private set; }

		/// <summary>
		/// Adds a manager with the default settings to a new object that survives scene loads, and warns that it did.
		/// </summary>
		/// <typeparam name="T">The tool's manager type.</typeparam>
		/// <param name="objectName">The name of the object the manager is added to.</param>
		/// <param name="headline">The warning's headline, saying what was added.</param>
		/// <param name="explanation">The warning's explanation: what needed a manager, and where to add one with chosen
		/// settings.</param>
		/// <returns>The new manager, enabled, with <see cref="MadeAtRuntime"/> set.</returns>
		/// <remarks>
		/// For a bridge or a command that finds no manager in the scene. Call it once and keep the result, since every call
		/// makes another manager.
		/// </remarks>
		protected static T MakeDefaultManager<T>(string objectName, string headline, string explanation)
			where T : FaceCueDialogueToolManager
		{
			var holder = new GameObject(objectName);
			DontDestroyOnLoad(holder);

			holder.SetActive(false);
			var manager = holder.AddComponent<T>();
			manager.MadeAtRuntime = true;
			holder.SetActive(true);
			FaceCueConsole.Warning(headline, explanation, manager);
			return manager;
		}

		/// <summary>
		/// Warns, in the editor and once per manager, that the game added or removed a participant while no conversation
		/// was running for it to change.
		/// </summary>
		/// <param name="participant">The object the game named. May be null.</param>
		/// <param name="added">True for an addition, false for a removal.</param>
		/// <param name="toolName">The dialogue tool's name, such as <c>Yarn Spinner</c>.</param>
		/// <remarks>Players say nothing, since the call changes nothing either way.</remarks>
		protected void WarnNoConversationForParticipant(Component participant, bool added, string toolName)
		{
#if UNITY_EDITOR
			if (_warnedNoConversation) return;
			_warnedNoConversation = true;
			string who = participant != null ? FaceCueConsole.CharacterName(participant) : string.Empty;
			FaceCueConsole.Warning(
				(added ? "Participant " + FaceCueConsole.Value(who) + " Not Added" : "Participant " + FaceCueConsole.Value(who) +
					" Not Removed") + ", No Conversation Running.",
				"The " + toolName + " Integration Manager was asked to " + (added ? "add" : "remove") + " a participant while " +
				"the conversation named was not running, so nothing changed. Call it once the conversation has started, " +
				"from its first line on. This warning shows once.",
				participant != null ? participant : this);
#endif
		}
	}
}
