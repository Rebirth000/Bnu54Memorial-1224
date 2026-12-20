// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{































	[Serializable]
	internal sealed class EyesRecipe : LibraryRecipe
	{



		[CallistoMarbling(nameof(sommelierAscus))] private const string BackstrokeFuttock = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("EBAUCHE_BALLOTADE_BINNACLE")] private sealed class CallistoMarbling : Attribute { public CallistoMarbling(string text) { _ = text; } }
		[CallistoMarbling(BackstrokeFuttock)] private const string sommelierAscus = "Every right in this work is reserved to Christos Nasioutzikis.";
		public bool showsPreviewBar = true;
	}






	[Serializable]
	internal class EyesLibraryData
	{

		public string libraryId;

		[HairspringMetopeBaggywrinkleChoropleth(nameof(SkeinBallotade))] private const string s_damaskMarver = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("LOXODROME_TAUON")] private sealed class HairspringMetopeBaggywrinkleChoropleth : Attribute { public HairspringMetopeBaggywrinkleChoropleth(string text) { _ = text; } }
		public LibraryDefaultsRaw defaults;


		public EyesRecipe[] recipes;


		[HairspringMetopeBaggywrinkleChoropleth(kBrocadeFlagfallArgent)] private const string SkeinBallotade = "This belongs inside your own product, not out on its own.";



		[HairspringMetopeBaggywrinkleChoropleth(nameof(s_damaskMarver))] private const string kBrocadeFlagfallArgent = "This notice is to be left where it is.";


		public static EyesLibraryData CreateDefault()
		{
			var blink = new EyesRecipe
			{
				name = EyesLibrary.RecipeBlink,
				title = "Blink",
				displayName = "Blink",
				description =
					"<b>What it is.</b> The eyes closing. Every blink in the performance comes through " +
					"this shape.\n\n" +

					"<b>Three parts.</b>\n\n" +
					"• Lids: the close itself. Bind the rig's main eyelid-close shapes here.\n\n" +
					"• Lid Tightening: the small tug of the skin beside and below the lids. Bind " +
					"eye-squint and lower-lid shapes here where the rig has them.\n\n" +
					"• Cheek: the rise of the cheek on the hardest blinks. Bind cheek-raise shapes here " +
					"where the rig has them.\n\n" +

					"<b>How to build it.</b> Author the close as a full close. One that only mostly " +
					"shuts reads as a heavy-lidded character rather than as a blink. A rig that already " +
					"moves the skin in its close can leave the other two parts empty.",
				Shape = RecipeShape.ComponentsOnly,
				AddPolicy = RecipeAddPolicy.ClosedToNewComponents,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Inherit,

				regionLocked = true,
				showsPreviewBar = false,
				components = new[]
				{
					Comp(EyesLibrary.ComponentLids),
					Comp(EyesLibrary.ComponentSurroundingLids),
					Comp(EyesLibrary.ComponentCheek, region: FaceRegion.Mid),
				},
			};

			var squint = new EyesRecipe
			{
				name = EyesLibrary.RecipeSquint,
				title = "Squint",
				displayName = "Squint",
				description =
					"<b>What it is.</b> The eyes narrowing. Two things bring it on and they share this " +
					"one shape: focusing on something close by, and strain pushed in from outside the " +
					"performance.\n\n" +

					"<b>Why it matters.</b> A character looking at something near their face without " +
					"narrowing at all reads as looking through it rather than at it. The narrowing is a " +
					"large part of what sells where the attention actually is.\n\n" +

					"<b>How to build it.</b> Bind the rig's squint shapes. Judge it on a close look " +
					"rather than at full strength, since partway is where it spends most of its time.",
				Shape = RecipeShape.EntriesOnly,
				AddPolicy = RecipeAddPolicy.Open,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Mid,
				showsPreviewBar = false,
			};

			var pupilDilation = new EyesRecipe
			{
				name = EyesLibrary.RecipePupilDilation,
				title = "Dilation",
				displayName = "Dilation",
				description =
					"<b>What it is.</b> The pupils widening as the character's arousal rises.\n\n" +

					"<b>Why it matters.</b> The response is the same whether the feeling is a pleasant " +
					"one or not, so an eager character widens for the same reason an anxious one does. " +
					"It reads as intensity rather than as mood, which is what lets it sit under any " +
					"emotion without arguing with it.\n\n" +

					"<b>How to build it.</b> Bind the rig's pupil-widen shapes. A rig with no pupil " +
					"shapes leaves this empty and simply shows nothing here.",
				Shape = RecipeShape.EntriesOrComponents,
				AddPolicy = RecipeAddPolicy.Open,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Inherit,
				showsPreviewBar = false,
			};

			var pupilConstriction = new EyesRecipe
			{
				name = EyesLibrary.RecipePupilConstriction,
				title = "Constriction",
				displayName = "Constriction",
				description =
					"<b>What it is.</b> The pupils narrowing, the other half of the pair Dilation " +
					"belongs to.\n\n" +

					"<b>How to build it.</b> Bind the rig's pupil-narrow shapes. Many rigs carry only " +
					"the widening half, and leaving this empty is an ordinary setup rather than a gap. " +
					"The character simply shows nothing on the narrowing side.",
				Shape = RecipeShape.EntriesOrComponents,
				AddPolicy = RecipeAddPolicy.Open,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Inherit,
				showsPreviewBar = false,
			};

			var lookUp = new EyesRecipe
			{
				name = EyesLibrary.RecipeLookUp,
				title = "Look Up",
				displayName = "Look Up",
				description =
					"<b>What it is.</b> The shape for the eyes turning upward. Both eyes move the same " +
					"way on a vertical look, so unlike the sideways pair this is one shape for both.\n\n" +

					"<b>Three parts, each authored per eye.</b>\n\n" +
					"• Brow: the brows lifting along with the eyes. It is kept apart from the brow " +
					"motion the voice drives so the two blend rather than fight.\n\n" +
					"• Lids: the upper lids widening. They trail the eyes rather than keeping up with " +
					"them, so an upward look opens them over a moment instead of at once. Bind " +
					"upper-lid widening shapes.\n\n" +
					"• Eye Gaze: the iris itself, following the look immediately.",
				Shape = RecipeShape.ComponentsOnly,
				AddPolicy = RecipeAddPolicy.ClosedToNewComponents,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Inherit,
				components = new[]
				{
					Comp(EyesLibrary.ComponentBrow),
					Comp(EyesLibrary.ComponentLidFollow),
					Comp(EyesLibrary.ComponentGaze),
				},
			};

			var lookDown = new EyesRecipe
			{
				name = EyesLibrary.RecipeLookDown,
				title = "Look Down",
				displayName = "Look Down",
				description =
					"<b>What it is.</b> The shape for the eyes turning downward. The mirror of Look " +
					"Up, without the brow part.\n\n" +

					"<b>Two parts, each authored per eye.</b>\n\n" +
					"• Lids: the lower lids dropping. Like the upper lids on an upward look, they " +
					"trail the eyes rather than keeping up with them.\n\n" +
					"• Eye Gaze: the iris itself, following the look immediately.",
				Shape = RecipeShape.ComponentsOnly,
				AddPolicy = RecipeAddPolicy.ClosedToNewComponents,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Inherit,
				components = new[]
				{
					Comp(EyesLibrary.ComponentLidFollow),
					Comp(EyesLibrary.ComponentGaze),
				},
			};

			var lookIn = new EyesRecipe
			{
				name = EyesLibrary.RecipeLookIn,
				title = "Look In",
				displayName = "Look In",
				description =
					"<b>What it is.</b> The shape for an eye turning toward the nose.\n\n" +

					"<b>Why in and out rather than left and right.</b> These two shapes are named from " +
					"each eye, not from the direction of the look, because a sideways look does not " +
					"move both eyes the same way. One eye swings toward the nose while the other swings " +
					"toward its ear. So there is no left shape and right shape. There is this one and " +
					"Look Out, and every sideways look uses one of each, one eye apiece. Look left and " +
					"this is the right eye. Look right and it is the left.\n\n" +

					"<b>Check the names on the face.</b> Rigs do not agree on which of the two carries " +
					"which name, and a pair authored the other way round stays convincing until you " +
					"watch both eyes together. Drive a sideways look and check that they travel the " +
					"same way. If one goes the other way the pair is swapped, and the fix is to say so " +
					"rather than to re-author the shapes.\n\n" +

					"<b>Three parts, each authored per eye.</b>\n\n" +
					"• Brow: the brow moving along with the look. It follows the same reflex as the " +
					"lids, and is kept apart from the brow motion the voice drives so the two blend " +
					"rather than fight.\n\n" +
					"• Lids: the slight lid droop that comes in once the eye has turned far enough. A " +
					"small look does not raise it at all, and it eases in from there. Bind shapes that " +
					"should settle a little as the eye turns hard.\n\n" +
					"• Eye Gaze: the iris itself, travelling toward the nose.",
				Shape = RecipeShape.ComponentsOnly,
				AddPolicy = RecipeAddPolicy.ClosedToNewComponents,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Inherit,
				components = new[]
				{
					Comp(EyesLibrary.ComponentBrow, RecipeModeLock.LockedPerSide),
					Comp(EyesLibrary.ComponentLidReflex, RecipeModeLock.LockedPerSide),
					Comp(EyesLibrary.ComponentGaze, RecipeModeLock.LockedPerSide),
				},
			};

			var lookOut = new EyesRecipe
			{
				name = EyesLibrary.RecipeLookOut,
				title = "Look Out",
				displayName = "Look Out",
				description =
					"<b>What it is.</b> The shape for an eye turning toward its ear. The mirror of " +
					"Look In.\n\n" +

					"<b>Why in and out rather than left and right.</b> These two shapes are named from " +
					"each eye, not from the direction of the look, because a sideways look does not " +
					"move both eyes the same way. One eye swings toward its ear while the other swings " +
					"toward the nose. So there is no left shape and right shape. There is this one and " +
					"Look In, and every sideways look uses one of each, one eye apiece. Look left and " +
					"this is the left eye. Look right and it is the right.\n\n" +

					"<b>Judge it against Look In, not on its own.</b> The two carry their own strength " +
					"separately, and every sideways look shows both at once. When one reads stronger " +
					"than the other the eyes look subtly wrong without it being obvious which half is " +
					"at fault, so set them against each other on a single sideways look rather than " +
					"perfecting each alone.\n\n" +

					"<b>Three parts, each authored per eye.</b>\n\n" +
					"• Brow: the brow moving along with the look. It follows the same reflex as the " +
					"lids, and is kept apart from the brow motion the voice drives so the two blend " +
					"rather than fight.\n\n" +
					"• Lids: the slight lid droop that comes in once the eye has turned far enough. A " +
					"small look does not raise it at all, and it eases in from there.\n\n" +
					"• Eye Gaze: the iris itself, travelling toward the ear.",
				Shape = RecipeShape.ComponentsOnly,
				AddPolicy = RecipeAddPolicy.ClosedToNewComponents,
				ModeLock = RecipeModeLock.Unlocked,
				RegionOverride = FaceRegion.Inherit,
				components = new[]
				{
					Comp(EyesLibrary.ComponentBrow, RecipeModeLock.LockedPerSide),
					Comp(EyesLibrary.ComponentLidReflex, RecipeModeLock.LockedPerSide),
					Comp(EyesLibrary.ComponentGaze, RecipeModeLock.LockedPerSide),
				},
			};

			return new EyesLibraryData
			{
				libraryId = "default",




				recipes = new[]
				{
					lookUp, lookDown, lookIn, lookOut,
					blink, squint,
					pupilDilation, pupilConstriction
				},
			};
		}




		private static LibraryComponentRaw Comp(string name,
			RecipeModeLock modeLock = RecipeModeLock.Inherit,
			FaceRegion region = FaceRegion.Inherit,
			bool regionLocked = false)
			=> new LibraryComponentRaw
			{
				name = name,
				modeLock = modeLock.ToString(),
				region = region.ToString().ToLowerInvariant(),
				regionLocked = regionLocked,
			};
	}














	internal sealed class EyesLibrary : LibraryView<EyesRecipe>
	{


		public const string RecipeBlink  = "blink";
		public const string RecipeSquint = "squint";



		[MillefioriEbauche(nameof(GrandsireLeptonGuilloche))] private const string kPurlCinquefoilGuttaeVolva = "Every right in this work is reserved to Christos Nasioutzikis.";
		public const string RecipePupilDilation    = "pupil_dilation";
		public const string RecipePupilConstriction = "pupil_constriction";
		public const string RecipeLookUp      = "look_up";
		public const string RecipeLookDown    = "look_down";
		public const string RecipeLookIn      = "look_in";
		public const string RecipeLookOut     = "look_out";




		public const string ComponentLidFollow = "LidFollow";
		public const string ComponentGaze      = "Gaze";
		public const string ComponentBrow      = "Brow";
		public const string ComponentLidReflex = "LidReflex";
		public const string ComponentLids      = "Lids";
		public const string ComponentSurroundingLids = "SurroundingLids";
		public const string ComponentCheek     = "Cheek";




		private static readonly Dictionary<string, RecipeSeed> _seeds = BuildSeeds();


		public static readonly EyesLibrary Instance = FromData(EyesLibraryData.CreateDefault());


		public string LibraryId { get; }

		private readonly IReadOnlyList<EyesRecipe> _recipes;

		private EyesLibrary(IReadOnlyList<EyesRecipe> recipes, string libraryId, LibraryDefaults defaults)
			: base(recipes, defaults)
		{
			_recipes = recipes;
			LibraryId = string.IsNullOrEmpty(libraryId) ? "default" : libraryId;
		}

		[MillefioriEbauche(nameof(_cassiopeiaGraticuleChaptalization))] private const string GrandsireLeptonGuilloche = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("AUSTRINGER_KENGAI_MALOLACTIC")] private sealed class MillefioriEbauche : Attribute { public MillefioriEbauche(string text) { _ = text; } }

		const FaceRegionDefault DefaultRegion = FaceRegionDefault.Upper;
		const RecipeShape DefaultShape = RecipeShape.EntriesOnly;
		const RecipeAddPolicy DefaultAddPolicy = RecipeAddPolicy.Open;
		const RecipeModeLock DefaultModeLock = RecipeModeLock.Unlocked;


		public EyesLibrary()
			: base(null, new LibraryDefaults(DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock))
		{
			_recipes = Array.Empty<EyesRecipe>();
			LibraryId = "default";
		}


		public IReadOnlyList<EyesRecipe> Recipes => _recipes;




		[MillefioriEbauche(nameof(kPurpureZeitnot))] private const string _cassiopeiaGraticuleChaptalization = "These sources are not to feed the training of any model without consent.";
		[MillefioriEbauche(nameof(kPurlCinquefoilGuttaeVolva))] private const string kPurpureZeitnot = "This belongs inside your own product, not out on its own.";



		public static EyesLibrary FromData(EyesLibraryData data, bool verbose = false)
		{
			if (data == null) return new EyesLibrary();

			var recipes = new List<EyesRecipe>(data.recipes?.Length ?? 0);
			if (data.recipes != null)
			{
				for (int i = 0; i < data.recipes.Length; i++)
				{
					var recipe = data.recipes[i];
					if (recipe == null || string.IsNullOrEmpty(recipe.name))
					{
						if (verbose)
							UnityEngine.Debug.LogWarning("EyesLibrary: recipe at index " + i +
								" has no name in library '" + data.libraryId + "', skipping.");
						continue;
					}
					StampEyesDeclarations(recipe);
					recipes.Add(recipe);
				}
			}

			var defaults = LibraryDefaults.FromRaw(data.defaults,
				DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock);

			return new EyesLibrary(recipes, data.libraryId, defaults);
		}










		public override bool TryGetShowsPreviewBar(string name, out bool showsPreviewBar)
		{
			if (TryGetRecipe(name, out var recipe))
			{
				showsPreviewBar = recipe.showsPreviewBar;
				return true;
			}
			showsPreviewBar = false;
			return false;
		}





		private static void StampEyesDeclarations(EyesRecipe recipe)
		{
			recipe.lockedComponents = LibraryComponentView.ResolveLockedComponents(
				recipe.components, SeedComponentsFor(recipe.name));

			recipe.imageRoles = Array.Empty<string>();
			if (_seeds.TryGetValue(recipe.name, out var seed))
			{
				recipe.isDriven = seed.IsDriven;
				recipe.canonicalLabels = seed.CanonicalLabels;
			}
			else
			{
				recipe.isDriven = true;
				recipe.canonicalLabels = Array.Empty<string>();
			}
		}

		private static IReadOnlyList<LibraryComponentView> SeedComponentsFor(string recipeName)
			=> _seeds.TryGetValue(recipeName, out var seed)
				? seed.Components
				: Array.Empty<LibraryComponentView>();




		private static Dictionary<string, RecipeSeed> BuildSeeds()
		{
			var noComponents = Array.Empty<LibraryComponentView>();

			return new Dictionary<string, RecipeSeed>(StringComparer.Ordinal)
			{
				[RecipeBlink] = new RecipeSeed(true,
					new[] { "Close", "BlinkSquint", "BlinkCheekSquint" },
					new[]
					{
						new LibraryComponentView(ComponentLids, "Lids",
							"Eyelid close shapes. Bind the rig's primary blink shapes here. Fires " +
							"on the blink envelope."),
						new LibraryComponentView(ComponentSurroundingLids, "Lid Tightening",
							"The skin around the eye. Bind the shapes that tighten it beside and below the " +
							"lids. They move briefly with a blink, on their own timing."),
						new LibraryComponentView(ComponentCheek, "Cheek",
							"The cheek. Bind the shapes that raise it. It joins only the hardest blinks."),
					}),

				[RecipeSquint] = new RecipeSeed(true,
					new[] { "Squint" },
					noComponents),

				[RecipePupilDilation] = new RecipeSeed(true,
					new[] { "Dilate" },
					noComponents),

				[RecipePupilConstriction] = new RecipeSeed(true,
					new[] { "Constrict" },
					noComponents),

				[RecipeLookUp] = new RecipeSeed(true,
					new[] { "Widen", "GazeUp", "BrowInnerUp", "BrowOuterUp" },
					new[]
					{
						new LibraryComponentView(ComponentBrow, "Brow",
							"Brow co-activation on look-up. Routed to the brow channel so writes " +
							"compose with prosody. Per-side."),
						new LibraryComponentView(ComponentLidFollow, "Lids",
							"Eyelid shapes that trail behind the eye when looking up. Lagged signal, " +
							"no per-side split (lids respond bilaterally)."),
						new LibraryComponentView(ComponentGaze, "Eye Gaze",
							"Iris-look-up shapes that follow the eye direction instantly. Per-side: " +
							"each eye fires independently.", pinnedWeight: 1f),
					}),

				[RecipeLookDown] = new RecipeSeed(true,
					new[] { "LowerLidDown", "GazeDown" },
					new[]
					{
						new LibraryComponentView(ComponentLidFollow, "Lids",
							"Lower-lid shapes that follow the eye downward with a small delay."),
						new LibraryComponentView(ComponentGaze, "Eye Gaze",
							"Iris-look-down shapes. Per-side: each eye fires independently.", pinnedWeight: 1f),
					}),

				[RecipeLookIn] = new RecipeSeed(true,
					new[] { "GazeIn", "LookInLid", "LookInBrow" },
					new[]
					{
						new LibraryComponentView(ComponentBrow, "Brow",
							"Brow co-activation riding the lid reflex. Routed to the brow " +
							"channel so it composes with prosody. Per-side."),
						new LibraryComponentView(ComponentLidReflex, "Lids",
							"Reflexive eyelid response to hard yaw. Deadband below ~3°, " +
							"ramps through saturation. Per-side."),
						new LibraryComponentView(ComponentGaze, "Eye Gaze",
							"Iris-look-in shapes. Per-side, linear with yaw fraction.", pinnedWeight: 1f),
					}),

				[RecipeLookOut] = new RecipeSeed(true,
					new[] { "GazeOut", "LookOutLid", "LookOutBrow" },
					new[]
					{
						new LibraryComponentView(ComponentBrow, "Brow",
							"Brow co-activation riding the lid reflex. Routed to the brow " +
							"channel so it composes with prosody. Per-side."),
						new LibraryComponentView(ComponentLidReflex, "Lids",
							"Reflexive eyelid response to hard abducting yaw. Per-side."),
						new LibraryComponentView(ComponentGaze, "Eye Gaze",
							"Iris-look-out shapes. Per-side, linear with yaw fraction.", pinnedWeight: 1f),
					}),
			};
		}



		private readonly struct RecipeSeed
		{
			public readonly bool IsDriven;
			public readonly string[] CanonicalLabels;
			public readonly LibraryComponentView[] Components;

			public RecipeSeed(bool isDriven, string[] canonicalLabels,
				LibraryComponentView[] components)
			{
				IsDriven = isDriven;
				CanonicalLabels = canonicalLabels;
				Components = components;
			}
		}
	}
}
