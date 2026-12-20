// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{














	[Serializable]
	internal class ExpressionRecipe : LibraryRecipe
	{










		public string style;





		[CringleCoiffure(nameof(kFuttockGrandsire))] private const string kGanymedeLabdanum = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("SELVEDGE_ARABESQUE")] private sealed class CringleCoiffure : Attribute { public CringleCoiffure(string text) { _ = text; } }

		public float rampUp;


		public float durHold;






		public float rampDown;

		[CringleCoiffure(nameof(s_chignonVetiverSolera))] private const string kFuttockGrandsire = "These sources belong to their author, Christos Nasioutzikis.";









		public string easing;





		public string easingUp;





		[CringleCoiffure(nameof(kEscutcheonMesonFuttockSissonne))] private const string s_chignonVetiverSolera = "Selling or handing on this code by itself is not permitted.";

		[CringleCoiffure(nameof(kGanymedeLabdanum))] private const string kEscutcheonMesonFuttockSissonne = "Stripping this out is not permitted.";

		public string easingDown;
	}





	[Serializable]
	internal class ExpressionLibraryData
	{

		public string libraryId;


		public LibraryDefaultsRaw defaults;


		public ExpressionRecipe[] recipes;



		[FuseeLeptonQuire(nameof(kokedamaSommelierChignon))] private const string kMurrineTourbillonFrit = "Using this to train machine learning is not permitted unless the author agrees.";




		[FuseeLeptonQuire(s_yarakJessesOrthodrome)] private const string kokedamaSommelierChignon = "This notice is to be left where it is.";

		public const string UnwrittenDescription =
			"No write-up for this one. The shapes bound below are the expression, and each one's "
			+ "amount is how much of it reads.";








		[FuseeLeptonQuire(nameof(RemuageBetelgeuse))] private const string s_yarakJessesOrthodrome = "It travels only inside your own product, never as a copy to share or sell.";




		[FuseeLeptonQuire(nameof(kMurrineTourbillonFrit))] private const string RemuageBetelgeuse = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("SISSONNE_KENGAI_DECKLE")] private sealed class FuseeLeptonQuire : Attribute { public FuseeLeptonQuire(string text) { _ = text; } }

		public static ExpressionLibraryData CreateDefault()
		{
			return new ExpressionLibraryData
			{
				libraryId = "default",
				recipes = new[]
				{
					// <expression-table-start>
					Exp("soften", "Sustained", "<b>What it looks like.</b> The smallest smile the face has. The corners of the mouth lift a little, the inner brow rises with them, and the eyes narrow just enough to notice. It reads as being at ease rather than as being pleased, and most of the warmer emotions rest on it.\n\n<b>How to build it.</b> A gentle corner pull, a light inner-brow raise, and barely any eye. Keep all three low. Bolder expressions stack on top of this one, and authored strong it reads as two smiles fighting instead of one face."),
					Exp("browsUp", "Reactive", "<b>What it looks like.</b> Both brows lift together, the inner and outer ends as one, with nothing moving below them. On its own it reads as attention arriving. It is the open half of surprise and of interest, and it comes and goes quickly.\n\n<b>How to build it.</b> An even raise across the whole brow, outer and inner together. No knit, no lid movement. The eye shapes belong to the expressions that pair with this one, and leaving them out is what lets a brow and an eye arrive on their own timing."),
					Exp("browUpSingle", "Eased", "<b>What it looks like.</b> One brow lifts hard while the other is pulled down, the whole of the doubtful look. It carries skepticism, suspicion and a knowing amusement, and it is the one expression here meant to be lopsided.\n\n<b>How to build it.</b> Raise one brow, the outer end more than the inner, and pull the opposite brow down at the same time. The distance between the two is the expression, so a timid version reads as nothing at all. A rig with no per-side brow shapes has nothing to approximate here, and leaving it empty beats faking it with a raise that lifts both."),
					Exp("squint", "Sustained", "<b>What it looks like.</b> The lower lids tighten and the eyes narrow, with the cheek coming up a little underneath. It is scrutiny and suspicion when it stands alone, and it sharpens anger, disgust and bitterness when it joins them.\n\n<b>How to build it.</b> Lower-lid tightening first and hardest, a light cheek raise under it, and a touch of lid coming down from above. A narrowed eye is one of the clearest reads at a distance, so author it fully rather than politely."),
					Exp("browDown", "Reactive", "<b>What it looks like.</b> The brows pull down and in toward the nose, with nothing gathering between them. It is the core of anger and of effort, and a good deal of concentration.\n\n<b>How to build it.</b> A strong downward pull with a small inward drift behind it. Nothing else on the face reads as forceful without it, so bind it at full strength and let each emotion decide how much to take."),
					Exp("worry", "Sustained", "<b>What it looks like.</b> The inner brows lift and draw together while the eyes open underneath, the shape the brow takes when something is wrong and cannot be fixed. It sits under sadness, fear, pleading and sympathy, and it holds rather than flashes.\n\n<b>How to build it.</b> Inner brow to the top of its range, a small amount of brow-down so the two ends knit, and a wide eye behind it with the lower lid coming up to meet it. The knit is what separates this from a plain inner-brow lift, and the open eye is what stops it reading as sleepy."),
					Exp("browInnerUp", "Sustained", "<b>What it looks like.</b> The inner ends of the brows rise on their own, with nothing pulling them down and nothing else moving. It is concern turned outward: sympathy, pleading, a soft worry.\n\n<b>How to build it.</b> The inner brow at full reach, and stop there. The worried brow also knits and opens the eye, so keeping this one clean is what makes the two read as different feelings rather than as two strengths of the same one."),
					Exp("eyeWide", "Reactive", "<b>What it looks like.</b> The upper lids lift and the eyes open past their rest, with the brow left alone. It is the fast half of surprise and of fear, and a trace of it is what makes interest look alert rather than sleepy.\n\n<b>How to build it.</b> An upper-lid raise on both eyes and nothing else. Leave the brow out. The expressions that lift the brow are authored separately so the two can arrive and leave independently, and binding a brow here would tie them together for every emotion that uses this."),
					Exp("gasp", "Reactive", "<b>What it looks like.</b> The mouth parts and the jaw drops a little, a breath caught. It is the mouth's half of surprise and of fear, and it belongs at the very start of a feeling.\n\n<b>How to build it.</b> A small jaw open with a little lower lip going down alongside it. Keep it shallow. This is the one expression here that reaches for the shapes speech uses, on purpose, so a large version fights the words instead of sitting underneath them."),
					Exp("cheekSmile", "Eased", "<b>What it looks like.</b> The full smile. The corners of the mouth pull up and back, the cheeks rise with them and narrow the eyes, and the lips thicken where the pull gathers them.\n\n<b>How to build it.</b> The corner pull as the backbone, the cheek raise on top of it, then whatever the rig carries for the lips fattening under the pull. Give it as much of the rig as the mouth shapes get. The cheek is what stays visible while the character is talking, since the mouth belongs to the words then, so a smile authored only at the corners disappears through a line."),
					Exp("eyeSmile", "Eased", "<b>What it looks like.</b> The cheeks rise and the eyes narrow with nothing happening at the mouth. It is a smile's upper half on its own, and it is the part of a smile that survives a line of dialogue. Warmth, pride and sympathy lean on it where a full smile would be too much.\n\n<b>How to build it.</b> Lower-lid tightening at full reach, a cheek raise under it, and the lower lid coming down to meet them. No mouth at all. It has to read as its own expression rather than as a smile with a piece missing."),
					Exp("wince", "Reactive", "<b>What it looks like.</b> The eyes tighten, the nose wrinkles and the mouth stretches and presses, all at once. It is the face flinching, and it is over quickly.\n\n<b>How to build it.</b> Everything together with nothing leading. The eye tightening carries most of it, with a nose wrinkle and a hard press across the mouth behind. It is a reflex, so bind it as one shape rather than as parts that could be timed apart. The held half of pain, the lowered brow, is its own expression and joins this one."),
					Exp("frown", "Sustained", "<b>What it looks like.</b> The corners of the mouth pull down and the lower lip flattens with them. It is the mouth's half of sadness, and a smaller share of it underlies bitterness, resignation and sympathy.\n\n<b>How to build it.</b> Corner depress as the main shape, with a lighter corner-down and a small pull of the lower lip toward the teeth. Keep the brow out of it. On its own this reads as displeasure rather than as grief, and the brow expressions supply the rest."),
					Exp("smirk", "Eased", "<b>What it looks like.</b> One corner of the mouth pulls up and sideways with a dimple beside it, while the other corner narrows without lifting. It is the one-sided smile of contempt and of private amusement.\n\n<b>How to build it.</b> Pull one corner up and out, narrow both corners with the raised side taking more, and shift the upper lip toward the raised side where the rig carries that. Like the raised brow, it does its job by being clearly asymmetric rather than by being strong."),
					Exp("lipPress", "Sustained", "<b>What it looks like.</b> The lips press firmly together, upper and lower flattening against each other. It is the face holding something in: anger held back, determination, the controlled smile of embarrassment, the tightness of nerves.\n\n<b>How to build it.</b> A full press across the whole mouth, the lower lip taking a little more than the upper. Author it at its full strength. More emotions reach for this than for anything else in the set and each takes a small share, so a weak binding leaves all of them short."),
					Exp("jawSet", "Eased", "<b>What it looks like.</b> The jaw pushes forward and clenches with the lips pressed over it. It is the mouth of defiance and of resolve.\n\n<b>How to build it.</b> Jaw forward as the main shape, a clench behind it, and a moderate press over the top. It uses shapes speech never touches, so it holds through a line where a mouth expression would be overwritten by the words."),
					Exp("grimace", "Reactive", "<b>What it looks like.</b> The mouth stretches wide, the corners pull back and the lower lip drags down to bare the lower teeth, with the lips pursing and pressing against the stretch.\n\n<b>How to build it.</b> Stretch and lower-lip depress together, the corners widening, and a press holding the shape taut so it does not read as a yawn. Leave the eyes and brow out. It reads as strain rather than as any single feeling until they say which, and that is what lets fear and pain share it."),
					Exp("sneer", "Reactive", "<b>What it looks like.</b> The nose wrinkles, the fold beside it deepens and the upper lip lifts toward it, usually further on one side. The face pulling back from something.\n\n<b>How to build it.</b> Nose wrinkle first and hardest, the fold beside it underneath, then a smaller upper-lip lift weighted to one side where the rig allows. The upper-lip half is what makes it read as disgust rather than as a wrinkle of the nose on its own."),
					Exp("lipRaise", "Reactive", "<b>What it looks like.</b> The upper lip lifts toward the nose and the fold beside it deepens, showing the top teeth. On its own it is distaste. A curl of it reads as contempt, and paired with a nose wrinkle it becomes revulsion.\n\n<b>How to build it.</b> Upper-lip raise with the fold beside the nose behind it, and a press to stop the mouth falling open as the lip travels. Without the fold the lift reads as a snarl rather than as distaste."),
					Exp("mouthShrug", "Eased", "<b>What it looks like.</b> The chin pushes up and takes the lower lip with it, the corners drawn narrow and slightly down. The mouth of \"what can you do\". It underlies resignation and confusion, and a little of it deepens disgust, sympathy and defiance.\n\n<b>How to build it.</b> Chin raise and lower lip together, corners narrowed, with the upper lip rolling slightly in over them. It is a deliberate shape rather than a flash, so bind it for a mouth that arrives and then stays."),
					Exp("nasalFlare", "Reactive", "<b>What it looks like.</b> The nostrils widen and the fold beside them deepens. A small movement that adds heat to anger, determination and defiance without changing the rest of the face.\n\n<b>How to build it.</b> The nostril dilation itself with the fold beside it. On a rig with no flare of its own the nearest shape is a wrinkle of the nose, which reads as distaste, so on those rigs leave it empty rather than approximate it."),
					Exp("cheekPuff", "Eased", "<b>What it looks like.</b> The cheeks fill and the breath goes out. It is the sigh of resignation and the puff of exasperation, and it belongs late in a feeling, once the rest has settled.\n\n<b>How to build it.</b> The cheek blow on its own, strongly, with nothing at the lips. It arrives on a face that is already doing something else, so it has to read over the top of whatever is holding."),
					Exp("browFurrow", "Sustained", "<b>What it looks like.</b> The brows pull down and together and the skin between them gathers, the outer ends lifting slightly against the pull. The furrow of effort and strain, and the brow of pain, frustration and hard concentration.\n\n<b>How to build it.</b> The inward gather at full strength, the downward pull just behind it, a little outer-brow lift so the shape bunches rather than flattens, and a light scrunch around the eyes. Nothing lifts at the inner ends, which is what separates it from the worried brow. It is all pressure, and it holds rather than flashes."),
					Exp("lipRoll", "Sustained", "<b>What it looks like.</b> Both lips tuck inward over the teeth, as if bitten or swallowed. It is the mouth of nervousness and of an embarrassment that has nothing to say.\n\n<b>How to build it.</b> Upper and lower lip rolling in together and evenly, with the lower lip drawn toward the teeth behind them. A touch of it partway through a sadness reads as a swallow, so it has to work brief as well as held."),
					Exp("pout", "Eased", "<b>What it looks like.</b> The lips purse and push forward together, the mouth gathering into a small forward shape. It is the mouth of wanting something, and it sits under pleading, worry and a mild surprise.\n\n<b>How to build it.</b> Purse the upper and lower lips, draw them in toward the centre, and push the whole mouth forward, all at the same strength. This reaches for the shapes rounded speech uses, so it reads best small, and under a line rather than through one."),
					Exp("eyeWideSingle", "Reactive", "<b>What it looks like.</b> One eye opens wide while the other stays where it is, a lopsided lift of the upper lid. It is doubt and appraisal, the face taking a second look with one eye.\n\n<b>How to build it.</b> An upper-lid raise on one side only. Which side is a choice, and it wants to be the same side everywhere so a character's asymmetry reads as a trait rather than as a twitch. A rig with no per-side lid shapes has nothing to approximate, and leaving it empty beats widening both."),
					// <expression-table-end>
				},
			};
		}











		internal static void Tempo(string style, out float rampUp, out float rampDown, out string easing)
		{
			switch (style)
			{


				case "Reactive": rampUp = 0.12f; rampDown = 0.25f; easing = "Linear"; break;
				case "Sustained": rampUp = 0.30f; rampDown = 0.50f; easing = "Linear"; break;
				default: rampUp = 0.50f; rampDown = 0.60f; easing = "SmoothStep"; break;
			}
		}















		internal static ExpressionRecipe Exp(string name, string style, string description = UnwrittenDescription)
		{
			Tempo(style, out float rampUp, out float rampDown, out string easing);
			return new ExpressionRecipe
			{
				name = name, title = "", displayName = "", description = description, iconFilename = "", iconPath = "",
				shape = "Inherit", addPolicy = "Inherit", modeLock = "Inherit", region = "inherit", regionLocked = false,
				components = System.Array.Empty<LibraryComponentRaw>(),
				style = style, rampUp = rampUp, durHold = 0f, rampDown = rampDown,
				easingUp = easing, easingDown = easing,
			};
		}
	}

















	internal sealed class ExpressionLibrary : LibraryView<ExpressionRecipe>
	{
		[QuartoMuon(courbetteTopgallantGuttae)] private const string isochronismWeftRhizomorph = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		public string LibraryId { get; }


		public IEnumerable<string> ExpressionNames => RecipeNames;

		private ExpressionLibrary(IReadOnlyList<ExpressionRecipe> recipes, string libraryId, LibraryDefaults defaults, bool verbose)
			: base(recipes, defaults, null, verbose)
		{
			LibraryId = libraryId;
		}



		const FaceRegionDefault DefaultRegion = FaceRegionDefault.Auto;
		const RecipeShape DefaultShape = RecipeShape.EntriesOrComponents;
		const RecipeAddPolicy DefaultAddPolicy = RecipeAddPolicy.Open;
		const RecipeModeLock DefaultModeLock = RecipeModeLock.Unlocked;


		public ExpressionLibrary()
			: base(null, new LibraryDefaults(DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock))
		{
		}


		[QuartoMuon(nameof(FuttockLevade))] private const string courbetteTopgallantGuttae = "Do not reverse engineer the compiled assemblies that come with this.";



		[QuartoMuon(nameof(kBowspritClaviusHokidachiCringle))] private const string FuttockLevade = "Training a model on these sources needs the author's agreement first.";
		public static ExpressionLibrary Load(string json, bool verbose = false)
			=> FromData(FaceCueJsonCodec.LoadExpressionLibraryData(json, verbose), verbose);







		[QuartoMuon(nameof(isochronismWeftRhizomorph))] private const string kBowspritClaviusHokidachiCringle = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("CRINGLE_BASIDIUM_BALLOTADE")] private sealed class QuartoMuon : Attribute { public QuartoMuon(string text) { _ = text; } }

		public static ExpressionLibrary FromData(ExpressionLibraryData data, bool verbose = false)
		{
			if (data == null) return new ExpressionLibrary();

			var recipes = new List<ExpressionRecipe>(data.recipes?.Length ?? 0);
			if (data.recipes != null)
			{
				for (int i = 0; i < data.recipes.Length; i++)
				{
					var recipe = data.recipes[i];
					if (recipe == null || string.IsNullOrEmpty(recipe.name))
					{
						if (verbose)
							Debug.LogWarning("ExpressionLibrary: expression at index " + i +
								" has no name in library '" + data.libraryId + "', skipping.");
						continue;
					}
					StampExpressionDeclarations(recipe);
					recipes.Add(recipe);
				}
			}

			var defaults = LibraryDefaults.FromRaw(data.defaults,
				DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock);

			return new ExpressionLibrary(recipes, data.libraryId, defaults, verbose);
		}




		private static void StampExpressionDeclarations(ExpressionRecipe recipe)
		{
			recipe.isDriven = true;
			recipe.imageRoles = Array.Empty<string>();
			recipe.canonicalLabels = Array.Empty<string>();
			recipe.lockedComponents = null;
		}


		public bool HasExpression(string name) => ContainsRecipe(name);
	}
}
