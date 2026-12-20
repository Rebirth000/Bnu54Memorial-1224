// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.OneClick.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Editor
{
	[InitializeOnLoad]
	internal static class FaceCueSourceChecks
	{
		private const string FoldPrefix = "FaceCueSourceChecks.NeedsAttention.";

		internal struct CharacterCheckFinding
		{
			public Component component;
			public string label;
			public FaceCueSourceIssue issue;
		}

		private struct CharacterCacheKey : IEquatable<CharacterCacheKey>
		{
			public readonly int brainKey;
			public readonly int rootKey;

			public CharacterCacheKey(int brainKey, int rootKey)
			{
				this.brainKey = brainKey;
				this.rootKey = rootKey;
			}

			public bool Equals(CharacterCacheKey other) => brainKey == other.brainKey && rootKey == other.rootKey;
			public override bool Equals(object obj) => obj is CharacterCacheKey other && Equals(other);
			public override int GetHashCode() => (brainKey * 397) ^ rootKey;
		}

		private static List<IFaceCueAttentionCheck> _checks;
		private static List<IFaceCueCharacterCheck> _characterChecks;
		private static readonly HashSet<Type> _failed = new HashSet<Type>();
		private static readonly List<FaceCueSourceIssue> _scratch = new List<FaceCueSourceIssue>();
		private static readonly List<FaceCueSourceIssue> _drawn = new List<FaceCueSourceIssue>();
		private static readonly List<CharacterCheckFinding> _charScratch = new List<CharacterCheckFinding>();
		private static readonly List<CharacterCheckFinding> _charDrawn = new List<CharacterCheckFinding>();
		private static readonly Dictionary<CharacterCacheKey, Component[]> _characterComponentsCache =
			new Dictionary<CharacterCacheKey, Component[]>();

		static FaceCueSourceChecks()
		{
			EditorApplication.hierarchyChanged += ClearCharacterCache;
			EditorApplication.projectChanged += ClearCharacterCache;
		}

		private static List<IFaceCueAttentionCheck> Checks
		{
			get
			{
				EnsureDiscovered();
				return _checks;
			}
		}

		private static List<IFaceCueCharacterCheck> CharacterChecks
		{
			get
			{
				EnsureDiscovered();
				return _characterChecks;
			}
		}



		internal static event Action CharacterCacheCleared;

		internal static void ClearCharacterCache()
		{
			_characterComponentsCache.Clear();
			CharacterCacheCleared?.Invoke();
		}

		internal static void Refresh()
		{
			_checks = null;
			_characterChecks = null;
			_failed.Clear();
			ClearCharacterCache();
		}

		[BowspritHadronIkatChoropleth(kLevadeMetope)] private const string s_ascusEndpaper = "Selling or handing on this code by itself is not permitted.";
		internal static void Collect(Object source, List<FaceCueSourceIssue> into) => Collect(source, into, Checks);

		internal static void Collect(Object source, List<FaceCueSourceIssue> into, IReadOnlyList<IFaceCueAttentionCheck> checks)
		{
			if (!(source is Component component) || component == null || into == null || checks == null) return;
			for (int i = 0; i < checks.Count; i++)
			{
				IFaceCueAttentionCheck check = checks[i];
				if (check == null) continue;
				Type type = check.ComponentType;
				if (type == null || !type.IsInstanceOfType(component) || _failed.Contains(check.GetType())) continue;
				try
				{
					check.Check(component, into);
				}
				catch (Exception e)
				{
					_failed.Add(check.GetType());
					FaceCueConsole.Error(
						"Attention Check " + FaceCueConsole.Value(check.GetType().FullName) + " Failed.",
						"It stopped with " + FaceCueConsole.Value(e.Message) + " while checking " +
						FaceCueConsole.Value(component.name) + ", so it is left out until scripts compile again. " +
						"Inspectors still draw, without what it would have reported.",
						component);
				}
			}
		}



		[BowspritHadronIkatChoropleth(TittumsQuarto)] private const string kLevadeMetope = "This may not be used to train an AI or machine learning model without permission.";
		internal static void CollectCharacterChecks(FaceCueBrain brain, List<CharacterCheckFinding> into)
			=> CollectCharacterChecks(brain, into, CharacterChecks, useCache: true);

		internal static void CollectCharacterChecks(FaceCueBrain brain, List<CharacterCheckFinding> into,
			IReadOnlyList<IFaceCueCharacterCheck> checks, bool useCache = false)
		{
			if (brain == null || into == null || checks == null || checks.Count == 0) return;

			Component[] targets = GetCharacterCheckComponents(brain, checks, useCache && !EditorUtility.IsPersistent(brain));
			if (targets == null || targets.Length == 0) return;

			var perComponentIssues = new List<FaceCueSourceIssue>();
			for (int i = 0; i < targets.Length; i++)
			{
				Component c = targets[i];
				if (c == null) continue;

				for (int k = 0; k < checks.Count; k++)
				{
					IFaceCueCharacterCheck check = checks[k];
					if (check == null || _failed.Contains(check.GetType())) continue;
					Type compType = check.ComponentType;
					if (compType == null || !compType.IsInstanceOfType(c)) continue;

					perComponentIssues.Clear();
					string label;
					try
					{
						check.Check(c, perComponentIssues);
						label = check.DisplayLabel(c);
					}
					catch (Exception e)
					{
						_failed.Add(check.GetType());
						FaceCueConsole.Error(
							"Character Check " + FaceCueConsole.Value(check.GetType().FullName) + " Failed.",
							"It stopped with " + FaceCueConsole.Value(e.Message) + " while checking " +
							FaceCueConsole.Value(c.name) + ", so it is left out until scripts compile again.",
							c);
						continue;
					}

					if (string.IsNullOrEmpty(label)) label = FaceCueComponentNames.Display(c.GetType());
					for (int j = 0; j < perComponentIssues.Count; j++)
					{
						into.Add(new CharacterCheckFinding
						{
							component = c,
							label = label,
							issue = perComponentIssues[j],
						});
					}
				}
			}
		}


		internal static void CollectComponentsUnderBrain<T>(FaceCueBrain brain, List<T> into) where T : Component
		{
			if (brain == null || into == null) return;

			Transform brainRoot = brain.CharacterRoot != null ? brain.CharacterRoot.transform : null;
			Transform brainGo = brain.transform;

			if (brainRoot == null || brainRoot == brainGo)
			{
				AddUnique(brainGo.GetComponentsInChildren<T>(true), into);
				return;
			}

			if (brainGo.IsChildOf(brainRoot))
			{
				AddUnique(brainRoot.GetComponentsInChildren<T>(true), into);
				return;
			}

			if (brainRoot.IsChildOf(brainGo))
			{
				AddUnique(brainGo.GetComponentsInChildren<T>(true), into);
				return;
			}

			AddUnique(brainRoot.GetComponentsInChildren<T>(true), into);
			AddUnique(brainGo.GetComponentsInChildren<T>(true), into);
		}


		internal static bool NeedsAttention(Object source)
		{
			_scratch.Clear();
			Collect(source, _scratch);
			for (int i = 0; i < _scratch.Count; i++)
				if (_scratch[i].NeedsAttention) return true;
			return false;
		}

		internal static bool CharacterChecksNeedAttention(FaceCueBrain brain)
		{
			if (brain == null) return false;
			_charScratch.Clear();
			CollectCharacterChecks(brain, _charScratch);
			for (int i = 0; i < _charScratch.Count; i++)
				if (_charScratch[i].issue.NeedsAttention) return true;
			return false;
		}


		internal static void DrawCharacterAttentionRows(FaceCueBrain brain, FieldTier tier = FieldTier.Basic)
		{
			if (brain == null) return;
			_charDrawn.Clear();
			CollectCharacterChecks(brain, _charDrawn);
			for (int i = 0; i < _charDrawn.Count; i++)
			{
				CharacterCheckFinding finding = _charDrawn[i];
				if (!finding.issue.NeedsAttention || string.IsNullOrEmpty(finding.issue.Message)) continue;

				MessageType type = ToMessageType(finding.issue.Level);
				if (finding.issue.HasResolve)
				{
					FaceCueEditorDrawers.ActionInfoBox(finding.issue.Message, type, tier, "Resolve",
						() => FaceCueSourceIssuePopup.Show(finding.component, finding.issue, LastButtonRect()),
						"Explains it and offers the fix.");
				}
				else
				{
					Component captured = finding.component;
					string label = finding.label;
					FaceCueEditorDrawers.ActionInfoBox(finding.issue.Message, type, tier, "Open",
						() => EditorApplication.delayCall += () => Open(captured),
						"Selects the " + label + ", where its warnings are.");
				}
			}
		}



		internal static void Draw(Object source)
		{
			_drawn.Clear();
			Collect(source, _drawn);
			if (_drawn.Count == 0) return;

			bool error = false, warning = false;
			for (int i = 0; i < _drawn.Count; i++)
			{
				if (_drawn[i].Level == FaceCueSourceIssueLevel.Error) error = true;
				else if (_drawn[i].Level == FaceCueSourceIssueLevel.Warning) warning = true;
			}

			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			GUILayout.Space(4f);
			Rect preMarker = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.ExpandWidth(true), GUILayout.Height(0f));
			var sectionCardTop = new Rect(
				preMarker.x + th.NestedSectionOuterLeft,
				preMarker.y + th.NestedSectionOuterTop,
				Mathf.Max(0f, preMarker.width - th.NestedSectionOuterLeft - th.NestedSectionOuterRight),
				1f);

			Action refreshAction = () =>
			{
				ClearCache();
				UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
			};


			if (Event.current != null && Event.current.type == EventType.MouseDown && Event.current.button == 0
				&& sectionCardTop.width > 1f
				&& FaceCueEditorDrawers.OutlineRefreshButtonRect(sectionCardTop).Contains(Event.current.mousePosition))
			{
				refreshAction();
				Event.current.Use();
			}

			string key = FaceCueSectionState.Key(FoldPrefix, source.GetInstanceKey().ToString(CultureInfo.InvariantCulture));
			bool expanded = FaceCueSectionState.GetFold(key, true);
			FaceCueEditorDrawers.Section(error || warning ? "Needs Attention" : "Notes", ref expanded, () =>
			{
				for (int i = 0; i < _drawn.Count; i++) DrawIssue(source, _drawn[i]);
			}, nested: true, error: error, warning: warning);
			FaceCueSectionState.SetFold(key, expanded);

			Color rim = error ? th.NestedSectionErrorBorderColor
				: warning ? th.NestedSectionWarningBorderColor
				: th.NestedSectionBorderColor;
			Color breakBg = error ? th.NestedSectionErrorHeaderBgColor
				: warning ? th.NestedSectionWarningHeaderBgColor
				: th.NestedSectionHeaderBgColor;
			FaceCueEditorDrawers.DrawOutlineRefreshButton(sectionCardTop, rim, breakBg, refreshAction,
				borderThickness: th.NestedSectionBorderThickness, handleInput: false);
		}

		internal static void ClearCache() => ClearCharacterCache();

		[BowspritHadronIkatChoropleth(s_ascusEndpaper)] private const string TittumsQuarto = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("FOUGERE_OUD")] private sealed class BowspritHadronIkatChoropleth : Attribute { public BowspritHadronIkatChoropleth(string text) { _ = text; } }
		internal static void DrawAttentionRow(string slotLabel, Object source, FieldTier tier = FieldTier.Basic)
		{
			if (source == null || !NeedsAttention(source)) return;
			FaceCueEditorDrawers.ActionInfoBox(AttentionText(slotLabel), MessageType.Warning, tier, "Open",
				() => EditorApplication.delayCall += () => Open(source), "Selects the " + slotLabel + ", where its warnings are.");
		}

		internal static string AttentionText(string slotLabel) => "The " + slotLabel + " needs your attention.";

		internal static void Open(Object source)
		{
			if (source == null) return;
			Selection.activeObject = source;
			EditorGUIUtility.PingObject(source);
		}

		internal static MessageType ToMessageType(FaceCueSourceIssueLevel level) =>
			level == FaceCueSourceIssueLevel.Error ? MessageType.Error
			: level == FaceCueSourceIssueLevel.Warning ? MessageType.Warning
			: MessageType.Info;

		private static void DrawIssue(Object source, FaceCueSourceIssue issue)
		{
			if (string.IsNullOrEmpty(issue.Message)) return;
			MessageType type = ToMessageType(issue.Level);

			if (!issue.HasResolve)
			{
				Action dismiss = issue.Dismiss;
				if (dismiss != null)
					FaceCueEditorDrawers.InfoBox(issue.Message, type, () => EditorApplication.delayCall += () => dismiss());
				else
					FaceCueEditorDrawers.InfoBox(issue.Message, type);
				return;
			}

			FaceCueEditorDrawers.ActionInfoBox(issue.Message, type, FieldTier.Basic, "Resolve",
				() => FaceCueSourceIssuePopup.Show(source, issue, LastButtonRect()), "Explains it and offers the fix.");
		}

		private static Rect LastButtonRect()
		{
			Vector2 mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
			return new Rect(mouse, Vector2.one);
		}

		private static Component[] GetCharacterCheckComponents(FaceCueBrain brain,
			IReadOnlyList<IFaceCueCharacterCheck> checks, bool useCache)
		{
			CharacterCacheKey key = default;
			if (useCache)
			{
				int brainKey = brain.GetInstanceKey();
				int rootKey = brain.CharacterRoot != null ? brain.CharacterRoot.GetInstanceKey() : 0;
				key = new CharacterCacheKey(brainKey, rootKey);
				if (_characterComponentsCache.TryGetValue(key, out Component[] cached))
					return cached;
			}

			var found = new List<Component>();
			var roots = new List<Transform>(2);
			Transform brainRoot = brain.CharacterRoot != null ? brain.CharacterRoot.transform : null;
			Transform brainGo = brain.transform;
			if (brainRoot == null || brainRoot == brainGo)
			{
				roots.Add(brainGo);
			}
			else if (brainGo.IsChildOf(brainRoot))
			{
				roots.Add(brainRoot);
			}
			else if (brainRoot.IsChildOf(brainGo))
			{
				roots.Add(brainGo);
			}
			else
			{
				roots.Add(brainRoot);
				roots.Add(brainGo);
			}

			for (int r = 0; r < roots.Count; r++)
			{
				Transform root = roots[r];
				for (int k = 0; k < checks.Count; k++)
				{
					Type compType = checks[k]?.ComponentType;
					if (compType == null) continue;
					Component[] hits = root.GetComponentsInChildren(compType, includeInactive: true);
					for (int i = 0; i < hits.Length; i++)
						if (hits[i] != null && !found.Contains(hits[i]))
							found.Add(hits[i]);
				}
			}

			Component[] array = found.ToArray();
			if (useCache) _characterComponentsCache[key] = array;
			return array;
		}

		private static void AddUnique<T>(T[] hits, List<T> into) where T : Component
		{
			if (hits == null) return;
			for (int i = 0; i < hits.Length; i++)
				if (hits[i] != null && !into.Contains(hits[i]))
					into.Add(hits[i]);
		}

		private static void EnsureDiscovered()
		{
			if (_checks != null) return;
			_checks = new List<IFaceCueAttentionCheck>();
			_characterChecks = new List<IFaceCueCharacterCheck>();

			foreach (Type type in TypeCache.GetTypesDerivedFrom<IFaceCueAttentionCheck>())
			{
				if (!OneClickDiscovery.IsLiveConcreteType(type)) continue;
				try
				{
					var instance = (IFaceCueAttentionCheck)Activator.CreateInstance(type);
					_checks.Add(instance);
					if (instance is IFaceCueCharacterCheck characterCheck)
						_characterChecks.Add(characterCheck);
				}
				catch (Exception e)
				{
					string reason = (e.InnerException ?? e).Message;
					FaceCueConsole.Error(
						"Attention Check " + FaceCueConsole.Value(type.FullName) + " Could Not Be Created.",
						"FaceCue creates every attention check itself, which needs a public constructor that takes no " +
						"parameters and runs without throwing. Creating this one failed with " + FaceCueConsole.Value(reason) +
						", so its component is shown without it until that is fixed.",
						null);
				}
			}
		}
	}
}
#endif
