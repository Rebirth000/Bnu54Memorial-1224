// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

	internal enum EmphasisContrastScope
	{

		ClipWide,


		Local,


		Both,
	}


	internal enum EmphasisWindowUnit
	{

		Syllables,


		Milliseconds,
	}


	internal enum EmphasisCombineRule
	{

		WeightedSum,


		Max,


		Mean,
	}


	internal enum EmphasisFloorMode
	{

		HardZero,


		SoftTail,
	}




	internal enum BrowRestDipMode
	{

		Off,


		WhileSpeaking,


		Always,


		Rebound,
	}



	internal enum BrowTopMode
	{

		Off,


		LongSyllablesOnly,


		UntilSyllableEnds,
	}


	internal enum BrowTopMotion
	{

		None,


		SlowPeak,


		SlowFall,
	}
















	[System.Serializable]
	internal class ProsodyEmphasisSettings
	{
		[BallotadeDobbyStedman(nameof(cringleLepton))] private const string _renversRemuage = "Offering these files as a product of their own is outside the licence.";



		[Tooltip("What a syllable is compared against to decide it stands out.\n\n" +
		         "Clip-Wide: against the whole line. Misses emphasis in a passage that is loud all the way through.\n" +
		         "Local: against the syllables just around it, the moment-to-moment emphasis.\n" +
		         "Both: an average of the two.")]
		[SerializeField] internal EmphasisContrastScope _contrastScope = EmphasisContrastScope.ClipWide;

		[Tooltip("How wide the stretch of neighbouring speech is that a Local measurement compares against.\n\n" +
		         "Syllables: a count of syllables either side, so it follows the speech rate.\n" +
		         "Milliseconds: a fixed span of time, whatever the speech rate.")]
		[SerializeField] internal EmphasisWindowUnit _windowUnit = EmphasisWindowUnit.Syllables;

		[Tooltip("How many syllables before the one being read count as its neighbours. Emphasis is heard against " +
		         "what just came before, so this usually reaches further back than forward.")]
		[SerializeField, Range(0, 6)] internal int _windowBack = 2;

		[Tooltip("How many syllables after the one being read count as its neighbours.")]
		[SerializeField, Range(0, 6)] internal int _windowForward = 1;

		[Tooltip("How long the stretch of neighbouring speech is, when the window is measured in Milliseconds. " +
		         "The part after the syllable is half of this.")]
		[SerializeField, Range(50f, 1000f)] internal float _windowMs = 300f;

		[Tooltip("How much louder than its neighbours a syllable must be to count as fully emphasised.\n\n" +
		         "Lower: small rises count, and the head and brow answer more often.\n" +
		         "Higher: only the strongest lifts count. The middle of the range matches an ordinary stressed syllable.")]
		[SerializeField, Range(1f, 15f)] internal float _loudnessDbForFull = 5f;

		[Tooltip("How far above the line's average a syllable must sit to count as fully emphasised, when comparing Clip-Wide.\n\n" +
		         "Lower: more syllables qualify.\n" +
		         "Higher: only the standouts do.")]
		[SerializeField, Range(0.5f, 4f)] internal float _clipwideZForFull = 2f;

		[Tooltip("Lets the resonant consonants (m, n, l, r, w, y) carry emphasis as well as the vowels, so a " +
		         "word that starts on one of them can be the emphasised word.")]
		[SerializeField] internal bool _emphasisReadsSonorants = false;

		[Tooltip("How much longer than its neighbours a syllable must be held to count as fully emphasised.\n\n" +
		         "Lower: a slight lengthening counts.\n" +
		         "Higher: only a clearly drawn-out syllable does.")]
		[SerializeField, Range(1.05f, 3f)] internal float _durationRatioForFull = 1.5f;





		[Tooltip("How much the loudness measurement counts toward the emphasis, when combining by Weighted Sum. Only " +
		         "the balance between the three weights matters, not their size.")]
		[SerializeField, Range(0f, 1f)] internal float _loudnessWeight = 0.4f;

		[Tooltip("How much the duration measurement counts toward the emphasis, when combining by Weighted Sum. Only " +
		         "the balance between the three weights matters, not their size.")]
		[SerializeField, Range(0f, 1f)] internal float _durationWeight = 0.8f;

		[Tooltip("How much the pitch measurement counts toward the emphasis, when combining by Weighted Sum. It is " +
		         "the least reliable of the three measurements. Only the balance between the three weights matters, " +
		         "not their size.")]
		[SerializeField, Range(0f, 1f)] internal float _pitchWeight = 0f;

		[Tooltip("How the loudness, duration and pitch measurements merge into one emphasis.\n\n" +
		         "Weighted Sum: the measurements add by their weights, so a syllable that stands out on two counts " +
		         "reads stronger.\n" +
		         "Max: the strongest single measurement wins.\n" +
		         "Mean: the plain average of the measurements.\n\n" +
		         "Max and Mean choose which measurements to include with their own toggles, not the weights above.")]
		[SerializeField] internal EmphasisCombineRule _combineRule = EmphasisCombineRule.WeightedSum;




		[Tooltip("Counts the loudness measurement when combining by Max.")]
		[SerializeField] internal bool _maxUseLoudness = true;
		[Tooltip("Counts the duration measurement when combining by Max.")]
		[SerializeField] internal bool _maxUseDuration = true;
		[Tooltip("Counts the pitch measurement when combining by Max.")]
		[SerializeField] internal bool _maxUsePitch;
		[Tooltip("Counts the loudness measurement when combining by Mean.")]
		[SerializeField] internal bool _meanUseLoudness = true;
		[Tooltip("Counts the duration measurement when combining by Mean.")]
		[SerializeField] internal bool _meanUseDuration = true;
		[Tooltip("Counts the pitch measurement when combining by Mean.")]
		[SerializeField] internal bool _meanUsePitch;

		[BallotadeDobbyStedman(escapementNebari)] private const string cringleLepton = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("TENNE_GRATICULE_ECHINUS")] private sealed class BallotadeDobbyStedman : System.Attribute { public BallotadeDobbyStedman(string text) { _ = text; } }



		[Tooltip("How much emphasis a syllable needs before the head nods at all. Set it below the brow's gate " +
		         "and a brow raise always rides on a head nod.\n\n" +
		         "Lower: nods on nearly every emphasised syllable.\n" +
		         "Higher: only clear emphasis nods.")]
		[SerializeField, Range(0f, 1f)] internal float _headELow = 0.15f;

		[Tooltip("How much emphasis gives the deepest nod. Between the gate and this point the nod deepens " +
		         "smoothly.")]
		[SerializeField, Range(0f, 1f)] internal float _headEHigh = 1f;

		[Tooltip("How the head treats syllables whose emphasis falls below the gate.\n\n" +
		         "Soft Tail: a gentle nod even on weak emphasis, so the motion stays continuous.\n" +
		         "Hard Zero: nothing below the gate, so the nods are sparser and more distinct.")]
		[SerializeField] internal EmphasisFloorMode _headFloorMode = EmphasisFloorMode.SoftTail;

		[Tooltip("This is the pitch axis.\n\n" +
		         "How far the head dips down on the most emphasised syllable.\n\n" +
		         "Lower: a subtle nod.\n" +
		         "Higher: an expressive one.")]
		[SerializeField, Range(0.5f, 15f)] internal float _headMaxDipDegrees = 3f;

		[Tooltip("Where the bottom of the nod lands relative to the emphasised syllable. Positive bottoms out " +
		         "before the syllable, negative after it, zero right on it.")]
		[SerializeField, Range(-200f, 200f)] internal float _headDipLeadMs = -150f;

		[Tooltip("How long the head takes to fall to the bottom of the nod.\n\n" +
		         "Shorter: a tighter, sharper nod.\n" +
		         "Longer: a more relaxed one.")]
		[SerializeField, Range(100f, 500f)] internal float _headAttackMs = 275f;

		[Tooltip("How long the head takes to rise back after the bottom of the nod. The head is heavy, so the " +
		         "recovery runs slower than the drop.\n\n" +
		         "Shorter: snappy.\n" +
		         "Longer: lingering.")]
		[SerializeField, Range(200f, 1500f)] internal float _headDecayMs = 700f;

		[Tooltip("Varies the timing a little from one emphasised syllable to the next, so the nods do not land " +
		         "like a metronome. The variation is fixed per clip, so a line always nods the same way.")]
		[SerializeField] internal bool _headLeadWobble = true;

		[Tooltip("How far the timing may vary either way, from the earliest (X) to the latest (Y). A range that " +
		         "straddles zero lets the bottom of the nod land a little before or after the syllable. Only used " +
		         "when Lead Wobble is on.")]
		[SerializeField] internal Vector2 _headLeadWobbleRangeMs = new Vector2(-100f, 100f);

		[Tooltip("Lets the head follow each nod with a spring's give, softening the motion and letting it settle on its " +
		         "own. Off, each nod plays its shaped dip and return exactly.")]
		[SerializeField] internal bool _headSpringFeel;

		[Tooltip("How closely the head follows each nod. Only used with Spring Feel on.\n\n" +
		         "Lower: slow and heavy.\n" +
		         "Higher: quick, close to the nod's own shape.")]
		[SerializeField, Range(5f, 40f)] internal float _headSpringSpeed = 18f;

		[Tooltip("How much the head's swing is held back as it settles. Only used with Spring Feel on.\n\n" +
		         "Lower: loose, overshoots and settles.\n" +
		         "Higher: tight, barely overshoots.")]
		[SerializeField, Range(0.3f, 2f)] internal float _headSpringDamping = 0.9f;







		[Tooltip("Winds the head nod down toward each phrase end and holds it still through the pause. Off leaves " +
		         "the nod running straight through phrase ends.")]
		[SerializeField] internal bool _useSettle = true;

		[Tooltip("How big a phrase end must be to wind the head fully down. A comma is a small one, a sentence " +
		         "end bigger, a paragraph break the biggest.\n\n" +
		         "Lower: even small pauses settle the head deeply.\n" +
		         "Higher: only the big breaks do.")]
		[SerializeField, Range(0.3f, 3f)] internal float _settleStrengthForFull = 1.5f;

		[Tooltip("How still the head goes at the biggest phrase end, as a share of its free nod.\n\n" +
		         "Lower: fully still.\n" +
		         "Higher: still nodding, only partly settled.")]
		[SerializeField, Range(0f, 1f)] internal float _settleFloorAtFull = 0f;

		[Tooltip("Where the head rests while it is settled.\n\n" +
		         "0 holds whatever pose it wound down into.\n" +
		         "1 returns it to neutral.\n" +
		         "Between the two it rests part way back.")]
		[SerializeField, Range(0f, 1f)] internal float _settleTargetDial = 1f;

		[Tooltip("How long before the phrase end the head starts winding down. Leading the phrase end makes it " +
		         "read as anticipation rather than a stop.\n\n" +
		         "Shorter: late and quick.\n" +
		         "Longer: early and gradual.")]
		[SerializeField, Range(50f, 600f)] internal float _settleEaseMs = 250f;

		[Tooltip("How long after the next phrase begins the head takes to nod freely again.\n\n" +
		         "Shorter: snappy.\n" +
		         "Longer: lingering.")]
		[SerializeField, Range(50f, 800f)] internal float _settleRecoverMs = 250f;





		[Tooltip("How much emphasis a syllable needs before the brows raise at all. Set it above the head's gate " +
		         "and the brows answer only strong emphasis, always riding on a head nod.\n\n" +
		         "Lower: raises easily.\n" +
		         "Higher: only the strongest emphasis raises them.")]
		[SerializeField, Range(0f, 1f)] internal float _browELow = 0.4f;

		[Tooltip("How much emphasis gives the fullest raise. Between the gate and this point the raise grows " +
		         "smoothly.")]
		[SerializeField, Range(0f, 1f)] internal float _browEHigh = 0.9f;

		[Tooltip("How the brows treat syllables whose emphasis falls below the gate.\n\n" +
		         "Hard Zero: nothing below the gate, a clean on-off raise.\n" +
		         "Soft Tail: a gentle raise even on weak emphasis.")]
		[SerializeField] internal EmphasisFloorMode _browFloorMode = EmphasisFloorMode.HardZero;

		[Tooltip("How far the brows raise on the most emphasised syllable. 100 is the rig's full brow raise.\n\n" +
		         "Lower: subtle.\n" +
		         "Higher: strong.")]
		[SerializeField, Range(1f, 100f)] internal float _browMaxRaise = 100f;

		[Tooltip("How far ahead of the emphasised syllable the raise peaks. The head bottoms out on the syllable " +
		         "itself, so an earlier brow peak reads as the brows leading the nod.\n\n" +
		         "Shorter: tight to the nod.\n" +
		         "Longer: a relaxed lead.")]
		[SerializeField, Range(0f, 400f)] internal float _browLeadMs = 140f;

		[Tooltip("How long the brows take to rise to the peak.\n\n" +
		         "Shorter: snappy.\n" +
		         "Longer: a slow build.")]
		[SerializeField, Range(30f, 800f)] internal float _browAttackMs = 200f;

		[Tooltip("How long the brows take to settle back after the peak.\n\n" +
		         "Shorter: snappy.\n" +
		         "Longer: lingering.")]
		[SerializeField, Range(50f, 1000f)] internal float _browDecayMs = 350f;



		[Tooltip("Holds the brows at the top of a raise for a moment, longer when the emphasised syllable is drawn " +
		         "out, so a word that is leaned on keeps the brows up while it is said.\n\n" +
		         "Off: every raise turns straight back down at its peak.\n" +
		         "Long Syllables Only: only a syllable held longer than usual holds the brows, for the extra length.\n" +
		         "Until The Syllable Ends: the brows stay up while the emphasised syllable is said, so every raise " +
		         "holds a little and a long syllable holds longer.")]
		[SerializeField] internal BrowTopMode _browTopMode = BrowTopMode.UntilSyllableEnds;

		[Tooltip("How long a syllable must be held to count as long. Only the length past this holds the brows. " +
		         "Used by Long Syllables Only.\n\n" +
		         "Lower: more raises hold.\n" +
		         "Higher: only clearly drawn-out syllables do.")]
		[SerializeField, Range(0f, 300f)] internal float _browTopFloorMs = 110f;

		[Tooltip("Keeps a hold from running on when a line's timing is off, such as a syllable timed far too long. " +
		         "Off, every hold follows its syllable.")]
		[SerializeField] internal bool _browTopLimit;

		[Tooltip("Shortens a hold that would run into the next raise, so two raises that were apart stay apart. " +
		         "Off, close raises can blend into one longer lift.")]
		[SerializeField] internal bool _browTopMergeGuard;

		[Tooltip("How the brows move while they hold, so the hold does not look frozen.\n\n" +
		         "None: the brows hold still.\n" +
		         "Slow Peak: the brows arrive just short of the top and creep up to it through the hold.\n" +
		         "Slow Fall: the brows arrive at the top and sag a little through the hold before they return.")]
		[SerializeField] internal BrowTopMotion _browTopMotion = BrowTopMotion.SlowFall;

		[Tooltip("How far short of the top the brows arrive on a long hold, as a share of the raise. A shorter hold " +
		         "starts closer to the top.")]
		[SerializeField, Range(0f, 0.2f)] internal float _browTopSlowPeakAmount = 0.05f;

		[Tooltip("How far the brows sag through a long hold, as a share of the raise. A shorter hold sags less.")]
		[SerializeField, Range(0f, 0.2f)] internal float _browTopSlowFallAmount = 0.05f;

		[Tooltip("Slows the brows' return after a long hold, so a long hold eases down instead of dropping. A short " +
		         "hold returns over Decay as usual.\n\n" +
		         "Lower: every raise returns at the same pace.\n" +
		         "Higher: the longer the hold, the slower the return.")]
		[SerializeField, Range(0f, 1f)] internal float _browFallStretch = 0.5f;

		[Tooltip("How long a hold must be before its return slows. Only the length past this slows it.")]
		[SerializeField, Range(150f, 500f)] internal float _browFallStretchFromMs = 150f;

		[Tooltip("How the brows sit around each raise. A brow that settles below neutral makes each raise stand out " +
		         "more.\n\n" +
		         "Off: the brows sit at neutral, and each raise is a brief lift from a still face.\n" +
		         "While Speaking: the brows rest slightly low while a line plays, and ease back to neutral once it ends.\n" +
		         "Always: the brows rest slightly low between lines too.\n" +
		         "Rebound: the brows rest at neutral, and each raise is followed by a small dip below neutral before they settle.")]
		[SerializeField] internal BrowRestDipMode _browRestDip = BrowRestDipMode.Rebound;

		[Tooltip("How far the brows rest below neutral between emphasised syllables, as a share of the full " +
		         "lowering. Used by While Speaking and Always.")]
		[SerializeField, Range(0f, 1f)] internal float _browRestDipAmount = 1f;

		[Tooltip("How deep the dip after each raise goes, as a share of that raise. At 100% it dips as far as the brows " +
		         "rose. Used by Rebound.")]
		[SerializeField, Range(0f, 1f)] internal float _browReboundAmount = 0.5f;

		[Tooltip("Lets the brows follow each raise with a spring's give, softening the motion and letting it settle on " +
		         "their own. Off, each raise plays its shaped rise and return exactly.")]
		[SerializeField] internal bool _browSpringFeel = true;

		[Tooltip("How closely the brows follow each raise. Only used with Spring Feel on.\n\n" +
		         "Lower: soft.\n" +
		         "Higher: snappy, close to the raise's own shape.")]
		[SerializeField, Range(8f, 60f)] internal float _browSpringSpeed = 30f;

		[Tooltip("How much the brows' swing is held back as they settle. Only used with Spring Feel on.\n\n" +
		         "Lower: loose, overshoots.\n" +
		         "Higher: tight.")]
		[SerializeField, Range(0.3f, 2f)] internal float _browSpringDamping = 0.8f;



		[BallotadeDobbyStedman(ebaucheGraticule)] private const string escapementNebari = "The Unity Asset Store agreement you accepted is what permits your use of it.";



		[BallotadeDobbyStedman(_renversRemuage)] private const string ebaucheGraticule = "Do not decompile or recover source from the binaries included here.";

		[Tooltip("Lifts the chin and tilts the head a little at the end of a question, using the questions the " +
		         "baker found. Off, the head answers emphasis only. Works independently of the question brow and " +
		         "the furrow.")]
		[SerializeField] internal bool _useQuestionHead = true;

		[Tooltip("This is the pitch axis.\n\n" +
		         "How far the chin lifts at the end of a clear question. The less sure the baker is that a line " +
		         "is a question, the smaller the lift. A falling statement dips the chin the other way, slightly " +
		         "down.\n\n" +
		         "Lower: subtle.\n" +
		         "Higher: expressive.")]
		[SerializeField, Range(0f, 15f)] internal float _questionChinLiftDegrees = 1f;

		[Tooltip("This is the roll axis, the side-to-side head tilt.\n\n" +
		         "How far the head tilts to one side at the end of a question. Which side varies from question to " +
		         "question but is the same every time the line plays. A small tilt reads as questioning without " +
		         "looking quizzical.\n\n" +
		         "Lower: subtle.\n" +
		         "Higher: expressive.")]
		[SerializeField, Range(0f, 15f)] internal float _questionHeadTiltDegrees = 0.5f;

		[Tooltip("How long before the phrase end the pose starts to form. Leading the phrase end makes it read as " +
		         "the question forming rather than a snap.\n\n" +
		         "Shorter: late and quick.\n" +
		         "Longer: early and gradual.")]
		[SerializeField, Range(50f, 600f)] internal float _questionEaseMs = 250f;

		[Tooltip("How long the pose takes to release after the pause.\n\n" +
		         "Shorter: snappy.\n" +
		         "Longer: lingering.")]
		[SerializeField, Range(50f, 800f)] internal float _questionReleaseMs = 250f;

		[Tooltip("What the head pose does through the pause after a question.\n\n" +
		         "Ride Settle: eases back toward neutral as the head settles still, as part of the wind-down.\n" +
		         "Hold Through Pause: keeps the questioning tilt through the pause and relaxes it as the next " +
		         "phrase begins.")]
		[SerializeField] internal QuestionPoseRelease _questionRelease = QuestionPoseRelease.RideSettle;




		[Tooltip("Raises the brows on a yes / no question, so the brows and the chin lift form one questioning " +
		         "pose. Off, the brows are left to emphasis and emotion.")]
		[SerializeField] internal bool _useQuestionBrow = true;

		[Tooltip("How far the brows raise on a clear yes / no question. 100 is the rig's full brow raise. Adds on " +
		         "top of any emphasis raise, and the less sure the baker is that the line is a question, the " +
		         "smaller the raise.\n\n" +
		         "Lower: subtle.\n" +
		         "Higher: strong.")]
		[SerializeField, Range(1f, 100f)] internal float _questionBrowRaise = 35f;

		[Tooltip("Raises mostly one brow for a quizzical look, instead of both evenly. An expressive style rather " +
		         "than a question marker. Needs a rig set up with separate left and right brow shapes, otherwise " +
		         "both brows raise evenly.")]
		[SerializeField] internal bool _questionBrowAsymmetric = false;

		[Tooltip("How much the leading brow raises in the one-brow look, as a share of the full raise. Which brow " +
		         "leads varies from question to question but is the same every time the line plays. Only used " +
		         "when Asymmetric is on.")]
		[SerializeField, Range(0f, 1f)] internal float _questionBrowAsymRaisedFactor = 1f;

		[Tooltip("How much the other brow raises in the one-brow look, as a share of the full raise. Lower makes " +
		         "the one-brow look sharper. Only used when Asymmetric is on.")]
		[SerializeField, Range(0f, 1f)] internal float _questionBrowAsymOtherFactor = 0.4f;

		[Tooltip("This is the roll axis, the side-to-side head tilt.\n\n" +
		         "Tilts the head toward the raised brow, so the tilt and the one-brow raise read as one quizzical " +
		         "pose. Only used when Asymmetric is on.")]
		[SerializeField] internal bool _questionBrowRollCoordinate = true;





		[Tooltip("Furrows the brow on a wh-question (who, what, where), using the markers the baker found. A " +
		         "grammatical indicator, separate from the emotion layer's furrow. Off, wh-questions get only the " +
		         "falling settle.")]
		[SerializeField] internal bool _useWhFurrow = true;

		[Tooltip("How far the brows furrow on a clear wh-question. 100 is the rig's full furrow. Keep it light, " +
		         "since a furrow is easily read as puzzled rather than asking.\n\n" +
		         "Lower: barely there.\n" +
		         "Higher: a clear furrow.")]
		[SerializeField, Range(1f, 100f)] internal float _whFurrowMax = 30f;

		[Tooltip("How much the furrow overrides a brow raise that lands at the same time. 1 hands the brows fully " +
		         "to the furrow, 0 lets the raise show through underneath.")]
		[SerializeField, Range(0f, 1f)] internal float _whFurrowSuppressionK = 1f;
	}
}
