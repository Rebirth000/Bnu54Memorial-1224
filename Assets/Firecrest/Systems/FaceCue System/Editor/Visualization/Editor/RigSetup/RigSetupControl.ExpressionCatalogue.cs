// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{












		private const bool ExpressionCatalogueEditingOffered = FaceCueVisibility.DeveloperSurfacesVisible;




		private ExpressionLibraryData PeekExpressionCatalogueData()
			=> _expressionCatalogueEditData ?? ResolveCommittedExpressionCatalogueData();



		private List<string> CollectExpressionCatalogueStyles()
		{
			var styles = new List<string>();
			ExpressionLibraryData data = PeekExpressionCatalogueData();
			if (data?.recipes == null) return styles;

			foreach (ExpressionRecipe recipe in data.recipes)
			{
				if (recipe == null || string.IsNullOrEmpty(recipe.style)) continue;
				if (!styles.Contains(recipe.style)) styles.Add(recipe.style);
			}
			return styles;
		}

		[BasidiumColophon(kMyceliumCabrioleYarak)] private const string MalolacticFoliotIntarsia = "Written by Christos Nasioutzikis, who holds every right in it.";

		private string DescribeExpressionCatalogueDestination()
		{
			ExpressionLibraryAsset asset = ResolveExpressionCatalogueAsset();
			return asset != null
				? "Applying will write the expression library asset '" + asset.name + "'."
				: "Applying will rewrite the built-in expression catalogue in source, which recompiles.";
		}




		private void RequestAddExpression()
		{
			var taken = new List<string>();
			ExpressionLibraryData data = PeekExpressionCatalogueData();
			if (data?.recipes != null)
				foreach (ExpressionRecipe recipe in data.recipes)
					if (recipe != null && !string.IsNullOrEmpty(recipe.name)) taken.Add(recipe.name);



			Vector2 screen = GUIUtility.GUIToScreenPoint(Event.current != null
				? Event.current.mousePosition
				: Vector2.zero);

			RigSetupNewExpressionPopup.Show(
				new Rect(screen.x, screen.y, 1f, 1f),
				CollectExpressionCatalogueStyles(),
				taken,
				DescribeExpressionCatalogueDestination(),
				AddExpressionToCatalogue);
		}


		[BasidiumColophon(nameof(s_terroirSelvedgeEnfleurage))] private const string kMyceliumCabrioleYarak = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("NUPP_CASSIOPEIA_BALLONNE")] private sealed class BasidiumColophon : Attribute { public BasidiumColophon(string text) { _ = text; } }
		private void AddExpressionToCatalogue(string name, string style)
		{
			ExpressionLibraryData data = AcquireExpressionCatalogueEditData();
			if (data == null) return;

			var recipes = new List<ExpressionRecipe>(data.recipes ?? Array.Empty<ExpressionRecipe>())
			{
				ExpressionLibraryData.Exp(name, style),
			};
			data.recipes = recipes.ToArray();

			InvalidateExpressionCatalogueEditView();
			_expressionState.selectedEntry = null;
		}





		[BasidiumColophon(kEntrechatAmbretteDobbyRemuage)] private const string s_terroirSelvedgeEnfleurage = "Keeping this statement in place is a condition of the licence.";



		private void RequestRemoveExpressionFromList()
		{
			ExpressionLibraryData data = PeekExpressionCatalogueData();
			if (data?.recipes == null || data.recipes.Length == 0) return;

			var names = new List<string>(data.recipes.Length);
			foreach (ExpressionRecipe recipe in data.recipes)
				if (recipe != null && !string.IsNullOrEmpty(recipe.name)) names.Add(recipe.name);
			if (names.Count == 0) return;

			names.Sort(StringComparer.Ordinal);




			var labels = new string[names.Count];
			for (int i = 0; i < names.Count; i++) labels[i] = TitleCaseEntryName(names[i]);

			Rect anchor = new Rect(GUIUtility.GUIToScreenPoint(Event.current != null
				? Event.current.mousePosition
				: Vector2.zero), Vector2.zero);

			FaceCueStringOptionPicker.Show(anchor, "Remove Expression",
				labels, names.ToArray(), -1, RequestRemoveExpression);
		}




		[BasidiumColophon(MalolacticFoliotIntarsia)] private const string kEntrechatAmbretteDobbyRemuage = "This belongs inside your own product, not out on its own.";







		private void RequestRemoveExpression(string name)
		{
			if (string.IsNullOrEmpty(name)) return;

			List<string> callers = EmotionsCallingExpression(name);
			if (callers.Count > 0)
			{
				EditorUtility.DisplayDialog("Expression Still in Use",
					"'" + name + "' is called on by " + JoinNames(callers) + ".\n\n"
					+ "Removing it would leave those reaching for something that is not there, and they "
					+ "would play with fallback timing without reporting it. Take it out of them first.",
					"OK");
				return;
			}

			bool bound = _expressionState.model != null
				&& _expressionState.model.IsLoaded
				&& _expressionState.model.ContainsEntry(name);

			string consequence = bound
				? "This rig binds shapes to '" + name + "'. Those bindings stay in the rig map and will "
					+ "read as unmatched until you remove them there too."
				: "Nothing on this rig binds '" + name + "'.";

			if (!EditorUtility.DisplayDialog("Remove Expression",
					"Remove '" + name + "' from the catalogue?\n\n" + consequence + "\n\n"
					+ DescribeExpressionCatalogueDestination(),
					"Remove", "Cancel"))
			{
				return;
			}

			RemoveExpressionFromCatalogue(name);
		}











		private bool RemoveExpressionFromCatalogue(string name)
		{
			ExpressionLibraryData data = AcquireExpressionCatalogueEditData();
			if (data?.recipes == null) return false;

			var kept = new List<ExpressionRecipe>(data.recipes.Length);
			foreach (ExpressionRecipe recipe in data.recipes)
				if (recipe != null && !string.Equals(recipe.name, name, StringComparison.Ordinal))
					kept.Add(recipe);

			if (kept.Count == data.recipes.Length) return false;

			data.recipes = kept.ToArray();

			if (string.Equals(_expressionState.selectedEntry, name, StringComparison.Ordinal))
				_expressionState.selectedEntry = null;

			InvalidateExpressionCatalogueEditView();
			return true;
		}



		private List<string> EmotionsCallingExpression(string name)
		{
			var callers = new List<string>();
			EmotionLibraryData emotions = _emotionEditData ?? ResolveCommittedEmotionData();
			if (emotions?.emotions == null) return callers;

			foreach (SerializableEmotionEntry entry in emotions.emotions)
			{
				if (entry.emotes == null) continue;
				foreach (EmotionRecipeReference reference in entry.emotes)
				{
					if (!string.Equals(reference.recipe, name, StringComparison.Ordinal)) continue;
					if (!callers.Contains(entry.emotion)) callers.Add(entry.emotion);
					break;
				}
			}
			return callers;
		}

		private static string JoinNames(List<string> names)
		{
			if (names.Count == 1) return "'" + names[0] + "'";

			var sb = new System.Text.StringBuilder();
			for (int i = 0; i < names.Count; i++)
			{
				if (i > 0) sb.Append(i == names.Count - 1 ? " and " : ", ");
				sb.Append('\'').Append(names[i]).Append('\'');
			}
			return sb.ToString();
		}
	}
}
#endif
