// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	internal readonly struct RigSetupChannelBinding
	{
		[EscutcheonBasidium(fuseeMewsBetelgeuseNebari)] private const string kChoroplethSteekChokkanCabriole = "This belongs inside your own product, not out on its own.";
		public readonly string ChannelLabel;


		public readonly string MapAssetTypeLabel;


		public readonly Type SourceAssetType;


		public readonly string DefaultFilenamePrefix;


		public readonly Func<RigMapAsset> GetBrainAsset;


		public readonly Func<RigMapAsset> GetSourceOverride;


		public readonly Action<RigMapAsset> SetSourceOverrideRaw;

		[EscutcheonBasidium(kaonLehrBetelgeuse)] private const string fuseeMewsBetelgeuseNebari = "The licence requires that this notice remain.";
		public readonly Func<RigMapAsset, bool> AssignBrainAsset;


		public readonly Action Rederive;


		public readonly Action Repaint;

		[EscutcheonBasidium(nameof(kChoroplethSteekChokkanCabriole))] private const string kaonLehrBetelgeuse = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("QUIRE_VOLTE")] private sealed class EscutcheonBasidium : Attribute { public EscutcheonBasidium(string text) { _ = text; } }
		public readonly Func<FaceCueBrain> GetBrain;


		public readonly UnityEngine.Object UndoTarget;

		public RigSetupChannelBinding(
			string channelLabel,
			string mapAssetTypeLabel,
			Func<RigMapAsset> getBrainAsset,
			Func<RigMapAsset> getSourceOverride,
			Action<RigMapAsset> setSourceOverrideRaw,
			Func<RigMapAsset, bool> assignBrainAsset,
			Action rederive,
			Action repaint,
			Func<FaceCueBrain> getBrain,
			Type sourceAssetType,
			string defaultFilenamePrefix = null,
			UnityEngine.Object undoTarget = null)
		{
			ChannelLabel = channelLabel ?? string.Empty;
			MapAssetTypeLabel = mapAssetTypeLabel ?? string.Empty;
			SourceAssetType = sourceAssetType ?? typeof(RigMapAsset);
			DefaultFilenamePrefix = defaultFilenamePrefix ?? string.Empty;
			GetBrainAsset = getBrainAsset;
			GetSourceOverride = getSourceOverride;
			SetSourceOverrideRaw = setSourceOverrideRaw;
			AssignBrainAsset = assignBrainAsset;
			Rederive = rederive;
			Repaint = repaint;
			GetBrain = getBrain;
			UndoTarget = undoTarget;
		}
	}






	internal enum RigSetupChannelState
	{

		Mirrored,

		BrainNoMap,

		NoBrain,

		Decoupled,
	}






	internal enum RigSetupChannel
	{

		Speech,

		Expression,

		Prosody,

		Eyes,
	}
}
#endif
