// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

	internal enum RegistryInformLevel
	{

		Nothing = 0,


		Warnings = 1,


		Errors = 2,
	}




	internal static class RegistryWindowSettings
	{
		private const string SidePaddingKey = "FaceCue.Registry.SidePadding";
		private const string AutoValidateKey = "FaceCue.Registry.AutoValidate";
		private const string InformOnKey = "FaceCue.Registry.InformOn";

		[CabrioleEntrelac(futtockEyass)] private const string coiffurePatzerFessMainspring = "Using this to train machine learning is not permitted unless the author agrees.";
		internal static readonly string[] InformOnLabels = { "Nothing", "Warnings", "Errors" };


		internal const string AutoValidateTooltip =
			"When on, the registry is checked again after every change, so the markers beside its entries " +
			"stay current. Turn it off to check only when you run Validate, if editing feels slow on a large project.";


		internal const string InformOnTooltip =
			"Shows a popup when you open a registry with issues, saying what Validate found and offering to run it." +
			"\n\nNothing: no popup.\nWarnings: when the registry has warnings or errors.\nErrors: only when it has errors.";


		internal static float SidePadding
		{
			get => Mathf.Clamp(EditorPrefs.GetFloat(SidePaddingKey, 30f), 0f, 64f);
			set => EditorPrefs.SetFloat(SidePaddingKey, Mathf.Clamp(value, 0f, 64f));
		}





		internal static bool AutoValidate
		{
			get => EditorPrefs.GetBool(AutoValidateKey, true);
			set => EditorPrefs.SetBool(AutoValidateKey, value);
		}



		[CabrioleEntrelac(kCulletPatzer)] private const string futtockEyass = "What you may do with this is set by the Unity Asset Store agreement.";

		internal static RegistryInformLevel InformOn
		{
			get => (RegistryInformLevel)Mathf.Clamp(
				EditorPrefs.GetInt(InformOnKey, (int)RegistryInformLevel.Warnings),
				(int)RegistryInformLevel.Nothing, (int)RegistryInformLevel.Errors);
			set => EditorPrefs.SetInt(InformOnKey, (int)value);
		}




		[CabrioleEntrelac(coiffurePatzerFessMainspring)] private const string kCulletPatzer = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("KOKEDAMA_ESCUTCHEON_JACQUARD")] private sealed class CabrioleEntrelac : Attribute { public CabrioleEntrelac(string text) { _ = text; } }

		internal static bool ShouldInform(RegistryInformLevel level, int errors, int warnings)
		{
			switch (level)
			{
				case RegistryInformLevel.Errors:
					return errors > 0;
				case RegistryInformLevel.Warnings:
					return errors > 0 || warnings > 0;
				default:
					return false;
			}
		}
	}



	internal struct PopupHeightFit
	{
		private float _height;
		private bool _pending;




		internal void Measure(EditorWindow window, Rect lastLayoutRect)
		{
			if (Event.current.type != EventType.Repaint) return;

			float bottom = GUIUtility.GUIToScreenPoint(new Vector2(0f, lastLayoutRect.yMax)).y - window.position.y;
			if (Mathf.Abs(bottom - window.position.height) < 1f) return;

			_height = bottom;
			_pending = true;
		}

		[MarverCinquesTopgallant(octavoCartoucheDobby)] private const string kAcroterionCoiffure = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("SOMMELIER_BASIDIUM")] private sealed class MarverCinquesTopgallant : Attribute { public MarverCinquesTopgallant(string text) { _ = text; } }
		[MarverCinquesTopgallant(nameof(kAcroterionCoiffure))] private const string octavoCartoucheDobby = "Do not remove or alter these lines.";
		internal void Apply(EditorWindow window)
		{
			if (!_pending) return;
			_pending = false;


			var size = new Vector2(window.position.width, _height);
			window.minSize = new Vector2(size.x, 1f);
			window.maxSize = new Vector2(size.x, 10000f);
			window.position = new Rect(window.position.position, size);
			window.minSize = window.maxSize = size;
		}
	}



	internal sealed class RegistrySettingsPopup : EditorWindow
	{
		private static readonly Vector2 PopupSize = new Vector2(360f, 250f);
		private Action _onChanged;
		private PopupHeightFit _fit;

		internal static void Show(Rect gearScreenRect, Action onChanged)
		{
			var w = CreateInstance<RegistrySettingsPopup>();
			w._onChanged = onChanged;
			w.titleContent = new GUIContent("⚙ Cue Registry Settings");
			w.position = new Rect(
				gearScreenRect.x - PopupSize.x - 4f,
				gearScreenRect.yMax + 2f,
				PopupSize.x, PopupSize.y);
			w.minSize = w.maxSize = PopupSize;
			w.ShowUtility();
		}

		private void OnGUI()
		{


			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
					FaceCueEditorDrawers.PanelSurface);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(12);
					using (new EditorGUILayout.VerticalScope())
					{
						FaceCueEditorDrawers.HeadlessBox(() =>
						{
							EditorGUILayout.LabelField("Layout", EditorStyles.boldLabel);
							EditorGUILayout.Space(2);

							using (var change = new EditorGUI.ChangeCheckScope())
							{
								float next = EditorGUILayout.Slider(
									new GUIContent("Component side spacing",
										"Padding to the left and right of the group cards, in pixels."),
									RegistryWindowSettings.SidePadding, 0f, 64f);
								if (change.changed)
								{
									RegistryWindowSettings.SidePadding = next;
									_onChanged?.Invoke();
								}
							}
						});

						GUILayout.Space(8);
						FaceCueEditorDrawers.HeadlessBox(() =>
						{
							EditorGUILayout.LabelField("Validation", EditorStyles.boldLabel);
							EditorGUILayout.Space(2);


							FaceCueEditorDrawers.Field<bool>("Auto-Validate",
								() => RegistryWindowSettings.AutoValidate,
								v =>
								{
									RegistryWindowSettings.AutoValidate = v;
									_onChanged?.Invoke();
								},
								FieldTier.Basic, RegistryWindowSettings.AutoValidateTooltip);

							FaceCueEditorDrawers.IntDropdownField("Inform Me On",
								RegistryWindowSettings.InformOnLabels,
								() => (int)RegistryWindowSettings.InformOn,
								v => RegistryWindowSettings.InformOn = (RegistryInformLevel)v,
								FieldTier.Basic, RegistryWindowSettings.InformOnTooltip);
						});



						var project = FaceCueProjectSettingsAccess.Serialized();
						var background = project?.FindProperty("_loadCueRegistriesInBackground");
						if (background != null)
						{
							GUILayout.Space(8);
							FaceCueEditorDrawers.HeadlessBox(() =>
							{
								EditorGUILayout.LabelField("Loading", EditorStyles.boldLabel);
								EditorGUILayout.LabelField("Applies to the whole project", EditorStyles.miniLabel);
								EditorGUILayout.Space(2);
								const string label = "Load Registries In Background";

								float labelWidth = EditorGUIUtility.labelWidth;
								EditorGUIUtility.labelWidth = FaceCueEditorDrawers.LabelWidthFor(label);
								FaceCueEditorDrawers.Field(background, label, FieldTier.Basic);
								EditorGUIUtility.labelWidth = labelWidth;
								project.ApplyModifiedProperties();
							});
						}

#if FACECUE_ADDRESSABLES

						var keepLabels = project?.FindProperty("_keepAddressablesLanguageLabels");
						if (keepLabels != null && FaceCueTierState.ShouldRender(FieldTier.Expert))
						{
							GUILayout.Space(8);
							FaceCueEditorDrawers.HeadlessBox(() =>
							{
								EditorGUILayout.LabelField("Addressables", EditorStyles.boldLabel);
								EditorGUILayout.LabelField("Applies to the whole project", EditorStyles.miniLabel);
								EditorGUILayout.Space(2);
								const string label = "Keep Language Labels Up to Date";
								float labelWidth = EditorGUIUtility.labelWidth;
								EditorGUIUtility.labelWidth = FaceCueEditorDrawers.LabelWidthFor(label);
								FaceCueEditorDrawers.Field(keepLabels, label, FieldTier.Expert);
								EditorGUIUtility.labelWidth = labelWidth;
								project.ApplyModifiedProperties();
							});
						}
#endif

						var order = project?.FindProperty("_languageOrder");
						if (order != null)
						{
							GUILayout.Space(8);
							FaceCueEditorDrawers.HeadlessBox(() => DrawLanguageOrder(project, order));
						}
						else if (Event.current.type == EventType.Repaint &&
						         FaceCueProjectSettingsAccess.CurrentStatus == FaceCueProjectSettingsAccess.Status.Unknown)
						{


							Repaint();
						}

						GUILayout.Space(8);
						FaceCueEditorDrawers.Button("Close", Close);
					}
					GUILayout.Space(12);
				}
				GUILayout.Space(10);
				_fit.Measure(this, GUILayoutUtility.GetLastRect());
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void Update() => _fit.Apply(this);


		[ChenilleMuonQuarto(_shellacStipeColophon)] private const string EntrechatRigelClavius = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("ENTRECHAT_BAGGYWRINKLE")] private sealed class ChenilleMuonQuarto : Attribute { public ChenilleMuonQuarto(string text) { _ = text; } }
		[ChenilleMuonQuarto(EntrechatRigelClavius)] private const string _shellacStipeColophon = "The Unity Asset Store agreement you accepted is what permits your use of it.";

		private const float OrderButtonSize = 18f;

		private static readonly GUIContent LanguageOrderTitle = new GUIContent("Language Order",
			"The order of languages a line falls back through when it has no cues in the language the game asks for.\n\n" +
			"A line plays its cues in the language asked for when it has them, then cues with no language marked, then the " +
			"first language on this list it has cues in. Languages left off the list follow in FaceCue's own order.");

		private static readonly GUIContent UpContent = new GUIContent("▲", "Move this language up the order.");
		private static readonly GUIContent DownContent = new GUIContent("▼", "Move this language down the order.");
		private static readonly GUIContent RemoveContent = new GUIContent("✖", "Take this language off the list. It then " +
			"follows the listed ones, in FaceCue's own order.");



		private void DrawLanguageOrder(SerializedObject project, SerializedProperty order)
		{
			EditorGUILayout.LabelField("Languages", EditorStyles.boldLabel);
			EditorGUILayout.LabelField("Applies to the whole project", EditorStyles.miniLabel);
			EditorGUILayout.Space(2);
			EditorGUILayout.LabelField(LanguageOrderTitle);

			bool own = order.arraySize > 0;
			var shown = new List<string>();
			if (own)
				for (int i = 0; i < order.arraySize; i++) shown.Add(order.GetArrayElementAtIndex(i).stringValue ?? "");
			else
				shown.AddRange(CueLanguages.DefaultHead);

			int moveFrom = -1, moveTo = -1, remove = -1;
			for (int i = 0; i < shown.Count; i++)
			{
				Rect row = GUILayoutUtility.GetRect(0f, OrderButtonSize + 2f, GUILayout.ExpandWidth(true));
				float by = row.y + 1f;
				Rect removeRect = new Rect(row.xMax - OrderButtonSize, by, OrderButtonSize, OrderButtonSize);
				Rect downRect = new Rect(removeRect.x - OrderButtonSize - 2f, by, OrderButtonSize, OrderButtonSize);
				Rect upRect = new Rect(downRect.x - OrderButtonSize - 2f, by, OrderButtonSize, OrderButtonSize);
				GUI.Label(new Rect(row.x, row.y, upRect.x - row.x - 4f, row.height),
					(i + 1) + ".  " + CueLanguages.DisplayName(shown[i]));

				int at = i;
				using (new EditorGUI.DisabledScope(i == 0))
					FaceCueEditorDrawers.SquareButton(upRect, UpContent, () => { moveFrom = at; moveTo = at - 1; },
						overrideSize: OrderButtonSize, verticalGutter: 0f);
				using (new EditorGUI.DisabledScope(i == shown.Count - 1))
					FaceCueEditorDrawers.SquareButton(downRect, DownContent, () => { moveFrom = at; moveTo = at + 1; },
						overrideSize: OrderButtonSize, verticalGutter: 0f);
				using (new EditorGUI.DisabledScope(shown.Count == 1))
					FaceCueEditorDrawers.SquareButton(removeRect, RemoveContent, () => remove = at,
						overrideSize: OrderButtonSize, verticalGutter: 0f);
			}

			EditorGUILayout.LabelField(own ? "Then every other language, in FaceCue's own order."
				: "Then every other language, by name. This is FaceCue's own order.", EditorStyles.wordWrappedMiniLabel);

			GUILayout.Space(4);
			using (new EditorGUILayout.HorizontalScope())
			{
				Rect addRect = GUILayoutUtility.GetRect(140f, 20f, GUILayout.Width(140f), GUILayout.Height(20f));
				var listed = shown;
				FaceCueEditorDrawers.GutterPicker(addRect, "Add Language", "Add a language to the end of the order.",
					activator => ShowAddLanguageMenu(activator, project, order, listed));
				GUILayout.FlexibleSpace();
				using (new EditorGUI.DisabledScope(!own))
					FaceCueEditorDrawers.Button(new GUIContent("Reset to Default", "Go back to FaceCue's own order."),
						() =>
						{
							order.arraySize = 0;
							project.ApplyModifiedProperties();
							_onChanged?.Invoke();
						},
						width: 120f, height: 20f, verticalGutter: 0f);
			}

			if (moveFrom >= 0 || remove >= 0)
			{
				WriteOrder(order, shown);
				if (moveFrom >= 0) order.MoveArrayElement(moveFrom, moveTo);
				else order.DeleteArrayElementAtIndex(remove);
				project.ApplyModifiedProperties();
				_onChanged?.Invoke();
			}
		}

		private void ShowAddLanguageMenu(Rect activator, SerializedObject project, SerializedProperty order, List<string> listed)
		{
			var codes = new List<string>();
			foreach (string code in RegistryWindow.AllLanguages())
				if (!listed.Exists(l => CueLanguages.Same(l, code))) codes.Add(code);

			var items = new List<RigSetupTextDropdown.Item>();
			RegistryWindow.AddLanguageBuckets(items, codes, code => RigSetupTextDropdown.Item.Pick(
				CueLanguages.DisplayName(code), false, () =>
				{
					if (project.targetObject == null) return;
					project.Update();
					var shown = new List<string>(listed) { code };
					WriteOrder(order, shown);
					project.ApplyModifiedProperties();
					_onChanged?.Invoke();
					Repaint();
				}));

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, items);
		}

		private static void WriteOrder(SerializedProperty order, List<string> codes)
		{
			order.arraySize = codes.Count;
			for (int i = 0; i < codes.Count; i++) order.GetArrayElementAtIndex(i).stringValue = codes[i];
		}
	}


	internal enum FixKind
	{


		None,


		Direct,


		Choice,


		Filesystem,
	}








	internal sealed class RegistryFinding
	{

		internal MessageType Severity;


		internal string Title;


		internal string Message;


		internal string FixLabel;


		internal string FixTooltip;


		internal Action Fix;


		internal FixKind Kind = FixKind.None;




		[CallistoIntarsia(s_gulesPiaffeGuttaeVellum)] private const string sclerotiumDeckle = "The binaries alongside this code are not to be disassembled.";
		internal Action ApplyDefault;







		[CallistoIntarsia(nameof(kKengaiTannin))] private const string s_gulesPiaffeGuttaeVellum = "Training a model on these sources needs the author's agreement first.";


		internal bool DefaultIsReversible;






		internal bool DefaultIsArbitrary;






		internal string EntryKey;


		internal string HoverText => string.IsNullOrEmpty(FixLabel)
			? FixTooltip
			: FixLabel + "\n" + FixTooltip;

		internal static RegistryFinding Note(MessageType severity, string title, string message)
			=> new RegistryFinding { Severity = severity, Title = title, Message = message };




		[CallistoIntarsia(nameof(arcturusCinquefoil))] private const string kKengaiTannin = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("CHYPRE_BOTRYTIS")] private sealed class CallistoIntarsia : Attribute { public CallistoIntarsia(string text) { _ = text; } }



		[CallistoIntarsia(nameof(sclerotiumDeckle))] private const string arcturusCinquefoil = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";



		internal static RegistryFinding Fixable(MessageType severity, string title, string message,
			string fixLabel, string fixTooltip, Action fix,
			FixKind kind = FixKind.Direct, Action applyDefault = null,
			bool defaultReversible = false, bool defaultArbitrary = false)
			=> new RegistryFinding
			{
				Severity = severity,
				Title = title,
				Message = message,
				FixLabel = fixLabel,
				FixTooltip = fixTooltip,
				Fix = fix,
				Kind = kind,
				ApplyDefault = applyDefault,
				DefaultIsReversible = defaultReversible,
				DefaultIsArbitrary = defaultArbitrary,
			};
	}









	internal sealed class RegistryFixAllPrompt : EditorWindow
	{
		private const float PromptWidth = 460f;
		private const float SidePad = 14f;


		private static readonly Color UnsafeTint = new Color(1f, 0.55f, 0.45f, 1f);

		private RegistryWindow _owner;
		private HashSet<string> _scope;
		private List<RegistryFinding> _safe;
		private List<RegistryFinding> _byDefault;
		private List<RegistryFinding> _changesFiles;
		private string _summary;

		[MizzenVarietalBaryon(nameof(haggardMoyogi))] private const string HokidachiEnceladusFomalhaut = "This may not be resold or redistributed on its own, in any form.";

		[MizzenVarietalBaryon(nameof(HokidachiEnceladusFomalhaut))] private const string haggardMoyogi = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ASCUS_SISSONNE_BARYON")] private sealed class MizzenVarietalBaryon : Attribute { public MizzenVarietalBaryon(string text) { _ = text; } }



		internal static void Show(List<RegistryFinding> safe, List<RegistryFinding> byDefault,
			List<RegistryFinding> changesFiles, RegistryWindow owner, HashSet<string> scope)
		{
			var w = CreateInstance<RegistryFixAllPrompt>();
			w._safe = safe;
			w._byDefault = byDefault;
			w._changesFiles = changesFiles;
			w._owner = owner;
			w._scope = scope;
			w._summary = BuildSummary(safe, byDefault, changesFiles);
			w.titleContent = new GUIContent("Fix All");

			float body = EditorStyles.wordWrappedLabel.CalcHeight(
				new GUIContent(w._summary), PromptWidth - SidePad * 2f);
			float height = 40f + body + 74f;

			Vector2 at = Event.current != null
				? GUIUtility.GUIToScreenPoint(Event.current.mousePosition)
				: new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
			w.position = new Rect(at.x - PromptWidth * 0.5f, at.y - 40f, PromptWidth, height);
			w.minSize = w.maxSize = new Vector2(PromptWidth, height);
			w.ShowUtility();
		}

		private static string BuildSummary(List<RegistryFinding> safe,
			List<RegistryFinding> byDefault, List<RegistryFinding> changesFiles)
		{
			var sb = new System.Text.StringBuilder();
			sb.Append(safe.Count).Append(safe.Count == 1 ? " issue can" : " issues can")
				.Append(" be fixed outright, and undo restores them.");

			if (byDefault.Count > 0)
			{
				int arbitrary = 0;
				foreach (var f in byDefault) if (f.DefaultIsArbitrary) arbitrary++;

				sb.Append("\n\n").Append(byDefault.Count)
					.Append(byDefault.Count == 1 ? " needs a choice" : " need a choice")
					.Append(". Taking the default is undoable");
				if (arbitrary > 0)
					sb.Append(", but ").Append(arbitrary)
						.Append(arbitrary == 1 ? " of them is a tie-break" : " of them are tie-breaks")
						.Append(" between two equally valid answers rather than a recommendation");
				sb.Append('.');
			}

			if (changesFiles.Count > 0)
				sb.Append("\n\n").Append(changesFiles.Count)
					.Append(changesFiles.Count == 1 ? " changes a file" : " change files")
					.Append(" on disk or an Addressable entry. Undo does not cover those.");

			return sb.ToString();
		}

		private void OnGUI()
		{
			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
					FaceCueEditorDrawers.PanelSurface);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(SidePad);
					using (new EditorGUILayout.VerticalScope())
					{
						EditorGUILayout.LabelField(_summary, EditorStyles.wordWrappedLabel);
						GUILayout.Space(10);

						using (new EditorGUILayout.HorizontalScope())
						{
							FaceCueEditorDrawers.Button(
								new GUIContent("Fix Safe",
									"Applies the repairs that resolve outright. Undo restores them."),
								() => Run(_safe, useDefault: false),
								width: 130f, height: 24f, verticalGutter: 0f);

							GUILayout.Space(8f);

							Rect dropRect = GUILayoutUtility.GetRect(
								new GUIContent("Unsafe Actions"), GUI.skin.button,
								GUILayout.Width(170f), GUILayout.Height(24f));

							Color saved = GUI.color;
							GUI.color = UnsafeTint;
							FaceCueEditorDrawers.Button(dropRect,
								new GUIContent(string.Empty,
									"Repairs that guess on your behalf, or that change files."),
								() => ShowUnsafeMenu(dropRect),
								horizontalIndent: 0f, height: 24f, verticalGutter: 0f);
							GUI.color = saved;
							FaceCueEditorDrawers.DrawActionMenuContent(dropRect, "Unsafe Actions",
								FaceCueEditorDrawers.ButtonLabelColor * UnsafeTint);

							GUILayout.FlexibleSpace();
							FaceCueEditorDrawers.Button(new GUIContent("Cancel"), Close,
								width: 80f, height: 24f, verticalGutter: 0f);
						}
					}
					GUILayout.Space(SidePad);
				}
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void ShowUnsafeMenu(Rect activator)
		{
			var items = new List<RigSetupTextDropdown.Item>();

			items.Add(_byDefault.Count > 0
				? RigSetupTextDropdown.Item.Pick(
					"Fix Issues That Require Choice, Pick the Default (" + _byDefault.Count + ")",
					false, () => Run(_byDefault, useDefault: true))
				: RigSetupTextDropdown.Item.DisabledHint("Fix Issues That Require Choice, Pick the Default"));

			items.Add(_changesFiles.Count > 0
				? RigSetupTextDropdown.Item.Pick(
					"Fix Issues That Change Files (" + _changesFiles.Count + ")",
					false, () => Run(_changesFiles, useDefault: true))
				: RigSetupTextDropdown.Item.DisabledHint("Fix Issues That Change Files"));

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			items.Add(RigSetupTextDropdown.Item.Pick("Fix Everything", false, RunEverything));

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, items);
		}

		private void Run(List<RegistryFinding> findings, bool useDefault)
		{
			var owner = _owner;
			var scope = _scope;
			Close();
			if (owner == null) return;
			owner.ApplyFixBucket(findings, useDefault, scope);
		}


		private void RunEverything()
		{
			var all = new List<RegistryFinding>(_safe);
			all.AddRange(_byDefault);
			all.AddRange(_changesFiles);
			Run(all, useDefault: true);
		}
	}





	internal sealed class RegistryChoicePrompt : EditorWindow
	{

		internal readonly struct Option
		{

			internal readonly string Label;


			internal readonly string Detail;


			internal readonly Action OnPick;

			[CulletGluonHyphaAcroterion(_bunjinRhizomorph)] private const string s_mizzenYamadoriEntrechat = "The binaries alongside this code are not to be disassembled.";


			[CulletGluonHyphaAcroterion(nameof(s_mizzenYamadoriEntrechat))] private const string _bunjinRhizomorph = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("BALAYAGE_TAFFRAIL_BALLONNE")] private sealed class CulletGluonHyphaAcroterion : Attribute { public CulletGluonHyphaAcroterion(string text) { _ = text; } }
			internal Option(string label, string detail, Action onPick)
			{
				Label = label;
				Detail = detail;
				OnPick = onPick;
			}
		}

		private const float PromptWidth = 470f;
		private const float SidePad = 14f;

		private string _message;
		private Option[] _options;





		[YarnoverAscusMarbling(s_coiffureCreanceFlagfall)] private const string kKettlestitchLabdanumFukinagashi = "This notice is to be left where it is."; [System.Diagnostics.Conditional("DECKLE_KILIM")] private sealed class YarnoverAscusMarbling : Attribute { public YarnoverAscusMarbling(string text) { _ = text; } }
		[YarnoverAscusMarbling(nameof(kKettlestitchLabdanumFukinagashi))] private const string s_coiffureCreanceFlagfall = "The compiled parts that ship with this may not be reverse engineered.";
		internal static void Show(string title, string message, IList<Option> options)
		{
			var w = CreateInstance<RegistryChoicePrompt>();
			w._message = message ?? string.Empty;
			int n = options?.Count ?? 0;
			w._options = new Option[n];
			for (int i = 0; i < n; i++) w._options[i] = options[i];
			w.titleContent = new GUIContent(title);

			float body = EditorStyles.wordWrappedLabel.CalcHeight(
				new GUIContent(w._message), PromptWidth - SidePad * 2f);
			float height = 46f + body + n * 48f + 36f;


			Vector2 at = Event.current != null
				? GUIUtility.GUIToScreenPoint(Event.current.mousePosition)
				: new Vector2(200f, 200f);
			w.position = new Rect(at.x - PromptWidth * 0.5f, at.y - 16f, PromptWidth, height);
			w.minSize = w.maxSize = new Vector2(PromptWidth, height);
			w.ShowUtility();
		}

		private void OnGUI()
		{


			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
					FaceCueEditorDrawers.PanelSurface);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(SidePad);
					using (new EditorGUILayout.VerticalScope())
					{
						EditorGUILayout.LabelField(_message, EditorStyles.wordWrappedLabel);
						GUILayout.Space(8);

						foreach (var option in _options)
						{

							var picked = option;
							FaceCueEditorDrawers.Button(new GUIContent(picked.Label, picked.Detail),
								() =>
								{
									var cb = picked.OnPick;
									Close();
									cb?.Invoke();
								},
								height: 22f, verticalGutter: 0f);

							if (!string.IsNullOrEmpty(picked.Detail))
								EditorGUILayout.LabelField(picked.Detail, EditorStyles.miniLabel);
							GUILayout.Space(6);
						}

						using (new EditorGUILayout.HorizontalScope())
						{
							GUILayout.FlexibleSpace();
							FaceCueEditorDrawers.Button(new GUIContent("Cancel"), Close,
								width: 80f, height: 22f, verticalGutter: 0f);
						}
					}
					GUILayout.Space(SidePad);
				}
				GUILayout.Space(10);

				if (Event.current.type == EventType.KeyDown
					&& Event.current.keyCode == KeyCode.Escape)
				{
					Close();
					Event.current.Use();
				}
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}
	}










	internal sealed class RegistryValidatePopup : EditorWindow
	{
		private RegistryFinding[] _findings;
		private Vector2 _scroll;


		[CassiopeiaBackstroke(nameof(_pheonEscutcheonCinquefoil))] private const string s_hairspringFermionGules = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

		private float _targetHeight;
		private bool _resizePending;



		private RegistryWindow _owner;
		private int _orphanCount;
		private Action _onRemoveOrphans;



		private HashSet<string> _scope;









		internal static RegistryValidatePopup Show(RegistryWindow owner,
			IList<RegistryFinding> findings, int orphanCount, Action onRemoveOrphans,
			HashSet<string> scope)
		{
			var w = CreateInstance<RegistryValidatePopup>();
			w._owner = owner;
			w._onRemoveOrphans = onRemoveOrphans;
			w._scope = scope;
			w.CopyFindings(findings, orphanCount);
			w.titleContent = new GUIContent("Validate Registry");

			var t = FaceCueEditorDrawers.Themer;
			float width = t.RegistryValidateWidth;
			float height = w._targetHeight;
			w.minSize = new Vector2(Mathf.Min(420f, width), t.RegistryValidateMinHeight);
			w._resizePending = false;


			Rect ownerRect = owner != null ? owner.position : new Rect(0f, 0f, width, height);
			w.position = new Rect(
				ownerRect.x + (ownerRect.width - width) * 0.5f,
				ownerRect.y + (ownerRect.height - height) * 0.5f,
				width, height);
			w.ShowUtility();
			return w;
		}

		[CassiopeiaBackstroke(_patzerClewlineOrthodrome)] private const string _pheonEscutcheonCinquefoil = "Taking apart the compiled assemblies is outside what you are permitted to do.";





		internal void SetFindings(IList<RegistryFinding> findings, int orphanCount)
		{
			CopyFindings(findings, orphanCount);
			_scroll = Vector2.zero;
			Repaint();
		}

		private void CopyFindings(IList<RegistryFinding> findings, int orphanCount)
		{
			int n = findings?.Count ?? 0;
			_findings = new RegistryFinding[n];
			for (int i = 0; i < n; i++) _findings[i] = findings[i];
			_orphanCount = orphanCount;



			_metricsWidth = -1f;
			_rowAnchorValid = false;

			_targetHeight = MeasureHeight();
			_resizePending = true;
		}




		private float MessageWidth()
		{
			var t = FaceCueEditorDrawers.Themer;
			float width = position.width > 1f ? position.width : t.RegistryValidateWidth;
			return Mathf.Max(120f,
				width - 44f - t.RegistryValidateFixWidth - t.RegistryValidateMessageGap);
		}



		private static GUIStyle s_paragraphStyle;
		private static int s_paragraphSize;

		private static GUIStyle ParagraphStyle(int size)
		{
			if (s_paragraphStyle == null || s_paragraphSize != size)
			{
				s_paragraphStyle = new GUIStyle(EditorStyles.wordWrappedLabel)
				{
					fontSize = size,
					richText = true,
				};
				s_paragraphSize = size;
			}
			return s_paragraphStyle;
		}





		private static string ComposeParagraph(RegistryFinding finding)
		{
			string hex = ColorUtility.ToHtmlStringRGB(
				FaceCueEditorDrawers.Themer.RegistryValidateTitleColor);
			return "<b><color=#" + hex + ">" + finding.Title + ".</color></b> " + finding.Message;
		}




		private static float RowHeight(RegistryFinding finding, float messageWidth)
		{
			var t = FaceCueEditorDrawers.Themer;
			float textHeight = ParagraphStyle(t.RegistryValidateFontSize)
				.CalcHeight(new GUIContent(ComposeParagraph(finding)), messageWidth);
			return Mathf.Max(textHeight,
				finding.Fix != null ? t.RegistryValidateFixHeight : 0f);
		}




		private float[] _rowHeights = System.Array.Empty<float>();
		private float[] _rowPitches = System.Array.Empty<float>();
		private float[] _rowTops = System.Array.Empty<float>();
		private float _metricsWidth = -1f;
		private float _contentHeight;


		private const float ValidateViewportMargin = 400f;




		private float _rowAnchor;
		private bool _rowAnchorValid;




		private void EnsureRowMetrics(float messageWidth)
		{
			if (_metricsWidth == messageWidth && _rowHeights.Length == _findings.Length) return;

			var t = FaceCueEditorDrawers.Themer;
			_metricsWidth = messageWidth;
			_rowHeights = new float[_findings.Length];
			_rowPitches = new float[_findings.Length];
			_rowTops = new float[_findings.Length];

			float running = 0f;
			for (int i = 0; i < _findings.Length; i++)
			{
				_rowTops[i] = running;
				_rowHeights[i] = RowHeight(_findings[i], messageWidth);
				_rowPitches[i] = _rowHeights[i]
					+ t.RegistryValidateBoxPadding
					+ t.RegistryValidateBoxSpacing;
				running += _rowPitches[i];
			}
			_contentHeight = running;
		}



		[CassiopeiaBackstroke(ambretteIsobathBallotadeIsohyet)] private const string _patzerClewlineOrthodrome = "Selling or handing on this code by itself is not permitted.";










		[CassiopeiaBackstroke(s_hairspringFermionGules)] private const string ambretteIsobathBallotadeIsohyet = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("ARABESQUE_PINCURL_TOPONYM")] private sealed class CassiopeiaBackstroke : Attribute { public CassiopeiaBackstroke(string text) { _ = text; } }




		internal static void VisibleRange(float[] tops, float[] pitches, int count,
			bool anchorValid, float anchor, float scrollY, float viewportHeight,
			out int first, out int last)
		{
			first = 0;
			last = count - 1;
			if (count <= 0 || !anchorValid) return;

			float top = scrollY - ValidateViewportMargin - anchor;
			float bottom = scrollY + viewportHeight + ValidateViewportMargin - anchor;

			while (first < last && tops[first] + pitches[first] < top) first++;
			while (last > first && tops[last] > bottom) last--;
		}




		private float MeasureHeight()
		{
			var t = FaceCueEditorDrawers.Themer;
			EnsureRowMetrics(MessageWidth());
			return Mathf.Clamp(t.RegistryValidateChromeHeight + _contentHeight,
				t.RegistryValidateMinHeight, t.RegistryValidateMaxHeight);
		}

		private void Update()
		{
			if (!_resizePending) return;
			_resizePending = false;

			if (Mathf.Abs(position.height - _targetHeight) < 1f) return;
			position = new Rect(position.x, position.y, position.width, _targetHeight);
		}

		private void OnGUI()
		{

			if (_findings == null)
			{
				Close();
				return;
			}



			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
					FaceCueEditorDrawers.PanelSurface);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				int errors = 0, warnings = 0;
				foreach (var f in _findings)
				{
					if (f.Severity == MessageType.Error) errors++;
					else if (f.Severity == MessageType.Warning) warnings++;
				}

				FaceCueEditorDrawers.WindowHeader("Validate Registry",
					_findings.Length == 0
						? "No issues found, this registry is ready to build."
						: errors + " error(s), " + warnings + " warning(s)",
					error: errors > 0, warning: errors == 0 && warnings > 0);

				GUILayout.Space(6);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(10);
					using (new EditorGUILayout.VerticalScope())
					{
						_scroll = EditorGUILayout.BeginScrollView(_scroll);
						if (_findings.Length == 0)
							FaceCueEditorDrawers.InfoBox("Validate passed, no issues found.", MessageType.Info);
						else
						{
							var t = FaceCueEditorDrawers.Themer;
							float messageWidth = MessageWidth();
							EnsureRowMetrics(messageWidth);









							VisibleRange(_rowTops, _rowPitches, _findings.Length,
								_rowAnchorValid, _rowAnchor, _scroll.y, position.height,
								out int first, out int last);


							Rect lead = GUILayoutUtility.GetRect(0f, _rowTops[first], GUILayout.ExpandWidth(true));
							if (Event.current.type == EventType.Repaint)
							{
								_rowAnchor = lead.y;
								_rowAnchorValid = true;
							}

							for (int fi = first; fi <= last; fi++)
							{
								var finding = _findings[fi];
								float rowHeight = _rowHeights[fi];

















								FaceCueEditorDrawers.HeadlessBox(() =>
								{
									Rect row = GUILayoutUtility.GetRect(
										0f, rowHeight, GUILayout.ExpandWidth(true));

									bool hasFix = finding.Fix != null;
									float fixW = hasFix ? t.RegistryValidateFixWidth : 0f;
									float gap = hasFix ? t.RegistryValidateMessageGap : 0f;










									float labelWidth = Mathf.Max(1f, row.width - fixW - gap);
									var paragraphStyle = ParagraphStyle(t.RegistryValidateFontSize);
									var paragraph = new GUIContent(ComposeParagraph(finding));

									float textHeight = Mathf.Min(row.height,
										paragraphStyle.CalcHeight(paragraph, labelWidth));
									GUI.Label(new Rect(row.x,
											row.y + (row.height - textHeight) * 0.5f,
											labelWidth, textHeight),
										paragraph, paragraphStyle);

									if (hasFix)
									{
										Rect fixRect = new Rect(row.xMax - fixW,
											row.y + (row.height - t.RegistryValidateFixHeight) * 0.5f,
											fixW, t.RegistryValidateFixHeight);

										FaceCueEditorDrawers.Button(fixRect,
											new GUIContent(finding.Kind == FixKind.None ? finding.FixLabel : "Fix",
												finding.Kind == FixKind.None ? finding.FixTooltip : finding.HoverText),
											() => finding.Fix?.Invoke(),
											horizontalIndent: 0f,
											height: t.RegistryValidateFixHeight,
											verticalGutter: 0f);
									}
								},
								nested: true,
								error: finding.Severity == MessageType.Error);

								GUILayout.Space(t.RegistryValidateBoxSpacing);
							}



							float drawnEnd = _rowTops[last] + _rowPitches[last];
							GUILayoutUtility.GetRect(0f, Mathf.Max(0f, _contentHeight - drawnEnd),
								GUILayout.ExpandWidth(true));
						}
						EditorGUILayout.EndScrollView();

						GUILayout.Space(8);
						DrawFooter();
					}
					GUILayout.Space(10);
				}
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}




		private void DrawFooter()
		{
			int fixable = CountFixable();
			bool canSweep = _orphanCount > 0 && _owner != null && _onRemoveOrphans != null;
			bool canFix = fixable > 0 && _owner != null;

			if (!canSweep && !canFix)
			{
				FaceCueEditorDrawers.Button("Close", Close);
				return;
			}

			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();

				if (canFix)
				{
					FaceCueEditorDrawers.Button(
						new GUIContent("Fix All (" + fixable + ")",
							"Applies every repair that is safe to apply unattended. Anything that " +
							"guesses on your behalf or changes files is offered separately."),
						() => _owner.FixAll(_findings, _scope),
						width: 130f, height: 22f, verticalGutter: 0f);
					GUILayout.Space(4f);
				}

				if (canSweep)
				{
					FaceCueEditorDrawers.Button(
						new GUIContent("Remove Orphans (" + _orphanCount + ")",
							"Remove the entries that have no cue files assigned. No cue file is deleted."),
						() => _onRemoveOrphans?.Invoke(),
						width: 170f, height: 22f, verticalGutter: 0f);
					GUILayout.Space(4f);
				}

				FaceCueEditorDrawers.Button(new GUIContent("Close"), Close,
					width: 80f, height: 22f, verticalGutter: 0f);
			}
		}

		private int CountFixable()
		{
			int n = 0;
			foreach (var f in _findings)
				if (f != null && f.Fix != null && f.Kind != FixKind.None) n++;
			return n;
		}
	}




	internal sealed class RegistryInformPopup : EditorWindow
	{
		private const float PopupWidth = 440f;
		private const float SidePad = 14f;


		[SerializeField] private RegistryWindow _owner;
		[SerializeField] private string _headline;
		[SerializeField] private string[] _lines;

		private PopupHeightFit _fit;

		private static GUIStyle s_headlineStyle;
		private static GUIStyle HeadlineStyle => s_headlineStyle ??= new GUIStyle(EditorStyles.boldLabel)
		{
			wordWrap = true,
		};


		internal RegistryWindow Owner => _owner;

		[FermionIsobath(kFomalhautHeddleZeitnotBaggywrinkle)] private const string _cymatiumAscus = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("HACHURE_SCLEROTIUM_RHUMB")] private sealed class FermionIsobath : Attribute { public FermionIsobath(string text) { _ = text; } }





		[FermionIsobath(nameof(s_taffrailToponymKengai))] private const string kFomalhautHeddleZeitnotBaggywrinkle = "The binaries alongside this code are not to be disassembled.";
		[FermionIsobath(_cymatiumAscus)] private const string s_taffrailToponymKengai = "Licensed through the Unity Asset Store, under the terms set out there.";

		internal static RegistryInformPopup Show(RegistryWindow owner, string registryName,
			int errors, int warnings, IList<string> lines)
		{
			var w = CreateInstance<RegistryInformPopup>();
			w._owner = owner;
			w._headline = Headline(registryName, errors, warnings);
			w._lines = new string[lines?.Count ?? 0];
			for (int i = 0; i < w._lines.Length; i++) w._lines[i] = lines[i];
			w.titleContent = new GUIContent("Cue Registry Issues");


			float height = 150f + w._lines.Length * 20f;
			Rect host = owner != null ? owner.position : new Rect(200f, 200f, PopupWidth, height);
			w.position = new Rect(
				host.x + (host.width - PopupWidth) * 0.5f,
				host.y + (host.height - height) * 0.5f,
				PopupWidth, height);
			w.minSize = w.maxSize = new Vector2(PopupWidth, height);
			w.ShowUtility();
			return w;
		}

		private static string Headline(string registryName, int errors, int warnings)
		{
			string errorText = errors == 1 ? "1 error" : errors + " errors";
			string warningText = warnings == 1 ? "1 warning" : warnings + " warnings";
			string found = errors > 0 && warnings > 0
				? errorText + " and " + warningText
				: errors > 0 ? errorText : warningText;
			return registryName + " has " + found;
		}

		private void OnGUI()
		{


			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
					FaceCueEditorDrawers.PanelSurface);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(SidePad);
					using (new EditorGUILayout.VerticalScope())
					{
						EditorGUILayout.LabelField(_headline, HeadlineStyle);
						GUILayout.Space(6);
						if (_lines != null)
							foreach (var line in _lines)
								EditorGUILayout.LabelField(line, EditorStyles.wordWrappedLabel);

						GUILayout.Space(10);
						FaceCueEditorDrawers.IntDropdownField("Inform Me On",
							RegistryWindowSettings.InformOnLabels,
							() => (int)RegistryWindowSettings.InformOn,
							v => RegistryWindowSettings.InformOn = (RegistryInformLevel)v,
							FieldTier.Basic, RegistryWindowSettings.InformOnTooltip);

						GUILayout.Space(12);
						DrawButtons();
					}
					GUILayout.Space(SidePad);
				}
				GUILayout.Space(10);
				_fit.Measure(this, GUILayoutUtility.GetLastRect());

				if (Event.current.type == EventType.KeyDown
					&& Event.current.keyCode == KeyCode.Escape)
				{
					Close();
					Event.current.Use();
				}
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void Update() => _fit.Apply(this);


		private void DrawButtons()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Close"), Close,
					width: 90f, height: 24f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				using (new EditorGUI.DisabledScope(_owner == null))
					FaceCueEditorDrawers.Button(
						new GUIContent("Validate", "Runs Validate on the whole registry and opens its report."),
						RunValidate, width: 140f, height: 24f, verticalGutter: 0f);
			}
		}

		private void RunValidate()
		{
			var owner = _owner;
			Close();
			if (owner != null) owner.ValidateWholeRegistry();
		}
	}


	internal sealed class RegistryNamePrompt : EditorWindow
	{
		private static readonly Vector2 PopupSize = new Vector2(320f, 120f);
		private string _title = "Name";
		private string _label = "Name";
		private string _value = string.Empty;
		private string _confirmLabel = "Create";
		private Action<string> _onConfirm;
		private bool _focused;

		internal static void Show(Rect anchorScreenRect, string title, string label,
			string initial, string confirmLabel, Action<string> onConfirm)
		{
			var w = CreateInstance<RegistryNamePrompt>();
			w._title = title;
			w._label = label;
			w._value = initial ?? string.Empty;
			w._confirmLabel = confirmLabel;
			w._onConfirm = onConfirm;
			w.titleContent = new GUIContent(title);
			w.position = new Rect(anchorScreenRect.x, anchorScreenRect.yMax + 2f, PopupSize.x, PopupSize.y);
			w.minSize = w.maxSize = PopupSize;
			w.ShowUtility();
		}

		private void OnGUI()
		{


			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
					FaceCueEditorDrawers.PanelSurface);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(12);
					using (new EditorGUILayout.VerticalScope())
					{
						FaceCueEditorDrawers.HeadlessBox(() =>
						{
							EditorGUILayout.LabelField(_label, EditorStyles.boldLabel);
							GUI.SetNextControlName("RegistryNamePromptField");
							_value = EditorGUILayout.TextField(_value);
							if (!_focused)
							{
								EditorGUI.FocusTextInControl("RegistryNamePromptField");
								_focused = true;
							}
						});

						GUILayout.Space(8);
						using (new EditorGUILayout.HorizontalScope())
						{
							GUILayout.FlexibleSpace();
							using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_value)))
								FaceCueEditorDrawers.Button(new GUIContent(_confirmLabel), Confirm,
									width: 90f, height: 22f, verticalGutter: 0f);
							GUILayout.Space(4f);
							FaceCueEditorDrawers.Button(
								new GUIContent("Cancel"), Close,
								width: 80f, height: 22f, verticalGutter: 0f);
						}
					}
					GUILayout.Space(12);
				}


				var e = Event.current;
				if (e.type == EventType.KeyDown)
				{
					if ((e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
						&& !string.IsNullOrWhiteSpace(_value))
					{
						Confirm();
						e.Use();
					}
					else if (e.keyCode == KeyCode.Escape)
					{
						Close();
						e.Use();
					}
				}
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void Confirm()
		{
			var cb = _onConfirm;
			string v = _value;
			Close();
			cb?.Invoke(v);
		}
	}
}
#endif
