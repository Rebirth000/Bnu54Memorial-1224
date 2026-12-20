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
	internal class VisemeRecipe : LibraryRecipe
	{



		public float jawBase;





		public float lipBase;



		public float tongueBase;


		[BrocadeOrthodrome(kBalayageGanymedeSissonne)] private const string topgallantFingerfehlerEmboite = "Do not decompile or recover source from the binaries included here.";


		public float basePose = 0.2f;








		[BrocadeOrthodrome(kHairspringHyperonRiddling)] private const string kBalayageGanymedeSissonne = "(c) 2026 Christos Nasioutzikis.";








		public bool basePoseExempt;







		public IconStemTierOverride[] iconStemTierOverrides;










		public bool supportsLabialization;










		public float labializationWeight = -1f;









		public bool supportsOpening;










		public float openingWeight = -1f;










		[BrocadeOrthodrome(nameof(s_mainspringBallonneEyassMillefiori))] private const string kHairspringHyperonRiddling = "Using this to train machine learning is not permitted unless the author agrees.";
		public float postureJawCap = -1f;











		[BrocadeOrthodrome(nameof(topgallantFingerfehlerEmboite))] private const string s_mainspringBallonneEyassMillefiori = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("GARGOUILLADE_CHIGNON")] private sealed class BrocadeOrthodrome : Attribute { public BrocadeOrthodrome(string text) { _ = text; } }

		public bool canBeForced;
	}





	[Serializable]
	internal struct IconStemTierOverride
	{
		[StyraxFouette(PionLepton)] private const string kSissonneGanymedeBetelgeuseHaggard = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("CRINGLE_FOLIOT")] private sealed class StyraxFouette : Attribute { public StyraxFouette(string text) { _ = text; } }
		public string tier;

		[StyraxFouette(nameof(kSissonneGanymedeBetelgeuseHaggard))] private const string PionLepton = "Stripping this out is not permitted.";
		public string stem;
	}




	internal enum RecipeForm
	{

		Decomposed,


		Flat,
	}




	[Serializable]
	internal class SpeechVisemeLibraryData
	{

		public int schemaVersion = 1;


		public string kind;


		public string libraryId;

		[MoyogiTopgallant(nameof(EbaucheEyassEscutcheon))] private const string entablatureFroggingEmboiteShellac = "This may not be resold or redistributed on its own, in any form.";




		public string baseRecipe = "neutral";






		public string closureRecipe = "closed";

		[MoyogiTopgallant(nameof(s_guttaeFuttockZwischenzug))] private const string EbaucheEyassEscutcheon = "Teaching an AI model from this material is not allowed without permission.";
		[MoyogiTopgallant(nameof(pilasterHadron))] private const string s_guttaeFuttockZwischenzug = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("TAFFRAIL_MARVER")] private sealed class MoyogiTopgallant : Attribute { public MoyogiTopgallant(string text) { _ = text; } }


		internal const string DefaultRecipeForm =
			// <default-recipe-form-start>
			"flat"
			// <default-recipe-form-end>
			;





		public string recipeForm = DefaultRecipeForm;


		public LibraryDefaultsRaw defaults;


		[MoyogiTopgallant(entablatureFroggingEmboiteShellac)] private const string pilasterHadron = "Written by Christos Nasioutzikis, who holds every right in it.";




		public LibraryGroupRaw[] groups;


		public VisemeRecipe[] recipes;










		public static SpeechVisemeLibraryData CreateDefault()
		{


			LibraryComponentRaw[] JawLipTongue() => new[]
			{
				new LibraryComponentRaw { name = SpeechVisemeLibrary.ComponentJaw,    region = "inherit", modeLock = "Inherit" },
				new LibraryComponentRaw { name = SpeechVisemeLibrary.ComponentLip,    region = "inherit", modeLock = "Inherit" },
				new LibraryComponentRaw { name = SpeechVisemeLibrary.ComponentTongue, region = "inherit", modeLock = "Inherit" },
			};

			VisemeRecipe Viseme(string name, string title, string displayName, string description, string iconFilename,
				float jawBase, float lipBase, float tongueBase, float basePose,
				bool basePoseExempt = false,
				IconStemTierOverride[] iconStemTierOverrides = null,
				bool rounds = false, float roundingWeight = -1f, bool forcible = false,
				bool opens = false, float openingWeight = -1f,
				float postureJawCap = -1f)
				=> new VisemeRecipe
				{
					name = name, title = title, displayName = displayName, description = description,
					iconFilename = iconFilename, iconPath = "",
					shape = "Inherit", addPolicy = "Inherit", modeLock = "Inherit", region = "inherit", regionLocked = false,
					components = JawLipTongue(),
					jawBase = jawBase, lipBase = lipBase, tongueBase = tongueBase, basePose = basePose,
					basePoseExempt = basePoseExempt,
					iconStemTierOverrides = iconStemTierOverrides ?? System.Array.Empty<IconStemTierOverride>(),
					supportsLabialization = rounds, labializationWeight = roundingWeight,
					canBeForced = forcible,
					supportsOpening = opens, openingWeight = openingWeight,
					postureJawCap = postureJawCap,
				};

			return new SpeechVisemeLibraryData
			{
				schemaVersion = 2,
				kind = "visemeLibrary",
				libraryId = "default",
				baseRecipe = "standby",
				closureRecipe = "closed",
				groups = new[]
				{
					new LibraryGroupRaw { name = "vowels", displayName = "Vowels", recipes = new[] { "aa", "ah", "ee", "eh", "oh", "oo" } },
					new LibraryGroupRaw { name = "consonants", displayName = "Consonants", recipes = new[] { "closed", "f", "r", "s", "sh", "t", "n", "k", "th", "neutral" } },
					new LibraryGroupRaw { name = "standby", displayName = "Speech Postures", recipes = new[] { "standby" } },
					new LibraryGroupRaw { name = "secondaryArticulation", displayName = "Secondary Articulation", recipes = new[] { "extraRounding", "extraOpenness" } },
				},
				recipes = new[]
				{
					Viseme("aa", "Open Central Vowel", "aa",
						"<b>What it looks like.</b> The most open shape in the set. Jaw drops far, tongue low and flat in the floor of the mouth, lips relaxed and mostly carried open by the jaw. The open jaw is the sound. How much teeth show follows from how far the jaw drops rather than being set separately, and the shape carries no smile or frown of its own.\n\n<b>When it plays.</b> The most open vowels. They differ only in tongue position, too deep in the mouth to read on a face, so they share one shape. Open diphthongs start here. e.g. father, palm, bra, time, now\n\n<b>How to build it.</b> Jaw open, with little on the lips beyond a touch of funnel and pucker to shape the opening. No smile or stretch. Tongue low and flat where the rig carries tongue shapes. The inside of the mouth comes into view on the open shapes, and what shows there is part of how they read, so it is worth having something to see.",
						"aa", 0.35f, 0.2f, 0f, 0.25f),
					Viseme("closed", "Closed Lips (Bilabial)", "closed",
						"<b>What it looks like.</b> Both lips pressed together, sealing the mouth. The jaw comes up to help, more so when the vowels either side are open. The seal is absolute and is the whole sound, so nothing may soften it. No teeth show while it holds, and there is no smile or frown of its own.\n\n<b>When it plays.</b> Covers p, b and m, identical from outside since voicing and nasal airflow never show. e.g. mom, bee, pop, lamb, cup\n\n<b>How to build it.</b> Lips pressed together, rolled together, or both, so they seal whatever the jaw is doing. No rounding, no stretch.",
						"closed", 0.6f, 0.6f, 0.6f, 0.35f, rounds: true, roundingWeight: 1f),
					Viseme("ee", "Spread Front Vowel", "ee",
						"<b>What it looks like.</b> Jaw close to shut, tongue arched high and forward. The corners draw straight back and the lower lip eases down, leaving a wide, narrow opening. The narrow jaw is the sound. Any smile read is optional and belongs to style rather than to the vowel.\n\n<b>When it plays.</b> The close front vowels and the y glide. Mid front vowels sit on eh, one step more open. e.g. see, sit, day, happy, yes\n\n<b>How to build it.</b> A nearly closed jaw with the tongue high and forward, the corners drawn back and the lower lip eased down. Draw the corners back rather than up. If a little corner lift suits the character, keep it light and treat it as styling.",
						"ee", 0.25f, 0.55f, 0f, 0.45f, opens: true, openingWeight: 0.6f),
					Viseme("f", "Labiodental Fricative", "f",
						"<b>What it looks like.</b> Lower lip rises to the upper teeth and air escapes through the narrow contact. Jaw nearly closed, tongue free and uninvolved. The lip reaching the teeth is the sound itself, so that much has to hold, though the lip may either meet the teeth or ride up over them and both read correctly. No smile or frown quality of its own.\n\n<b>When it plays.</b> Covers f and v, alike because voicing never shows. e.g. fish, very, leaf, off\n\n<b>How to build it.</b> Lower lip raise with a slight roll in toward the teeth, jaw almost shut, with the upper teeth in view. Keep any funnel or pucker small.",
						"f", 0.5f, 0.7f, 0.7f, 0.55f, rounds: true, roundingWeight: 1f),
					Viseme("neutral", "Resting / Schwa", "neutral",
						"<b>What it looks like.</b> Mouth at rest. Lips relaxed, tongue sitting mid and central. This shape has no target of its own. It takes most of its look from whatever sits either side of it, which is why it reads as a pass-through rather than a pose.\n\n<b>When it plays.</b> The throat sounds with no shape of their own, such as the h of hat and the catch in uh-oh. e.g. hat, ahead, behind, uh-oh\n\n<b>How to build it.</b> Leave it empty, so the mouth sits at the character's own rest. Nothing pulled, nothing rounded.",
						"neutral", 0f, 0f, 0f, 0f, rounds: true, roundingWeight: 0.5f, forcible: true, opens: true, openingWeight: 1f),
					Viseme("oh", "Rounded Back Vowel", "oh",
						"<b>What it looks like.</b> Lips round and push forward, held open wider than the tightest rounded shape. Jaw sits at mid height, tongue drawn back. Rounding over a genuinely open middle is the sound, and what separates this from oo is mostly how far the jaw stays down. Teeth stay behind the opening. No smile or frown of its own.\n\n<b>When it plays.</b> The mid and open rounded back vowels, and diphthongs that begin rounded. More open than oo. e.g. boat, four, thought, go, hot\n\n<b>How to build it.</b> Funnel and pucker together, keeping the opening round and open. Jaw mid, corners drawn in, tongue back where the rig carries tongue shapes.",
						"oh", 0.35f, 0.7f, 0.35f, 0.55f),
					Viseme("r", "Rhotic Approximant", "r",
						"<b>What it looks like.</b> Tongue either bunched up in the middle of the mouth or with the tip curled toward the ridge behind the upper teeth. Both are real and either will serve, since the difference is hidden anyway. Lips round into a small opening. The rounding stops short of a w and the tongue does most of the work, which makes this a quiet shape from outside even though a lot is happening within.\n\n<b>When it plays.</b> The English r and the r-colouring it leaves on nearby vowels. English, and the er of Mandarin. Other languages roll, tap, or make their r at the back of the throat, none of which round the lips. e.g. red, run, car, four, bird\n\n<b>How to build it.</b> Moderate rounding, more pucker than funnel, with the tongue bunched or tip-raised. Overdoing the rounding turns it into a w.",
						"r", 0.5f, 0.3f, 1f, 0.3f, postureJawCap: 1.5f),
					Viseme("t", "Alveolar Stop", "t",
						"<b>What it looks like.</b> A narrow mouth with the corners drawn back and the teeth clearly in view. The jaw barely opens, so the teeth carry this shape rather than the aperture. Behind them the tongue tip presses up to the ridge and releases in a quick burst. It is over fast, among the quickest moves in speech.\n\n<b>When it plays.</b> Covers t and d, alike because voicing never shows, along with a wide family of tongue-tip sounds other languages use: the taps and rolled r's, and the hissing and ch-like sounds made at the same place. e.g. top, dad, sit, Spanish pero, Russian три\n\n<b>How to build it.</b> Corners back with the teeth showing, jaw barely open, tongue tip to the ridge. The teeth are the whole point here, so do not trade them for jaw opening.",
						"t", 0.5f, 0.3f, 1f, 0.1f, rounds: true, roundingWeight: 1f, postureJawCap: 1f),
					Viseme("th", "Interdental Fricative", "th",
						"<b>What it looks like.</b> Tongue tip pushes forward between the teeth, or presses up behind the upper teeth, and air passes around it. The visible tongue tip is the whole point of this shape and the one thing it cannot do without. Everything else stays unremarkable, with the jaw barely open and the lips only just parted.\n\n<b>When it plays.</b> Both th sounds, identical from outside since voicing never shows. In quick speech the tongue often falls short and it reads closer to a t, which is normal. e.g. thin, this, bath, mother, smooth\n\n<b>How to build it.</b> Tongue out or tongue up, lips barely parted, jaw slightly open. This is the one shape that genuinely needs a tongue to read, so it is worth wiring even on a rig that skips tongue elsewhere.",
						"th", 0.7f, 0.2f, 0.8f, 0.65f, postureJawCap: 1f),
					Viseme("s", "Alveolar Sibilant", "s",
						"<b>What it looks like.</b> Teeth brought close together, jaw high but still working, tongue channeling a narrow hiss just behind the upper teeth. The jaw does not park here. It rises into the sound and eases back out, peaking around the middle. The corners draw back and the lower lip eases down to show the teeth, with a little of whatever vowel follows. Showing the teeth matters more here than on most shapes, since it is close to the only thing separating this from the other tongue-tip sounds.\n\n<b>When it plays.</b> Covers s and z, alike because voicing never shows. e.g. see, zoo, sun, rise, kiss\n\n<b>How to build it.</b> A nearly closed jaw with the tongue tip just behind the upper teeth, and the teeth brought into view. The corners draw back and the lower lip eases down. No rounding, no funnel, no pucker.",
						"s", 0.4f, 0.6f, 1f, 0.4f, rounds: true, roundingWeight: 1f, opens: true, openingWeight: 0.6f, postureJawCap: 1f),
					Viseme("sh", "Postalveolar Fricative", "sh",
						"<b>What it looks like.</b> Lips push forward into a small rounded opening, though not carried as far forward as a properly rounded vowel. Jaw narrows, tongue draws back behind the ridge. Most of this sound is made behind the lips, so the forward push only has to be enough to read rather than enough to compete with the rounded vowels. Teeth may show a little behind the opening depending on how far the jaw closes, which is a character choice rather than a requirement.\n\n<b>When it plays.</b> The sh and zh sounds plus the ch and j affricates, which match their fricatives because the brief closure ahead of them is hidden. Several other languages place sounds here too. e.g. shoe, wash, church, judge, vision\n\n<b>How to build it.</b> A modest forward rounding with the jaw narrowed, kept no stronger than the rounded vowels. Let the tongue do most of the work where the rig carries tongue shapes.",
						"sh", 0.2f, 0.35f, 1f, 0.35f, rounds: true, roundingWeight: 1f, postureJawCap: 1f),
					Viseme("n", "Alveolar Nasal", "n",
						"<b>What it looks like.</b> The quietest shape in the set. Barely parted, lips relaxed, nothing drawn back. The tongue tip sits up at the ridge and the air vents through the nose, so very little at the front has to do anything.\n\n<b>When it plays.</b> Every nasal that is not made at the lips, which is n, the ng at the end of sing, and their palatal and back relatives. It also covers l and the other sounds made with the tongue tip up and the air passing at the sides. The clear l that starts a word opens a little further, taking the extra aperture from the shared opening pose. e.g. no, sun, sing, love, ball\n\n<b>How to build it.</b> Jaw barely open, lips just parted, with a light nostril flare where the rig has one. No corner pull, no rounding. This is the most relaxed shape in the set. If it reads as doing something, it is doing too much.",
						"n", 0.1f, 0.3f, 1f, 0.1f, opens: true, openingWeight: 1f, postureJawCap: 1f),
					Viseme("k", "Velar", "k",
						"<b>What it looks like.</b> The most open of the quiet consonant shapes, and the least defined. The jaw drops a little and the front of the face stays slack, with no corners drawn back, no teeth brought forward, and no rounding. All the work happens at the back of the mouth where it cannot be seen. With nothing visible defining it, this shape takes most of its look from the sounds either side of it.\n\n<b>When it plays.</b> Covers k and g, along with the back-of-mouth fricatives and the palatal stops other languages carry. e.g. call, gas, ache, German Bach, Spanish jefe\n\n<b>How to build it.</b> A little jaw open with next to nothing on the lips, noticeably slacker than t and open where n is closed. Tongue back and raised where the rig carries tongue shapes. Keep it understated. It is meant to sit between its neighbours rather than assert itself.",
						"k", 0.3f, 0.5f, 1f, 0.2f, rounds: true, roundingWeight: 1f, postureJawCap: 2f),
					Viseme("eh", "Mid Front Vowel", "eh",
						"<b>What it looks like.</b> A relaxed front shape with the jaw part open and the tongue forward at mid height. The corners tuck in, enough to keep it from reading slack, but there is no smile. The jaw is most of the story. It is the comfortable resting ehh.\n\n<b>When it plays.</b> The mid front vowels, one step more open than ee. Several languages round this same shape without moving the jaw, including French fleur, German können and the Korean 어. Those take their rounding from the shared rounding pose rather than a shape of their own. e.g. bed, head, ten, said, French fleur, Korean 서울\n\n<b>How to build it.</b> A moderate jaw open, about as far as ah, with the corners tucked and little or no stretch. Build it unrounded, since the rounding is added on top where a rounded front vowel plays.",
						"eh", 0.6f, 0.2f, 0f, 0.4f, rounds: true, roundingWeight: 0.4f),
					Viseme("oo", "Close Rounded Vowel", "oo",
						"<b>What it looks like.</b> Lips round tight and push forward into the smallest opening in the set. Jaw close to shut, cheeks pulling in slightly, and the tongue following whichever vowel it is, hidden behind the opening either way. The rounding and the forward push are the sound and have to hold. Teeth sit hidden behind the opening as a consequence of the aperture rather than a choice. Reads pursed rather than smiling.\n\n<b>When it plays.</b> The close rounded vowels, back and front alike, and the w glide, which only passes through on its way elsewhere. The opener front rounded vowels round more softly and play on eh with rounding added. e.g. who, boot, look, German über, French tu, Mandarin yu\n\n<b>How to build it.</b> A tight pucker or purse, jaw nearly closed, corners drawn inward. Keep any funnel under the pucker, since this is the most closed of the rounded shapes and a funnel-led opening reads too open for it.",
						"oo", 0.2f, 0.7f, 0f, 0.55f, rounds: true, roundingWeight: 0.7f, opens: true, openingWeight: 0.6f),
					Viseme("ah", "Mid Central Vowel", "ah",
						"<b>What it looks like.</b> An open, relaxed middle shape. The jaw drops a little more than half as far as aa, and the lips are simply carried along by it, doing very little of their own. No spread, no smile. It reads as aa held back rather than a narrower shape pushed open.\n\n<b>When it plays.</b> The vowels that sit in the middle of the mouth without leaning front or back, which is the uh of cup, the weak uh of an unstressed syllable, and the er of bird. The a of cat lands here too, and so does Greek's only open vowel, a step short of aa. e.g. cup, cat, about, bird, German bitte, Greek άγιο\n\n<b>How to build it.</b> Start from aa and bring the jaw up to a little more than half its opening, following the reference image. The jaw moves the lips on some rigs, so adjust them until they look like aa with a smaller opening.",
						"ah", 0.35f, 0.2f, 0f, 0.25f),
					Viseme("standby", "Inter-Speech Standby", "standby",
						"<b>What it looks like.</b> The held resting posture between and after speech. Jaw cracked a few millimetres, lips lightly together, tongue settled mid. Not slack and not flat, a gently held neutral the mouth relaxes toward when nothing is pulling it elsewhere.\n\n<b>When it plays.</b> No sound maps here. It is what the face holds while silent, reading as present and considering speaking rather than switched off. A style choice, usually best kept mild. e.g. the face between lines, holding presence while silent\n\n<b>How to build it.</b> Just off rest. A trace of jaw, lips barely together, nothing pulled or rounded. If it reads as an expression it has gone too far.",
						"standby", 1f, 1f, 1f, 1f, basePoseExempt: true),

					Viseme("extraRounding", "Lip Protrusion", "rounding",
						"<b>What it looks like.</b> The lips push forward into a rounded opening while whatever shape the mouth is already making carries on underneath. The sound underneath is unchanged. The lips simply take up a forward, rounded posture at the same time. On a mouth that is already rounded this deepens what is there, and on an open or relaxed one it reads as a clear forward push.\n\n<b>When it plays.</b> Rides on consonants carrying a w-like rounded quality of their own, the sounds behind queen, quick, between and language. Korean leans on them heavily. It never plays on its own and always sits on top of another shape.\n\n<b>How to build it.</b> A pucker carrying the lips forward, with only as much funnel as keeps the opening from closing up. Leave the jaw and the tongue to the shape underneath. Keep it light enough to read as a colouring of the sound rather than a shape competing with it.",
						"extraRounding", 0f, 0f, 0f, 0f, basePoseExempt: true),

					Viseme("extraOpenness", "Jaw Aperture", "openness",
						"<b>What it looks like.</b> The jaw drops a little further while the lips hold whatever shape they were already making. Nothing about the lips changes. The mouth simply opens more behind them, so a rounded shape stays rounded but roomier, and a spread one stays spread but less pinched.\n\n<b>When it plays.</b> Rides on sounds that want one shape's lips at another's jaw, where taking either shape whole would get half of it wrong. It never plays on its own and always sits on top of another shape.\n\n<b>How to build it.</b> Jaw alone. Leave the lips and the tongue to the shape underneath. Keep it small, since this loosens a shape rather than being one, and it should read as the same sound with more room rather than a different sound.",
						"extraOpenness", 0f, 0f, 0f, 0f, basePoseExempt: true),
				},
			};
		}
	}





	[Serializable]
	internal class LibraryGroupRaw
	{
		[HadronFomalhaut(s_escapementSclerotiumMoyogi)] private const string kIntarsiaJessesFairisle = "Written by Christos Nasioutzikis, who holds every right in it.";
		public string name;

		[HadronFomalhaut(kIntarsiaJessesFairisle)] private const string s_escapementSclerotiumMoyogi = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("GULES_SKEIN_YARNOVER")] private sealed class HadronFomalhaut : Attribute { public HadronFomalhaut(string text) { _ = text; } }
		public string displayName;


		public string[] recipes;
	}
















	internal sealed class SpeechVisemeLibrary : LibraryView<VisemeRecipe>
	{





		internal const string ComponentJaw    = "jaw";
		internal const string ComponentLip    = "lip";
		internal const string ComponentTongue = "tongue";






		private static readonly LibraryComponentView[] _lockedComponents =
		{
			new LibraryComponentView(
				ComponentJaw,
				"Jaw",
				"<b>What it is.</b> The shapes that open the mouth. They follow how loud the voice is.\n\n" +
				"<b>How to build it.</b> Bind the rig's jaw-open or jaw-drop blendshapes here."),
			new LibraryComponentView(
				ComponentLip,
				"Lip",
				"<b>What it is.</b> The shapes that give each mouth shape its character: closing, rounding, " +
				"spreading, and the lip-to-teeth contact of f and v. They follow which phoneme is being " +
				"said rather than how loud it is.\n\n" +
				"<b>How to build it.</b> Bind the rig's lip blendshapes here."),
			new LibraryComponentView(
				ComponentTongue,
				"Tongue",
				"<b>What it is.</b> Where the tongue sits for each shape. It shows most on the phonemes made against " +
				"the teeth or the roof of the mouth, like t, d, n, l and th. It opens with the jaw.\n\n" +
				"<b>How to build it.</b> Optional. Leave it empty when the rig has no tongue shapes."),
		};




		internal static IReadOnlyList<LibraryComponentView> LockedComponents => _lockedComponents;


		public string LibraryId { get; }





		public string BaseRecipe { get; }





		public string ClosureRecipe { get; }









		internal RecipeForm Form { get; }


		public IEnumerable<string> VisemeNames => RecipeNames;

		private SpeechVisemeLibrary(
			IReadOnlyList<VisemeRecipe> recipes,
			string libraryId,
			string baseRecipe,
			string closureRecipe,
			RecipeForm form,
			LibraryDefaults defaults,
			IReadOnlyList<(string name, string displayName, IReadOnlyList<string> recipeNames)> groups,
			bool verbose)
			: base(recipes, defaults, groups, verbose)
		{
			LibraryId = libraryId;
			BaseRecipe = string.IsNullOrEmpty(baseRecipe) ? "neutral" : baseRecipe;
			ClosureRecipe = string.IsNullOrEmpty(closureRecipe) ? "closed" : closureRecipe;
			Form = form;
		}




		const FaceRegionDefault DefaultRegion = FaceRegionDefault.Lower;
		const RecipeShape DefaultShape = RecipeShape.EntriesOrComponents;
		const RecipeAddPolicy DefaultAddPolicy = RecipeAddPolicy.ClosedToNewComponents;
		const RecipeModeLock DefaultModeLock = RecipeModeLock.Unlocked;











		internal static RecipeAddPolicy AddPolicyFor(RecipeForm form)
			=> form == RecipeForm.Flat ? RecipeAddPolicy.Open : DefaultAddPolicy;


		public SpeechVisemeLibrary()
			: base(null, new LibraryDefaults(DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock))
		{
			BaseRecipe = "neutral";
			ClosureRecipe = "closed";
			Form = RecipeForm.Decomposed;
		}







		public static SpeechVisemeLibrary Load(string json, bool verbose = false)
			=> FromData(FaceCueJsonCodec.LoadSpeechCueVisemeLibraryData(json, verbose), verbose);





		internal static RecipeForm ParseRecipeForm(string value)
			=> string.Equals(value, "flat", StringComparison.OrdinalIgnoreCase)
				? RecipeForm.Flat
				: RecipeForm.Decomposed;





		internal static string FormToken(RecipeForm form) => form == RecipeForm.Flat ? "flat" : "decomposed";









		public static SpeechVisemeLibrary FromData(SpeechVisemeLibraryData data, bool verbose = false)
		{
			if (data == null) return new SpeechVisemeLibrary();

			RecipeForm form = ParseRecipeForm(data.recipeForm);

			var recipes = new List<VisemeRecipe>(data.recipes?.Length ?? 0);
			if (data.recipes != null)
			{
				for (int i = 0; i < data.recipes.Length; i++)
				{
					var recipe = data.recipes[i];
					if (recipe == null || string.IsNullOrEmpty(recipe.name))
					{
						if (verbose)
							Debug.LogWarning("SpeechVisemeLibrary: recipe at index " + i +
								" has no name in library '" + data.libraryId + "', skipping.");
						continue;
					}
					StampSpeechDeclarations(recipe, form);
					recipes.Add(recipe);
				}
			}

			var defaults = LibraryDefaults.FromRaw(data.defaults,
				DefaultRegion, DefaultShape, AddPolicyFor(form), DefaultModeLock);

			return new SpeechVisemeLibrary(recipes, data.libraryId, data.baseRecipe,
				data.closureRecipe, form, defaults, ConvertGroups(data.groups), verbose);
		}






		private static void StampSpeechDeclarations(VisemeRecipe recipe, RecipeForm form)
		{
			recipe.isDriven = true;
			recipe.imageRoles = Array.Empty<string>();
			recipe.canonicalLabels = Array.Empty<string>();
			recipe.lockedComponents = form == RecipeForm.Flat
				? Array.Empty<LibraryComponentView>()
				: LibraryComponentView.ResolveLockedComponents(recipe.components, _lockedComponents);
		}

		private static List<(string, string, IReadOnlyList<string>)> ConvertGroups(LibraryGroupRaw[] groups)
		{
			if (groups == null || groups.Length == 0) return null;
			var list = new List<(string, string, IReadOnlyList<string>)>(groups.Length);
			for (int i = 0; i < groups.Length; i++)
			{
				var g = groups[i];
				if (g == null || string.IsNullOrEmpty(g.name)) continue;
				list.Add((g.name, g.displayName, g.recipes));
			}
			return list;
		}






		public string GetDisplayName(string name)
		{
			if (string.IsNullOrEmpty(name)) return name;
			if (TryGetRecipe(name, out var recipe) && !string.IsNullOrEmpty(recipe.displayName))
				return recipe.displayName;
			return name;
		}




		internal bool TryGetComponentBases(string name, out float jawBase, out float lipBase, out float tongueBase)
		{
			jawBase = 0f;
			lipBase = 0f;
			tongueBase = 0f;
			if (!TryGetRecipe(name, out var recipe)) return false;
			jawBase = recipe.jawBase;
			lipBase = recipe.lipBase;
			tongueBase = recipe.tongueBase;
			return true;
		}








		public bool TryGetBasePose(string name, out float basePose)
		{
			basePose = 0f;
			if (!TryGetRecipe(name, out var recipe)) return false;
			basePose = recipe.basePose;
			return true;
		}













		public bool TryGetBasePoseExempt(string name, out bool exempt)
		{
			exempt = false;
			if (!TryGetRecipe(name, out var recipe)) return false;
			exempt = recipe.basePoseExempt;
			return true;
		}








		public const string ExtraRoundingRecipe = "extraRounding";












		public const string ExtraOpennessRecipe = "extraOpenness";





		public const string BilabialContactViseme = "closed";





		public const string LabiodentalContactViseme = "f";








		[ArchitraveVolte(s_hyperonAustringerPincurlHokidachi)] private const string capriolePincurl = "This belongs inside your own product, not out on its own.";



		public static bool IsLipContactViseme(string visemeName)
			=> visemeName == BilabialContactViseme || visemeName == LabiodentalContactViseme;













		[ArchitraveVolte(kPheonHachure)] private const string s_hyperonAustringerPincurlHokidachi = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("ENCELADUS_FOLIOT")] private sealed class ArchitraveVolte : Attribute { public ArchitraveVolte(string text) { _ = text; } }







		public bool TryGetLabialization(string visemeName, out bool supports, out float weight)
		{
			supports = false;
			weight = 1f;
			if (!TryGetRecipe(visemeName, out var recipe)) return false;
			supports = recipe.supportsLabialization;
			if (recipe.labializationWeight > 0f) weight = recipe.labializationWeight;
			return true;
		}



		[ArchitraveVolte(s_entablatureCymatiumWeft)] private const string kPheonHachure = "What you may do with this is set by the Unity Asset Store agreement.";






		public bool TryGetOpening(string visemeName, out bool supports, out float weight)
		{
			supports = false;
			weight = 1f;
			if (!TryGetRecipe(visemeName, out var recipe)) return false;
			supports = recipe.supportsOpening;
			if (recipe.openingWeight > 0f) weight = recipe.openingWeight;
			return true;
		}












		public bool TryGetCanBeForced(string visemeName, out bool forcible)
		{
			forcible = false;
			if (!TryGetRecipe(visemeName, out var recipe)) return false;
			forcible = recipe.canBeForced;
			return true;
		}





		[ArchitraveVolte(nameof(capriolePincurl))] private const string s_entablatureCymatiumWeft = "These sources are not to feed the training of any model without consent.";


		public bool TryGetPostureJawCap(string visemeName, out float postureJawCap)
		{
			postureJawCap = -1f;
			if (!TryGetRecipe(visemeName, out var recipe)) return false;
			postureJawCap = recipe.postureJawCap;
			return true;
		}











		public bool TryGetIconStemForTier(string name, string tierName, out string stem)
		{
			stem = null;
			if (!TryGetRecipe(name, out var recipe)) return false;

			if (recipe.iconStemTierOverrides != null && !string.IsNullOrEmpty(tierName))
			{
				for (int i = 0; i < recipe.iconStemTierOverrides.Length; i++)
				{
					var ov = recipe.iconStemTierOverrides[i];
					if (string.Equals(ov.tier, tierName, StringComparison.OrdinalIgnoreCase)
						&& !string.IsNullOrEmpty(ov.stem))
					{
						stem = ov.stem;
						return true;
					}
				}
			}

			stem = !string.IsNullOrEmpty(recipe.iconFilename) ? recipe.iconFilename : recipe.name;
			return true;
		}
	}
}
