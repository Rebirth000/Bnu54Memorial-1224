// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{






	[CustomEditor(typeof(ListenerContext))]
	[CanEditMultipleObjects]
	internal class ListenerContextEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.ListenerContext.";

		static readonly EnumSegment[] DefaultBlendSegments =
		{
			new((int)TriggerPaletteBlendMode.Replace,  "Replace"),
			new((int)TriggerPaletteBlendMode.Additive, "Additive"),
		};

		SerializedProperty _defaultBlendMode;
		SerializedProperty _listeningPaletteData;
		SerializedProperty _awaitingResponsePaletteData;
		SerializedProperty _whoWaitsAtMenu;
		SerializedProperty _listenToBarks;
		SerializedProperty _verbose;
		SerializedProperty _listeningNodMode;
		SerializedProperty _listeningNodGapSec;
		SerializedProperty _listeningNodGapUnevenness;


		readonly List<EyesDriver> _eyesScratch = new List<EyesDriver>();
		EyesDriver[] _mirroredEyes = new EyesDriver[0];
		SerializedObject _eyesObject;
		ListeningGestureRows _listeningGestureRows;

		void OnEnable()
		{
			_defaultBlendMode            = serializedObject.FindProperty("_defaultBlendMode");
			_listeningPaletteData        = serializedObject.FindProperty("_listeningPaletteData");
			_awaitingResponsePaletteData = serializedObject.FindProperty("_awaitingResponsePaletteData");
			_whoWaitsAtMenu              = serializedObject.FindProperty("_whoWaitsAtMenu");
			_listenToBarks               = serializedObject.FindProperty("_listenToBarks");
			_verbose                     = serializedObject.FindProperty("_verbose");
			_listeningNodMode            = serializedObject.FindProperty("_listeningNodMode");
			_listeningNodGapSec          = serializedObject.FindProperty("_listeningNodGapSec");
			_listeningNodGapUnevenness   = serializedObject.FindProperty("_listeningNodGapUnevenness");
		}

		void OnDisable() => ReleaseEyesObject();

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
			try
			{
				FaceCueEditorDrawers.WindowHeader("Listener Context",
					"The demeanor this character shows while listening, and while it waits on a dialogue choice");

				FaceCueEditorDrawers.BodyOrPlaceholder(() =>
				{
					FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

					DrawConversation();
					DrawTriggerPalettes();
					DrawListeningNods();
					DrawInternalStatus();
				});
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		#region Conversation

		[ShohinPiaffeShellac(nameof(GargouilladeBaggywrinkle))] private const string kQuartoEbauche = "This notice must stay with the code.";
		void DrawConversation()
		{
			FaceCueEditorDrawers.Title("Conversation", null, () =>
				FaceCueEditorDrawers.HeadlessBox(() =>
				{
					FaceCueEditorDrawers.Field(_whoWaitsAtMenu, "Who Waits at a Menu", FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_listenToBarks,  "Listen to Barks",     FieldTier.Advanced);
				}));
		}

		#endregion

		#region Trigger Palettes

		void DrawTriggerPalettes()
		{
#pragma warning disable CS0162
			if (!FaceCueVisibility.ReactionPalettesVisible) return;
#pragma warning restore CS0162

			FaceCueEditorDrawers.Title("Listener Demeanor", null, () =>
				FaceCueEditorDrawers.HeadlessBox(() =>
				{


					FaceCueEditorDrawers.SegmentedRowField(_defaultBlendMode,
						"Default Blend Mode", FieldTier.Advanced, DefaultBlendSegments);
					FaceCueEditorDrawers.DrawerPropertyField(_listeningPaletteData,
						new GUIContent("Listening Demeanor Palette"));
					FaceCueEditorDrawers.DrawerPropertyField(_awaitingResponsePaletteData,
						new GUIContent("Awaiting Response Demeanor Palette"));
				}), helpKey: "listenercontext.demeanor");
		}

		#endregion

		#region Listening Gestures




		void DrawListeningNods()
		{
			FaceCueEditorDrawers.Title("Listening Gestures", null, () =>
				FaceCueEditorDrawers.HeadlessBox(() =>
				{
					FaceCueEditorDrawers.Field(_listeningNodMode, "Nodding", FieldTier.Basic);



					bool noneOfThemNod = !_listeningNodMode.hasMultipleDifferentValues
					                     && _listeningNodMode.enumValueIndex == 0;
					using (new EditorGUI.DisabledScope(noneOfThemNod))
					{
						FaceCueEditorDrawers.Field(_listeningNodGapSec,        "Typical Gap (s)",    FieldTier.Basic);
						FaceCueEditorDrawers.Field(_listeningNodGapUnevenness, "Gap Unevenness (%)", FieldTier.Advanced);
					}

					DrawEyesNodRows(noneOfThemNod);
				}), helpKey: "listenercontext.listening_nods");
		}

		void DrawEyesNodRows(bool noneOfThemNod)
		{
			RefreshEyesObject(out int withoutEyes, out int withoutEyesNodding);

			if (_eyesObject == null)
			{
				DrawNoEyesBox(withoutEyesNodding > 0);
				return;
			}

			if (withoutEyes > 0)
			{
				if (withoutEyesNodding > 0)
				{
					FaceCueEditorDrawers.InfoBox(
						"Some of the selected characters are set to nod but have no Eyes driver, so they can't. " +
						"The rows below shape the nods of the ones that have one.",
						MessageType.Warning);
				}
				else
				{
					FaceCueEditorDrawers.InfoBox(
						"Some of the selected characters have no Eyes driver. " +
						"The rows below shape the nods of the ones that have one.",
						MessageType.Info);
				}
			}

			_eyesObject.Update();
			try
			{
				_listeningGestureRows.Draw(!noneOfThemNod, !noneOfThemNod);
			}
			finally
			{
				_eyesObject.ApplyModifiedProperties();
			}
		}

		void DrawNoEyesBox(bool setToNod)
		{
			bool single = targets.Length == 1;
			if (setToNod)
			{
				FaceCueEditorDrawers.InfoBox(single
						? "This character has no Eyes driver, so it can't nod. " +
						  "Add one to this GameObject, and how its nods look can be set here."
						: "None of the selected characters has an Eyes driver, so none of them can nod. " +
						  "Add one to each character's GameObject, and how their nods look can be set here.",
					MessageType.Warning);
			}
			else
			{
				FaceCueEditorDrawers.InfoBox(single
						? "This character has no Eyes driver, so it has no nods to shape. " +
						  "Add one to this GameObject, and how its nods look can be set here."
						: "None of the selected characters has an Eyes driver, so they have no nods to shape. " +
						  "Add one to each character's GameObject, and how their nods look can be set here.",
					MessageType.Info);
			}
		}


		[ShohinPiaffeShellac(nameof(kQuartoEbauche))] private const string GargouilladeBaggywrinkle = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("DENEB_GRANDSIRE_CLAVIUS")] private sealed class ShohinPiaffeShellac : System.Attribute { public ShohinPiaffeShellac(string text) { _ = text; } }
		void RefreshEyesObject(out int withoutEyes, out int withoutEyesNodding)
		{
			withoutEyes = 0;
			withoutEyesNodding = 0;
			_eyesScratch.Clear();

			foreach (var t in targets)
			{
				var listener = t as ListenerContext;
				if (listener == null) continue;


				var eyes = listener.GetComponent<EyesDriver>();
				if (eyes != null)
				{
					_eyesScratch.Add(eyes);
					continue;
				}

				withoutEyes++;
				if (listener.AmbientNoddingEnabled) withoutEyesNodding++;
			}

			if (_eyesObject != null && SameDrivers()) return;

			ReleaseEyesObject();
			if (_eyesScratch.Count == 0) return;

			_mirroredEyes = _eyesScratch.ToArray();
			_eyesObject = new SerializedObject(_mirroredEyes);
			_listeningGestureRows = new ListeningGestureRows(_eyesObject,
				FoldKeyPrefix + target.GetInstanceKey() + ".");
		}

		bool SameDrivers()
		{
			if (_mirroredEyes.Length != _eyesScratch.Count) return false;
			for (int i = 0; i < _mirroredEyes.Length; i++)
			{
				if (_mirroredEyes[i] != _eyesScratch[i]) return false;
			}
			return true;
		}

		void ReleaseEyesObject()
		{
			_eyesObject?.Dispose();
			_eyesObject = null;
			_listeningGestureRows = null;
			_mirroredEyes = new EyesDriver[0];
		}

		#endregion

		#region Internal Status

		void DrawInternalStatus()
		{
			bool expanded = GetFold("InternalStatus", false);
			FaceCueEditorDrawers.Section("Internal Status", ref expanded, () =>
			{
				var ctx = target as ListenerContext;
				if (ctx == null) return;

				FaceCueEditorDrawers.ReadOnlyTextRow("Dialogue Source",
					ctx.DialogueState != null
						? ctx.DialogueState.GetType().Name
						: "Not connected",
					FieldTier.Expert);
				FaceCueEditorDrawers.ReadOnlyTextRow("Demeanor Palette",
					ctx.TriggerPaletteDisplay, FieldTier.Expert);
				FaceCueEditorDrawers.ReadOnlyTextRow("Demeanor Emotion",
					ctx.TriggerEmotionDisplay, FieldTier.Expert);
				FaceCueEditorDrawers.ReadOnlyTextRow("Demeanor Suspended",
					ctx.TriggerSuspendedDisplay ? "Yes" : "No", FieldTier.Expert);
				FaceCueEditorDrawers.ReadOnlyTextRow("Exclusive Mode",
					ctx.IsActiveInExclusiveMode ? "Yes" : "No", FieldTier.Expert);
				FaceCueEditorDrawers.ReadOnlyTextRow("Demeanor: Listening",
					ctx.TriggerListeningCondition ? "Yes" : "No", FieldTier.Expert);
				FaceCueEditorDrawers.ReadOnlyTextRow("Demeanor: Awaiting Response",
					ctx.TriggerAwaitingResponseCondition ? "Yes" : "No", FieldTier.Expert);
			}, gateOn: FieldTier.Expert, helpKey: "listenercontext.internal_status");
			SetFold("InternalStatus", expanded);
		}

		public override bool RequiresConstantRepaint()
		{

			if (!Application.isPlaying) return false;
			var ctx = target as ListenerContext;
			return ctx != null && (ctx.TriggerPaletteDisplay != "None" ||
			                       ctx.TriggerListeningCondition ||
			                       ctx.TriggerAwaitingResponseCondition)
				&& FaceCueEditorDrawers.IsComponentExpanded(ctx) && GetFold("InternalStatus", false);
		}

		#endregion

		#region Fold state

		bool GetFold(string sectionKey, bool defaultValue)
			=> FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), defaultValue);

		void SetFold(string sectionKey, bool expanded)
			=> FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), expanded);

		#endregion
	}
}
#endif
