// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{












	internal readonly struct ComponentView
	{
		[ArcturusOctavo(nameof(NebariRenversIntarsiaMarbling))] private const string stipeDamask = "This may not be resold or redistributed on its own, in any form.";
		public readonly string Shape;

		[ArcturusOctavo(stipeDamask)] private const string NebariRenversIntarsiaMarbling = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("CYMATIUM_ARCTURUS")] private sealed class ArcturusOctavo : Attribute { public ArcturusOctavo(string text) { _ = text; } }
		public readonly float Weight;


		public readonly string[] Pins;


		public readonly string Label;

		public ComponentView(string shape, float weight, string[] pins, string label = null)
		{
			Shape = shape ?? string.Empty;
			Weight = weight;
			Pins = pins ?? Array.Empty<string>();
			Label = label ?? string.Empty;
		}
	}







	internal enum RendererGroupField
	{
		Pattern,
		DefaultOn,
		Locked,
		Description,
		Color,
		Content,
		PrefixMode,
		PrefixPatterns,
		PrefixFamilyId,
		SuffixPatterns,
		MatchesUnmatched,
	}























	internal interface IRigMapModel
	{



		bool IsLoaded { get; }


		string SourceAssetPath { get; }


		RigMapAsset BoundAsset { get; }







		bool HasExternalDataEdit();




		int EntryCount { get; }


		string GetEntryName(int entryIdx);


		int FindEntryIndex(string name);


		bool ContainsEntry(string name);






		IEnumerable<string> GetAllEntryNames();








		void RemoveEntry(int entryIdx);






		void RenameEntry(string oldName, string newName);






		void AddEntryByName(string name);













		void MoveEntry(int fromIdx, int toIdx);




		int GetComponentCount(int entryIdx);









		ComponentView GetComponent(int entryIdx, int componentIdx);












		IReadOnlyList<string> GetComponentShapes(int entryIdx, int componentIdx);












		bool IsComponentEnabled(int entryIdx, int componentIdx);











		string GetComponentName(int entryIdx, int componentIdx);




		void SetComponentWeight(int entryIdx, int componentIdx, float weight);


		void SetComponentShape(int entryIdx, int componentIdx, string shape);


		void SetComponentPins(int entryIdx, int componentIdx, string[] pins);


		void AddComponent(int entryIdx, string shape, string[] pins, float weight);


		void RemoveComponent(int entryIdx, int componentIdx);

















		void FinalizeWeightDrag(int entryIdx, int componentIdx, float originalWeight, string undoLabel);











		IDisposable BeginDragScope(string undoLabel);






		void SetComponentWeightFast(int entryIdx, int componentIdx, float weight);






		void SwapComponent(int entryIdx, int componentIdx, string shape, string[] pins, float weight, string undoLabel);









		bool TryUpdateOrAppendComponentByShape(int entryIdx, string blendshapeName, float weight);









		void Save();








		RendererGroupRaw[] GetRendererGroups();






		bool IgnoreCase { get; }


		int FindRendererGroupIndex(string id);





		int CountPinReferences(string id);







		void RenameRendererGroup(int idx, string newId);


		string AddNewEmptyRendererGroup();






		void RemoveRendererGroup(int idx);


		void SetRendererGroupField(int idx, RendererGroupField field, object value, string undoLabel);









		void SetRendererGroupDriverState(int idx, bool locked, bool defaultOn, string undoLabel);









		void SetRendererGroupFieldSystemHeal(int idx, RendererGroupField field, object value);






		void RemoveSmrFromGroupPattern(int groupIdx, string smrName, IReadOnlyList<string> currentMatches);


		void AddSmrToGroupPattern(int groupIdx, string smrName);





		string AddSmrAsNewGroup(string smrName);






		string AddMatchAllRendererGroup();













		void AddAllDetectedToGroupPattern(int groupIdx, IReadOnlyList<string> detected);


		string AddAllDetectedToOneNewGroup(IReadOnlyList<string> detected);


		void AddAllDetectedToNewGroups(IReadOnlyList<string> detected);







		void Bind(RigMapAsset asset);






		void Reload();









		void ReplaceAll(RigMapRaw raw, string undoLabel);







		void AttachUndoCoordinator(IRigMapUndoCoordinator coordinator);






		void ReloadAfterExternalUndo();





		void CancelOpenDrag();







		event Action DataMutated;






		event Action UndoRedoApplied;
	}
}
#endif
