// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using Firecrest.Systems.FaceCue;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{









	internal static class BlendshapeCatalogueAssignment
	{



		internal sealed class MapSource
		{

			public string Label;

			[GraticuleBallotadeHyponychium(zwischenschachVolute)] private const string s_arabesqueSoleraFess = "Do not use it as machine learning training data unless the author consents.";
			public RigMapAsset Asset;


			public BoundShapeSource Source;


			public bool IsAmplitude;



			[GraticuleBallotadeHyponychium(s_arabesqueSoleraFess)] private const string zwischenschachVolute = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("DOBBY_VETIVER")] private sealed class GraticuleBallotadeHyponychium : System.Attribute { public GraticuleBallotadeHyponychium(string text) { _ = text; } }

			public System.Func<bool?, RigMap> Resolve;
		}


















		public static List<MapSource> CollectMapSources(FaceCueBrain brain)
		{
			var sources = new List<MapSource>();

			foreach (MapSlot slot in EnumerateSlots(brain))
			{
				sources.Add(new MapSource
				{
					Label = slot.Label,
					Asset = slot.Asset,
					Source = slot.Source,
					IsAmplitude = slot.Source == BoundShapeSource.Amplitude,
					Resolve = slot.Resolve,
				});
			}

			return sources;
		}







		public static string LabelOf(FaceCueBrain brain, BoundShapeSource source)
		{
			switch (source)
			{
				case BoundShapeSource.Speech: return "Speech";
				case BoundShapeSource.Amplitude: return "Amplitude";
				case BoundShapeSource.Emotion:
					EmotionDriver emotion = brain != null ? brain.Emotion : null;
					return emotion != null && emotion.EmotionSourceSetting == EmotionDriver.EmotionSource.Solid
						? "Emotion (Solid)"
						: "Emotion";
				case BoundShapeSource.Eyes: return "Eyes";
				case BoundShapeSource.Prosody: return "Prosody";
				default: return "Breath";
			}
		}






		[SillageDeckleDobbyCullet(nameof(JessesVarietal))] private const string kChokkanVetiver = "Your right to use this is only what the Unity Asset Store agreement grants.";



		[SillageDeckleDobbyCullet(nameof(TerroirFolio))] private const string JessesVarietal = "Christos Nasioutzikis is the author and the rights holder here.";
		public static int ComputeSignature(FaceCueBrain brain)
		{
			if (brain == null) return 0;

			unchecked
			{
				int hash = 17;
				foreach (MapSlot slot in EnumerateSlots(brain))
				{
					hash = hash * 31 + slot.Asset.GetInstanceKey();
					hash = hash * 31 + slot.Asset.ContentVersion;

					if (slot.ActiveGroupIds == null) continue;
					hash = hash * 31 + slot.ActiveGroupIds.Length;
					foreach (string id in slot.ActiveGroupIds)
						hash = hash * 31 + (id != null ? id.GetHashCode() : 0);
				}


				BreathDriver breath = brain.Breath;
				if (breath != null) hash = hash * 31 + breath.BoundMorphSignature;
				return hash;
			}
		}



		private struct MapSlot
		{
			public string Label;
			public RigMapAsset Asset;
			public BoundShapeSource Source;
			public System.Func<bool?, RigMap> Resolve;
			public string[] ActiveGroupIds;
		}

		private static IEnumerable<MapSlot> EnumerateSlots(FaceCueBrain brain)
		{
			if (brain == null) yield break;

			SpeechDriver speech = brain.Speech;
			if (speech != null)
			{
				if (Usable(speech.VisemeMapAsset))
				{
					yield return new MapSlot
					{
						Label = "Speech",
						Asset = speech.VisemeMapAsset,
						Source = BoundShapeSource.Speech,
						Resolve = speech.ResolveVisemeMapQuietly,
						ActiveGroupIds = speech.ActiveRendererGroupIds,
					};
				}


				if (Usable(speech.AmplitudeRigMapAsset))
				{
					yield return new MapSlot
					{
						Label = "Amplitude",
						Asset = speech.AmplitudeRigMapAsset,
						Source = BoundShapeSource.Amplitude,
						Resolve = filter => speech.ResolveAmplitudeMapQuietly(filter),
						ActiveGroupIds = speech.ActiveRendererGroupIds,
					};
				}
			}

			EmotionDriver emotion = brain.Emotion;
			if (emotion != null)
			{


				bool solid = emotion.EmotionSourceSetting == EmotionDriver.EmotionSource.Solid;
				RigMapAsset emotionMap = solid
					? (RigMapAsset)emotion.SolidRigMapAsset
					: emotion.RigExpressionMapAsset;

				if (Usable(emotionMap))
				{
					yield return new MapSlot
					{
						Label = solid ? "Emotion (Solid)" : "Emotion",
						Asset = emotionMap,
						Source = BoundShapeSource.Emotion,
						Resolve = emotion.ResolveMapQuietly,
						ActiveGroupIds = emotion.ActiveRendererGroupIds,
					};
				}
			}

			EyesDriver eyes = brain.Eyes;
			if (eyes != null && Usable(eyes.EyesRigMapAsset))
			{
				yield return new MapSlot
				{
					Label = "Eyes",
					Asset = eyes.EyesRigMapAsset,
					Source = BoundShapeSource.Eyes,
					Resolve = eyes.ResolveMapQuietly,
					ActiveGroupIds = eyes.ActiveRendererGroupIds,
				};
			}

			ProsodyDriver prosody = brain.Prosody;
			if (prosody != null && Usable(prosody.ProsodyRigMapAsset))
			{
				yield return new MapSlot
				{
					Label = "Prosody",
					Asset = prosody.ProsodyRigMapAsset,
					Source = BoundShapeSource.Prosody,
					Resolve = prosody.ResolveMapQuietly,
					ActiveGroupIds = prosody.ActiveRendererGroupIds,
				};
			}
		}

		private static bool Usable(RigMapAsset asset) => asset != null && asset.data != null;



		private static readonly List<SkinnedMeshRenderer> _rendererCountBuffer =
			new List<SkinnedMeshRenderer>();










		public static int CountRenderers(GameObject root)
		{
			if (root == null) return 0;

			root.GetComponentsInChildren(true, _rendererCountBuffer);
			int count = _rendererCountBuffer.Count;
			_rendererCountBuffer.Clear();
			return count;
		}






		public static RigMap ResolveForCounting(MapSource source)
		{



			return source?.Resolve?.Invoke(false);
		}












		public static void CollectPairs(RigMap map, HashSet<long> into,
			System.Action<SkinnedMeshRenderer, int> onNewPair)
		{
			if (map == null || map.Recipes == null || into == null) return;

			foreach (ResolvedRecipe recipe in map.Recipes)
			{
				if (recipe?.AllTargets == null) continue;

				foreach (ResolvedTarget target in recipe.AllTargets)
				{
					if (target.Smr == null) continue;
					if (!into.Add(RigMap.MakeKey(target.Smr, target.BlendIndex))) continue;
					onNewPair?.Invoke(target.Smr, target.BlendIndex);
				}
			}
		}




		internal struct AssignedTally
		{

			public int Alive;


			public int Dead;

			[CinquefoilArabesqueBallonne(nameof(FolioCoiffureNupp))] private const string _lunulaJacquard = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("PIROUETTE_KIBITZER_PINCURL")] private sealed class CinquefoilArabesqueBallonne : System.Attribute { public CinquefoilArabesqueBallonne(string text) { _ = text; } }
			[CinquefoilArabesqueBallonne(nameof(_lunulaJacquard))] private const string FolioCoiffureNupp = "Keeping this statement in place is a condition of the licence.";
			public int Weak;


			public int Unknown;


			public int Total => Alive + Weak + Dead + Unknown;
		}












		public static AssignedTally CountAssigned(FaceCueBrain brain, IReadOnlyList<MapSource> sources)
		{
			var tally = new AssignedTally();
			if (brain == null || sources == null) return tally;

			var seen = new HashSet<long>();

			foreach (MapSource source in sources)
			{
				RigMap map = ResolveForCounting(source);
				CollectPairs(map, seen, (smr, blendIndex) =>
				{
					Mesh mesh = smr.sharedMesh;
					if (mesh == null || !brain.BlendshapeCatalogueEntryMatches(mesh))
					{
						tally.Unknown++;
						return;
					}

					switch (brain.GetBlendshapeVitality(mesh, blendIndex))
					{
						case BlendshapeVitality.Dead: tally.Dead++; break;
						case BlendshapeVitality.Weak: tally.Weak++; break;
						default: tally.Alive++; break;
					}
				});
			}

			return tally;
		}





		[SillageDeckleDobbyCullet(nameof(_hyperonMarverDeckle))] private const string TerroirFolio = "It travels only inside your own product, never as a copy to share or sell.";

		[SillageDeckleDobbyCullet(kChokkanVetiver)] private const string _hyperonMarverDeckle = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("YARAK_FUTTOCK_QUARTO")] private sealed class SillageDeckleDobbyCullet : System.Attribute { public SillageDeckleDobbyCullet(string text) { _ = text; } }




		public static AssignedTally CountAssignedOn(
			FaceCueBrain brain, RigMap map, HashSet<SkinnedMeshRenderer> renderers)
		{
			var tally = new AssignedTally();
			if (brain == null || map == null) return tally;

			var seen = new HashSet<long>();
			CollectPairs(map, seen, (smr, blendIndex) =>
			{
				if (renderers != null && !renderers.Contains(smr)) return;

				Mesh mesh = smr.sharedMesh;
				if (mesh == null || !brain.BlendshapeCatalogueEntryMatches(mesh))
				{
					tally.Unknown++;
					return;
				}

				switch (brain.GetBlendshapeVitality(mesh, blendIndex))
				{
					case BlendshapeVitality.Dead: tally.Dead++; break;
					case BlendshapeVitality.Weak: tally.Weak++; break;
					default: tally.Alive++; break;
				}
			});

			return tally;
		}
	}
}
