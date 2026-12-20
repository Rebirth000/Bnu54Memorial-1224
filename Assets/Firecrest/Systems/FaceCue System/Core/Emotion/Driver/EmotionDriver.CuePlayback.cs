// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	public partial class EmotionDriver
	{


		private readonly Dictionary<TextAsset, ParsedEmotionCue[]> _cueFileCues = new Dictionary<TextAsset, ParsedEmotionCue[]>();
		private EmotionLibrary _cueFileLibrary;
		private int _cueFileImports;




		[KokedamaJacquardEnfleurage(_luftGraticuleRigel)] private const string kTenneSteekEyass = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		[KokedamaJacquardEnfleurage(nameof(kTenneSteekEyass))] private const string _luftGraticuleRigel = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("PURL_QUIRE")] private sealed class KokedamaJacquardEnfleurage : System.Attribute { public KokedamaJacquardEnfleurage(string text) { _ = text; } }

		internal ParsedEmotionCue[] CueFileCues(TextAsset file)
		{
			if (!ReferenceEquals(_cueFileLibrary, Library) || _cueFileImports != KeptCueFiles.Imports)
			{
				_cueFileCues.Clear();
				_cueFileLibrary = Library;
				_cueFileImports = KeptCueFiles.Imports;
			}
			if (!_cueFileCues.TryGetValue(file, out ParsedEmotionCue[] cues))
			{


				EmotionCueData read = EmotionCueData.Load(file.text, Library);
				cues = read != null ? read.Cues : null;
				_cueFileCues[file] = cues;
			}
			return cues;
		}
	}










	public partial class EmotionDriver
	{
		/// <summary>
		/// How the un-timed secondary stagger is measured, the short hold-back that lets the strongest
		/// expression in a moment land before the weaker ones. Applies only to expressions that carry no
		/// custom timing of their own, an opted-in expression ignores it entirely.
		/// </summary>
		/// <remarks>
		/// <see cref="Proportional"/> scales the hold-back with the moment's length, so it reads the same
		/// on a short cue and a long one and matches what an opted-in expression seeds to.
		/// <see cref="TimeAbsolute"/> keeps a fixed-seconds feel. <see cref="None"/> brings every
		/// expression on together.
		/// </remarks>
		public enum SecondaryTimingStrategy
		{
			/// <summary>No stagger. Every un-timed expression fires at the cue start together.</summary>
			None,

			/// <summary>Hold-back is a fraction of the cue span, so it holds its shape at any cue length. Default.</summary>
			Proportional,

			/// <summary>Hold-back is a fixed number of seconds, the same wall-clock delay whatever the cue length.</summary>
			TimeAbsolute,
		}

		[Tooltip("For expressions with no custom timing of their own, how the weaker ones are held back so " +
		         "the strongest lands first.\n\n" +
		         "None: brings them all on together\n" +
		         "Proportional: the hold-back follows the length of the moment, so it feels the same on " +
		         "short and long lines\n" +
		         "Time Absolute: a fixed delay in seconds")]
		[SerializeField] private SecondaryTimingStrategy _secondaryTimingStrategy = SecondaryTimingStrategy.Proportional;

		[Tooltip("How far into the moment the weaker expressions are held back, as a fraction of its length.\n\n" +
		         "Used when Secondary Stagger is Proportional. Applies only to expressions with no custom timing.")]
		[SerializeField, Range(0f, 0.5f)] private float _secondaryStaggerFraction = 0.12f;



		[Tooltip("How a held-back expression covers the ground before it lands.\n\nOn: it sets off with the " +
		         "rest and takes its time.\nOff: it sets off later and arrives with more pace.\n\nEither way it " +
		         "lands at the same moment. Used when Secondary Stagger is Proportional.")]
		[SerializeField] private bool _staggerRiseFromLeadIn = true;

		[Tooltip("How long in seconds the weaker expressions are held back so the strongest lands first.\n\n" +
		         "Used when Secondary Stagger is Time Absolute. Applies only to expressions with no custom timing. Set " +
		         "it to zero to bring them all on together.")]
		[SerializeField, Range(0f, 0.5f)] private float _secondaryEmoteDelay = 0.12f;






		internal const float DefaultRampUpSeconds = 0.3f;


		internal const float DefaultRampDownSeconds = 0.5f;

		[Tooltip("How long an emotion takes to rise, in seconds, when neither the line nor the emotion " +
		         "itself sets its own rise.")]
		[SerializeField, Range(0f, 2f)] private float _defaultRampUp = DefaultRampUpSeconds;

		[Tooltip("How long an emotion takes to ease away, in seconds, when neither the line nor the " +
		         "emotion itself sets its own fall.")]
		[SerializeField, Range(0f, 3f)] private float _defaultRampDown = DefaultRampDownSeconds;

		/// <summary>
		/// How an expression's own authored arrival and release times are read when an emotion
		/// plays them. Applies to the expression library's per-expression tempo tier only, a timed
		/// inset's explicit per-cue ramp always means seconds.
		/// </summary>
		/// <remarks>
		/// Distinct from <see cref="SecondaryTimingStrategy"/>, which staggers WHEN un-timed
		/// expressions arrive relative to each other. This mode scales how LONG each expression's
		/// own rise and release take against the emotion's master ramps.
		/// </remarks>
		public enum ExpressionRampMode
		{
			/// <summary>The authored value is a fraction of the emotion's master ramp, so a slow emotion spreads its expressions out and a quick one tightens them. Default.</summary>
			Proportional = 0,

			/// <summary>The authored value is literal seconds, the same arrival whatever the emotion's pace.</summary>
			TimeAbsolute = 1,
		}

		[Tooltip("How each expression's own rise and fall times are read when an emotion plays.\n\n" +
		         "Proportional: as a share of the emotion's own ramp, so a slow emotion spreads its " +
		         "expressions out and a quick one tightens them\n" +
		         "Time Absolute: as seconds, the same rise whatever the emotion's pace")]
		[SerializeField] private ExpressionRampMode _expressionRampMode = ExpressionRampMode.Proportional;




		[Tooltip("How an expression's rise is read when the emotion around it changes length.\n\nFixed Length: " +
		         "a length in seconds, whatever the emotion does.\nScales With Emotion: the rise stretches with " +
		         "it.\n\nOnly consulted where an expression does not state its own.")]
		[SerializeField] private RampScalingMode _rampUpScalingFallback;



		[Tooltip("How an expression's fall is read when the emotion around it changes length.\n\n" +
		         "Fixed Length: a length in seconds, whatever the emotion does.\n" +
		         "Scales With Emotion: the fall stretches with it.\n\n" +
		         "Only consulted where an expression does not state its own.")]
		[SerializeField] private RampScalingMode _rampDownScalingFallback;

		[Tooltip("How an expression's own hold is placed when the emotion's hold changes length.\n\nFixed Place " +
		         "and Length: it keeps both.\nScales With Emotion: it covers the same share of a long emotion " +
		         "as of a short one.\nFixed Length, Moves With Emotion: where it lands scales, how long it " +
		         "lasts does not, for a gesture that should always take the same real time.\n\nOnly consulted " +
		         "where an expression does not state its own.")]
		[SerializeField] private BodyScalingMode _bodyScalingFallback;








		[HyponychiumAscus(s_kengaiGunwale)] private const string ballotadeMarbling = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";


		internal EmotionExpressionScheduleResolver.ExpressionTimingModes TimingModeFallbacks =>
			new EmotionExpressionScheduleResolver.ExpressionTimingModes(
				_rampUpScalingFallback, _rampDownScalingFallback, _bodyScalingFallback);










		[Tooltip("Curve of every expression's rise, overriding what each one carries.\n\n" +
		         "Per Expression: each keeps the curve it was authored with.\n" +
		         "Anything else: applies to them all at once, so a character's whole look can be " +
		         "auditioned without touching the expressions.")]
		[SerializeField] private string _rampUpEasingOverride;


		[Tooltip("Curve of every expression's fall, overriding what each one carries.\n\nPer Expression: each " +
		         "keeps the curve it was authored with.\nAnything else: applies to them all at once.")]
		[SerializeField] private string _rampDownEasingOverride;

		[Tooltip("Curve used for a rise when nothing else specifies one.\n\n" +
		         "Solid Emotions play each emotion as a whole rather than building it from expressions, so " +
		         "they carry no curve of their own and land here. So does a lingering mood built the same " +
		         "way.\n\n" +
		         "Only consulted while Rise Curve is on Per Expression.")]
		[SerializeField] private string _rampUpEasingFallback;

		[Tooltip("Curve used for a fall when nothing else specifies one.\n\n" +
		         "Solid Emotions play each emotion as a whole rather than building it from expressions, so " +
		         "they carry no curve of their own and land here. So does a lingering mood built the same " +
		         "way.\n\n" +
		         "Only consulted while Fall Curve is on Per Expression.")]
		[SerializeField] private string _rampDownEasingFallback;








		internal string RampUpEasingOverride => _rampUpEasingOverride;





		internal string RampDownEasingOverride => _rampDownEasingOverride;









		internal string RampUpEasingFallback => _rampUpEasingFallback;






		internal string RampDownEasingFallback => _rampDownEasingFallback;

		[Tooltip("How long an emotion holds at full, in seconds, when it is played directly from code " +
		         "with no duration of its own.")]
		[SerializeField, Range(0f, 10f)] private float _defaultHold = 3f;


		[Tooltip("The shortest time an emotion stays at full, in seconds, however briefly it was " +
		         "tagged.\n\nLower: brief moments stay brief, and the shortest may pass before they " +
		         "read.\nHigher: every emotion gets room to land, and brief ones run on past the words that " +
		         "carried them.")]
		[SerializeField, Range(0f, 3f)] private float _minCueDuration = DefaultMinCueDuration;











		internal enum ExpressionBlendMode
		{

			[InspectorName("Contributed Max")]
			Max,


			Additive,


			[InspectorName("Weighted Average")]
			Average,


			RequestedMax,


			PotentialMax,
		}

		[Tooltip("When several expressions in one emotion reach the same part of the face, how they combine.\n\n" +
		         "Contributed Max keeps the strongest of what is arriving right now.\n" +
		         "Requested Max lets them build toward the strongest level asked for, so two half-arrived " +
		         "expressions do not sag.\n" +
		         "Potential Max lets them build toward what the strongest of them looks like on its own at full.\n" +
		         "Additive stacks them, so together they push further than any one alone.\n" +
		         "Weighted Average settles between them, each counting by how strongly the emotion asks for it.")]
		[SerializeField] private ExpressionBlendMode _expressionBlend = ExpressionBlendMode.Max;

		[Tooltip("When two different emotions reach the same part of the face, how they combine.\n\n" +
		         "Contributed Max keeps the strongest of what is arriving right now, so a crossfade dips " +
		         "through the middle.\n" +
		         "Requested Max lets them build toward the strongest level asked for, so a crossfade carries " +
		         "across without dipping.\n" +
		         "Potential Max lets them build toward what the strongest emotion looks like at full, so " +
		         "emotions held together read richer than either alone.\n" +
		         "Additive stacks them, so together they push further than any one alone.\n" +
		         "Weighted Average settles between them, each counting by how present it is.")]
		[SerializeField] private ExpressionBlendMode _emotionBlend = ExpressionBlendMode.RequestedMax;



		[Tooltip("When one line, clip or set asks for the same emotion again while it is still playing, how " +
		         "the two copies combine. That covers two cues of one emotion in a line, in one Timeline Cue " +
		         "File clip or in one set played from code, and a demeanor drawing the same emotion twice in " +
		         "a row.\n\n" +
		         "Contributed Max keeps the stronger copy, so where the two crossfade the face dips a little.\n" +
		         "Requested Max lets them carry across as one unbroken stretch.\n" +
		         "Potential Max lets them build on each other, up to what that emotion looks like at full.")]
		[SerializeField] private ExpressionBlendMode _repeatBlendWithin = ExpressionBlendMode.Max;


		[Tooltip("When separate requests ask for the same emotion at the same moment, how their copies " +
		         "combine: a Timeline clip over a line that already carries it, two overlapping clips of it, " +
		         "or a script playing it while a line does.\n\n" +
		         "Contributed Max keeps the strongest copy, so two of them crossfading dip through the " +
		         "middle, the way two audio clips crossfading do.\n" +
		         "Requested Max lets them carry across without dipping.\n" +
		         "Potential Max lets repeats build on each other, up to what that emotion looks like at full.")]
		[SerializeField] private ExpressionBlendMode _repeatBlend = ExpressionBlendMode.Max;




		/// <summary>
		/// A rule one request asks for in place of the character's own setting, for how its emotion
		/// combines with the others it meets on the face.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Leave a request on <see cref="Inherit"/> to follow the character's setting. Naming a rule is
		/// a claim, so where two requests name different rules, the more permissive one wins for as
		/// long as they overlap. From calmest to most permissive: Weighted Average, Contributed Max,
		/// Requested Max, Potential Max, Additive.
		/// </para>
		/// <para>
		/// Copies of one emotion combine only by the three Max rules, so where a rule decides how two
		/// copies of the same emotion combine, <see cref="Additive"/> plays as
		/// <see cref="PotentialMax"/> and <see cref="WeightedAverage"/> plays as
		/// <see cref="ContributedMax"/>.
		/// </para>
		/// <para>
		/// A request's rule for copies covers every copy of its emotions: two cues of one emotion inside
		/// the request itself, and the copies it meets from other requests. Left on <see cref="Inherit"/>,
		/// the first follow the character's Repeat Blend Within and the second its Repeat Blend Between.
		/// </para>
		/// <para>
		/// How far a winning rule reaches is the character's own Override Reach setting.
		/// </para>
		/// </remarks>
		/// <seealso cref="Play"/>
		/// <seealso cref="PlayEmotions"/>
		public enum BlendOverride : byte
		{
			/// <summary>Follows the character's own setting.</summary>
			[InspectorName("Character's Setting")]
			Inherit,

			/// <summary>Settles between the emotions, each counting by how present it is.</summary>
			WeightedAverage,

			/// <summary>Keeps the strongest of what is arriving right now, so a crossfade dips through the middle.</summary>
			ContributedMax,

			/// <summary>Builds toward the strongest level asked for, so a crossfade carries across without dipping.</summary>
			RequestedMax,

			/// <summary>Builds toward what the strongest emotion looks like at full, so emotions held together read richer than either alone.</summary>
			PotentialMax,

			/// <summary>Stacks the emotions, so together they push further than any one alone.</summary>
			Additive,
		}









		internal enum OverrideReach
		{

			WhereTheyMeet,


			EverythingPlaying,
		}

		[Tooltip("How far a blend chosen by one request reaches, while that request is playing.\n\n" +
		         "Where They Meet keeps it to the parts of the face that request actually shares with another.\n" +
		         "Everything Playing lets it govern every emotion on the character for as long as that " +
		         "request lasts.")]
		[SerializeField] private OverrideReach _overrideReach = OverrideReach.WhereTheyMeet;













		internal enum MentalStateBlendMode
		{

			[InspectorName("Same As Face")]
			SameAsFace,


			[InspectorName("Contributed Max")]
			ContributedMax,


			Additive,


			[InspectorName("Weighted Average")]
			WeightedAverage,


			RequestedMax,


			PotentialMax,
		}

		[Tooltip("When two different emotions both carry agitation, or both carry excitement, how they add up to " +
		         "how worked up the character is.\n\n" +
		         "Same As Face: follows Emotion Blend, including a blend a line, clip or set asks for in its place.\n" +
		         "Contributed Max: the stronger of the two counts.\n" +
		         "Requested Max: they build toward the strongest level asked for.\n" +
		         "Potential Max: they build toward what the strongest of them carries at full.\n" +
		         "Additive: they stack, so together they work the character up more than either alone.\n" +
		         "Weighted Average: it settles between them, each counting by how present it is.")]
		[SerializeField] private MentalStateBlendMode _mentalStateEmotionBlend = MentalStateBlendMode.SameAsFace;

		[Tooltip("When one line, clip or set asks for the same emotion again while it is still playing, how the " +
		         "two copies count toward how worked up the character is.\n\n" +
		         "Same As Face: follows Repeat Blend Within, including a blend the line, clip or set asks for in " +
		         "its place.\n" +
		         "Contributed Max: the stronger copy counts.\n" +
		         "Requested Max: they carry across as one unbroken stretch.\n" +
		         "Potential Max: they build on each other, up to what that emotion carries at full.")]
		[SerializeField] private MentalStateBlendMode _mentalStateRepeatBlendWithin = MentalStateBlendMode.SameAsFace;

		[Tooltip("When separate requests ask for the same emotion at the same moment, how their copies count " +
		         "toward how worked up the character is.\n\n" +
		         "Same As Face: follows Repeat Blend Between, including a blend a request asks for in its place.\n" +
		         "Contributed Max: the strongest copy counts.\n" +
		         "Requested Max: they carry across without dipping.\n" +
		         "Potential Max: repeats build on each other, up to what that emotion carries at full.")]
		[SerializeField] private MentalStateBlendMode _mentalStateRepeatBlend = MentalStateBlendMode.SameAsFace;

		[Tooltip("Lets a faintly felt emotion count for less in how worked up the character is, while one " +
		         "felt at full strength counts in full.\n\n" +
		         "A glimpse of a feeling on the face is not the same as being gripped by it, so a passing " +
		         "flicker of worry should not set the character blinking faster. Off, how worked up it is " +
		         "follows each emotion in step with its face.")]
		[SerializeField] private bool _scaleByFeltStrength = true;









		internal static BlendOverride CoerceToMaxKinds(BlendOverride claim)
		{
			switch (claim)
			{
				case BlendOverride.Additive: return BlendOverride.PotentialMax;
				case BlendOverride.WeightedAverage: return BlendOverride.ContributedMax;
				default: return claim;
			}
		}








		internal static ExpressionBlendMode ToBlendMode(BlendOverride claim, ExpressionBlendMode characterSetting)
		{
			switch (claim)
			{
				case BlendOverride.WeightedAverage: return ExpressionBlendMode.Average;
				case BlendOverride.ContributedMax: return ExpressionBlendMode.Max;
				case BlendOverride.RequestedMax: return ExpressionBlendMode.RequestedMax;
				case BlendOverride.PotentialMax: return ExpressionBlendMode.PotentialMax;
				case BlendOverride.Additive: return ExpressionBlendMode.Additive;
				default: return characterSetting;
			}
		}















		internal static ExpressionBlendMode CoerceToMaxKinds(ExpressionBlendMode mode)
		{
			switch (mode)
			{
				case ExpressionBlendMode.Additive: return ExpressionBlendMode.PotentialMax;
				case ExpressionBlendMode.Average: return ExpressionBlendMode.Max;
				default: return mode;
			}
		}

		[Tooltip("An expression at or above this strength leads the moment and comes on right away. Weaker " +
		         "ones are held back by the stagger so the strongest reads first.\n\n" +
		         "Applies only to expressions with no custom timing of their own.")]
		[SerializeField, Range(0f, 1f)] private float _primaryIntensityThreshold = 0.6f;








		internal enum InterruptedEmotionMode
		{

			Clear,


			RampDown,


			PlayOut,
		}


		internal enum InterruptionHandling
		{

			Auto,


			Custom,
		}










		internal const InterruptedEmotionMode AutoTimelineExit = InterruptedEmotionMode.Clear;

		[Tooltip("When something cuts an emotion short before it has finished, who decides what " +
		         "happens to it.\n\n" +
		         "Auto: FaceCue picks whatever reads best for each place an emotion can be cut short.\n" +
		         "Custom: you choose for each of them yourself.")]
		[SerializeField] private InterruptionHandling _interruptionHandling = InterruptionHandling.Auto;

		[Tooltip("What happens to an emotion on a Timeline clip when the playhead jumps away, or the Timeline " +
		         "stops, before the clip has finished.\n\nClear: it stops there and the face settles back.\n" +
		         "Ramp Down: its own release plays from wherever it had reached.\nPlay Out: it carries on to the end of what was " +
		         "authored.\n\nAn emotion that simply reaches the end of its clip is not affected, and always " +
		         "plays its own release.")]
		[SerializeField] private InterruptedEmotionMode _timelineExitInterruption = AutoTimelineExit;





		internal InterruptedEmotionMode TimelineExitInterruption =>
			_interruptionHandling == InterruptionHandling.Auto
				? AutoTimelineExit
				: _timelineExitInterruption;











		private readonly List<EmotionCueSource> _emotionSources = new List<EmotionCueSource>(2);


		private EmotionCueSource _clipCueSource;


		private readonly EmotionRecipeReference[] _solidResolveScratch = new EmotionRecipeReference[1];



		private float _dominantScore;
		private string _dominantEmotion;
		private float _dominantIntensity;
		private bool _hasDominant;
		private int _activeCueDisplayCount;






		[System.NonSerialized] private bool _moodByFeltStrength;
		[System.NonSerialized] private float _cueLaneAgitationSum;
		[System.NonSerialized] private float _cueLaneExcitementSum;
		[System.NonSerialized] private float _cueLaneAwkwardnessSum;
		[System.NonSerialized] private float _blendedAgitation;
		[System.NonSerialized] private float _blendedExcitement;
		[System.NonSerialized] private float _blendedAwkwardness;
















		internal EmotionCueSource RegisterEmotionSource(string debugName, DriveSourceScope scope, bool selfTimed,
			long ownerKey = 0)
		{


			var source = new EmotionCueSource(debugName, scope, selfTimed, ownerKey);
			AddEmotionSource(source);
			return source;
		}



		private void AddEmotionSource(EmotionCueSource source)
		{


			long ownerKey = source.OwnerKey;
			if (ownerKey != 0)
			{
				for (int i = _emotionSources.Count - 1; i >= 0; i--)
				{
					var existing = _emotionSources[i];
					if (existing == null || existing.OwnerKey != ownerKey) continue;

					existing.Replaced = true;
					RetireSourceAt(i);

					if (_verbose)
						Debug.Log("[EmotionCue] Source replaced by its owner: " + existing.DebugName, this);
				}
			}

			_emotionSources.Add(source);

			if (_verbose)
				Debug.Log("[EmotionCue] Source registered: " + source.DebugName + " (" + source.Scope + ")", this);
		}













		internal void BindCues(EmotionCueSource source, EmotionCueData cues)
		{
			if (source == null) return;
			source.Cues = cues;
			if (cues == null || Library == null) return;

			int unresolved = cues.ResolveNames(Library);
			if (unresolved > 0 && _verbose)
				Debug.LogWarning("[EmotionCue] " + source.DebugName + ": " + unresolved +
				                 " cue(s) name an emotion the library does not declare, they play nothing.", this);
		}










		internal void RebindLiveSources()
		{
			for (int i = 0; i < _emotionSources.Count; i++)
			{
				var source = _emotionSources[i];
				if (source == null || source.Retired || source.Cues == null) continue;
				BindCues(source, source.Cues);
			}
		}











		internal int ClearEmotionSourcesForHarness()
		{
			int dropped = _emotionSources.Count;
			RetireAllSources();
			_clipCueSource = null;
			DeliverFinishedHandles();
			return dropped;
		}





		private void RetireSourceAt(int index)
		{
			var source = _emotionSources[index];
			if (source != null) MarkRetired(source);
			_emotionSources.RemoveAt(index);
		}

		private void RetireAllSources()
		{
			for (int i = 0; i < _emotionSources.Count; i++)
				if (_emotionSources[i] != null) MarkRetired(_emotionSources[i]);
			_emotionSources.Clear();
		}

		private void MarkRetired(EmotionCueSource source)
		{
			source.Retired = true;
			if (source.RetiredHandler == null) return;
			_pendingFinished.Add(source.RetiredHandler);
			source.RetiredHandler = null;
		}



		private readonly List<System.Action> _pendingFinished = new List<System.Action>(2);
		private bool _deliveringFinished;









		private void DeliverFinishedHandles()
		{
			if (_deliveringFinished || _pendingFinished.Count == 0) return;

			_deliveringFinished = true;
			try
			{
				for (int i = 0; i < _pendingFinished.Count; i++)
					_pendingFinished[i]();
			}
			finally
			{
				_pendingFinished.Clear();
				_deliveringFinished = false;
			}
		}



		private void DropPendingFinished() => _pendingFinished.Clear();


		internal void UnregisterEmotionSource(EmotionCueSource source)
		{
			if (source == null) return;

			int index = _emotionSources.IndexOf(source);
			if (index < 0) return;

			RetireSourceAt(index);
			FeedResidualFromCompletedSource(source);

			if (_verbose)
				Debug.Log("[EmotionCue] Source unregistered: " + source.DebugName, this);
		}









		[HyponychiumAscus(DenebArabesque)] private const string s_kengaiGunwale = "Teaching an AI model from this material is not allowed without permission.";



		internal void DiscardEmotionSource(EmotionCueSource source)
		{
			if (source == null) return;

			int index = _emotionSources.IndexOf(source);
			if (index < 0) return;

			RetireSourceAt(index);

			if (_verbose)
				Debug.Log("[EmotionCue] Source discarded: " + source.DebugName, this);
		}



















		internal void RampDownSourceNow(EmotionCueSource source)
		{
			if (source == null) return;

			var cues = source.Cues?.Cues;
			if (cues != null)
			{
				float t = source.LastEvalTime;
				for (int i = 0; i < cues.Length; i++)
				{
					var cue = cues[i];



					if (t >= cue.End) continue;

					if (t < cue.Start)
					{



						float leadIn = cue.Start;
						float progress = leadIn > 0f ? Mathf.Clamp01(t / leadIn) : 1f;
						if (cue.AskedIntensity <= 0f) cue.AskedIntensity = cue.Intensity;
						cue.Intensity *= progress;
						cue.Start = t;
						cue.End = t;
						cue.RampUp = 0f;
					}
					else
					{
						cue.End = t;
					}




					ResolveCueRamps(cue, out _, out float resolvedDown);
					if (resolvedDown <= 0f) cue.RampDown = Mathf.Max(0f, _defaultRampDown);

					cues[i] = cue;
				}
			}

			source.BeginDrain();
		}




		private const int InterruptionWaitFrames = 2;














		internal void InterruptWhenUnclaimed(EmotionCueSource source, InterruptedEmotionMode mode)
		{
			if (source == null || source.Draining || source.Retired) return;

			if (mode == InterruptedEmotionMode.PlayOut)
			{
				source.BeginDrain();
				return;
			}

			source.InterruptionPending = true;
			source.PendingInterruption = mode;
			source.InterruptionFrame = Time.frameCount;
		}


		private bool ApplyPendingInterruption(EmotionCueSource source, int index)
		{
			if (!source.InterruptionPending || Time.frameCount - source.InterruptionFrame < InterruptionWaitFrames)
				return false;

			source.InterruptionPending = false;
			if (source.PendingInterruption == InterruptedEmotionMode.RampDown)
			{
				RampDownSourceNow(source);
				return false;
			}

			RetireSourceAt(index);

			if (_verbose)
				Debug.Log("[EmotionCue] Source discarded after its Timeline stopped: " + source.DebugName, this);
			return true;
		}





		private void FeedResidualFromCompletedSource(EmotionCueSource source)
		{
			if (source.Scope == DriveSourceScope.ClipScoped) return;
			FeedResidualFromEndedSource(source);
		}



		private void FeedResidualFromEndedSource(EmotionCueSource source)
		{
			if (!source.FeedsResidual) return;
			source.FeedsResidual = false;


			if (source.TimelineClip && AnotherEmotionClipPlaying(source)) return;


			CaptureResidualMood(source.Cues, source.Draining ? source.DrainStopTime : source.LastEvalTime);
		}



		private const float PlayableEndTolerance = 0.001f;

		private bool AnotherEmotionClipPlaying(EmotionCueSource except)
		{
			for (int i = 0; i < _emotionSources.Count; i++)
			{
				var s = _emotionSources[i];
				if (s != null && s != except && s.TimelineClip && !s.Draining && !s.Retired) return true;
			}
			return false;
		}








		internal void FadeOutResidualMood(EmotionLayerReason reason)
		{
			if (!_residual.Active || _residual.FadeOutStartTime >= 0f) return;

			_residual.FadeOutStartTime = _timeProvider.Now;
			_readoutResidualFadeReason = reason;

			if (_verbose)
				Debug.Log("[EmotionCue] Residual fade-out started (" + _residual.Primary.Emotion + ")", this);
		}







		private bool AnyUtteranceScopedSourceActive
		{
			get
			{
				for (int i = 0; i < _emotionSources.Count; i++)
					if (_emotionSources[i].Scope == DriveSourceScope.ClipScoped && !_emotionSources[i].Draining)
						return true;
				return false;
			}
		}







		internal void ClearEmotionSources()
		{
			RetireAllSources();
			_clipCueSource = null;
			_demeanorEpisode.Source = null;
			_idleEpisode.Source = null;
			DeliverFinishedHandles();
		}






		[HyponychiumAscus(nameof(s_arcturusTauonRhumb))] private const string DenebArabesque = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("FAIRISLE_HOKIDACHI_PUDSEY")] private sealed class HyponychiumAscus : System.Attribute { public HyponychiumAscus(string text) { _ = text; } }







		internal void ResetForSweep()
		{

			ClearIdleFloorForHarness();
			ClearResidualMoodForHarness();
			ClearEmotionSources();
			ResetCueDrive();

			_isPlaying = false;
			_activeCueData = null;
			_activeClipId = null;

			_hasDominant = false;
			_dominantScore = 0f;
			_dominantEmotion = null;
			_dominantIntensity = 0f;
			_activeCueDisplayCount = 0;
			_dominantEmotionDisplay = "None";
			_dominantIntensityDisplay = 0f;

			_cueLaneAgitationSum = 0f;
			_cueLaneExcitementSum = 0f;
			_cueLaneAwkwardnessSum = 0f;
			_blendedAgitation = 0f;
			_blendedExcitement = 0f;
			_blendedAwkwardness = 0f;
			_residualMoodBlend = default;
		}


		internal int EmotionSourceCount => _emotionSources.Count;




		internal int DrainingSourceCountForHarness
		{
			get
			{
				int n = 0;
				for (int i = 0; i < _emotionSources.Count; i++)
					if (_emotionSources[i] != null && _emotionSources[i].Draining) n++;
				return n;
			}
		}




		internal EmotionCueSource EmotionSourceAtForHarness(int index) =>
			index >= 0 && index < _emotionSources.Count ? _emotionSources[index] : null;




		internal void ClearClipScopedSources()
		{
			for (int i = _emotionSources.Count - 1; i >= 0; i--)
				if (_emotionSources[i].Scope == DriveSourceScope.ClipScoped)
					RetireSourceAt(i);
			_clipCueSource = null;
		}












		private void ProcessEmotionSources(float clipTime)
		{
			_dominantScore = 0f;
			_hasDominant = false;
			_activeCueDisplayCount = 0;
			_cueLaneAgitationSum = 0f;
			_cueLaneExcitementSum = 0f;
			_cueLaneAwkwardnessSum = 0f;
			_moodCopies.BeginFrame();


			_moodByFeltStrength = _scaleByFeltStrength;




			float deltaTime = _timeProvider.DeltaTime;

			for (int s = _emotionSources.Count - 1; s >= 0; s--)
			{
				var source = _emotionSources[s];

				if (ApplyPendingInterruption(source, s)) continue;



				if (source.RequiresFeedLiveness && !source.Draining &&
				    FaceCueTime.Realtime - source.LastFeedRealtime > PhonemeSourceArbiter.FeedLivenessSeconds)
				{
					if (!source.LivenessWarned)
					{
						source.LivenessWarned = true;
						FaceCueConsole.Warning(
							"Emotion Source " + FaceCueConsole.Value(source.DebugName) + " Fading Out on Character " +
							FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
							"The time source these emotion cues play against has not been set for half a second, " +
							"so FaceCue fades them out rather than holding the face on the last moment. Keep " +
							"setting the time source every frame while the cues play, paused included, and " +
							"release the handle when you are done with them instead of abandoning it.",
							this);
					}
					source.BeginDrain();
				}

				float evalTime = source.StepEvalTime(clipTime, deltaTime);
				source.LastEvalTime = evalTime;

				source.ClearReadout();
				bool anyLive = EvaluateSource(source, evalTime, s);



				if (!anyLive && (source.Draining || source.Scope == DriveSourceScope.EnvelopeScoped))
				{
					RetireSourceAt(s);
					if (ReferenceEquals(source, _clipCueSource)) _clipCueSource = null;

					FeedResidualFromCompletedSource(source);

					if (_verbose)
						Debug.Log("[EmotionCue] Source completed: " + source.DebugName, this);
				}
			}

			if (_hasDominant)
			{
				_dominantEmotionDisplay = _dominantEmotion;
				_dominantIntensityDisplay = _dominantIntensity;
			}
			else
			{
				_dominantEmotionDisplay = "None";
				_dominantIntensityDisplay = 0f;
			}

			FeedResidualMood();


			CollectFrameClaims();
			_moodCopies.AddTo(ref _cueLaneAgitationSum, ref _cueLaneExcitementSum, ref _cueLaneAwkwardnessSum,
				_frameRepeatClaim, _frameEmotionClaim, MentalStateRepeatBlendWithin, MentalStateRepeatBlend, MentalStateEmotionBlend);
			PublishBlendedAxes();
		}



		private BlendOverride _frameEmotionClaim;
		private BlendOverride _frameRepeatClaim;

		private void CollectFrameClaims()
		{
			_frameEmotionClaim = BlendOverride.Inherit;
			_frameRepeatClaim = BlendOverride.Inherit;
			if (_overrideReach != OverrideReach.EverythingPlaying) return;

			for (int s = 0; s < _emotionSources.Count; s++)
			{
				var source = _emotionSources[s];
				if (source == null || !source.InPerformance) continue;

				if (source.EmotionBlendOverride > _frameEmotionClaim)
					_frameEmotionClaim = source.EmotionBlendOverride;

				var repeat = CoerceToMaxKinds(source.RepeatBlendOverride);
				if (repeat > _frameRepeatClaim) _frameRepeatClaim = repeat;
			}
		}



		private struct CueFrame
		{
			public float RampUp;
			public float RampDown;
			public float EnvelopeLeadIn;
			public float EnvelopeRampDown;
			public float EffDuration;


			public float WindowStart;
			public int EmotionOrdinal;
			public bool Neutral;
		}

		private CueFrame[] _cueFrames = new CueFrame[8];

		private void ResolveCueFrames(ParsedEmotionCue[] cues, float minDur)
		{
			if (_cueFrames.Length < cues.Length)
				System.Array.Resize(ref _cueFrames, Mathf.NextPowerOfTwo(cues.Length));

			for (int i = 0; i < cues.Length; i++)
			{
				var cue = cues[i];
				ResolveCueRamps(cue, out float rampUp, out float rampDown);
				float effDuration = Mathf.Max(cue.Duration, minDur);
				float leadIn = Mathf.Min(rampUp, Mathf.Max(0f, cue.Start));





				bool neutral = EmotionVocabulary.IsNeutral(cue.Emotion);



				int emotionOrdinal = neutral
					? -1
					: _cueProcessor.InternEmotion(cue.Emotion);

				var mappings = neutral ? null : ResolveCueMappings(cue.Emotion);
				float envelopeLeadIn = leadIn;
				float envelopeRampDown = rampDown;
				if (mappings != null)
					FoldedEnvelopeExtents(mappings, rampUp, rampDown, cue.Start,
						out envelopeLeadIn, out envelopeRampDown);

				_cueFrames[i] = new CueFrame
				{
					RampUp = rampUp,
					RampDown = rampDown,
					EnvelopeLeadIn = envelopeLeadIn,
					EnvelopeRampDown = envelopeRampDown,
					EffDuration = effDuration,
					WindowStart = cue.Start - Mathf.Max(leadIn, envelopeLeadIn),
					EmotionOrdinal = emotionOrdinal,
					Neutral = neutral,
				};
			}
		}





		private bool EvaluateSource(EmotionCueSource source, float evalTime, int requestOrdinal)
		{
			source.InPerformance = false;

			var data = source.Cues;
			if (data == null || data.Cues == null || data.Cues.Length == 0 || Library == null)
				return false;

			var cues = data.Cues;
			bool anyLive = false;







			float performanceStart = float.MaxValue;
			float performanceEnd = float.MinValue;
			var stagger = source.IgnoreSecondaryStagger
				? SecondaryTimingStrategy.None
				: _secondaryTimingStrategy;



			float minDur = source.ExemptFromMinCueDuration ? 0f : MinCueDuration;

			ResolveCueFrames(cues, minDur);
			_moodCopies.BeginRequest();



			bool leavesAtFall = source.FeedsResidual && source.LeavesResidualAtFall;
			bool allFalling = true;
			bool anyReached = false;

			for (int i = 0; i < cues.Length; i++)
			{
				var cue = cues[i];
				var frame = _cueFrames[i];
				float effDuration = frame.EffDuration;
				float envelopeLeadIn = frame.EnvelopeLeadIn;
				float envelopeRampDown = frame.EnvelopeRampDown;
				float windowStart = frame.WindowStart;


				var mappings = frame.Neutral ? null : ResolveCueMappings(cue.Emotion);



				if (source.Draining && windowStart > source.DrainStopTime) continue;



				if (leavesAtFall && windowStart < source.PlayableEnd - PlayableEndTolerance)
				{
					anyReached = true;
					if (evalTime < cue.Start + effDuration) allFalling = false;
				}





				float supportEnd = cue.Start + Mathf.Max(effDuration, MaxStaggerOffset(effDuration, stagger))
					+ Mathf.Max(frame.RampDown, envelopeRampDown);

				if (evalTime <= supportEnd) anyLive = true;
				if (mappings != null && mappings.Length > 0)
				{
					if (windowStart < performanceStart) performanceStart = windowStart;
					if (supportEnd > performanceEnd) performanceEnd = supportEnd;
				}
				if (evalTime < windowStart || evalTime > supportEnd) continue;

				_activeCueDisplayCount++;
				TrackDominantContribution(cue, evalTime, envelopeLeadIn, envelopeRampDown, effDuration);
				RecordSourceReadout(source, cue, evalTime, windowStart, supportEnd,
					envelopeLeadIn, envelopeRampDown, effDuration);

				var masterEnvelope = new EmotionEnvelope { rampUp = frame.RampUp, rampDown = frame.RampDown };


				EmotionEnvelope? referenceEnvelope = null;
				if (mappings != null && mappings.Length > 0)
					referenceEnvelope = SplitReferenceEnvelope(cue.Emotion, Library);
				float referenceHold = SplitReferenceHold;

				for (int m = 0; mappings != null && m < mappings.Length; m++)
				{
					var mapping = mappings[m];

					var schedule = EmotionExpressionScheduleResolver.Resolve(
						mapping, masterEnvelope, cue.Start, cue.Duration, minDur,
						stagger, _secondaryStaggerFraction, _secondaryEmoteDelay,
						_primaryIntensityThreshold, TimingModeFallbacks, _staggerRiseFromLeadIn,
						EnvelopeComputer.ResolveExpressionEnvelope(mapping.recipe, ExpressionLibrary),
						_expressionRampMode, referenceEnvelope, referenceHold);

					if (schedule.StartTime > evalTime) continue;
					if (source.Draining && schedule.StartTime > source.DrainStopTime) continue;

					var envelope = new EmotionCueProcessor.EnvelopeSpec
					{
						StartTime = schedule.StartTime,
						DurOn = Mathf.Max(0f, schedule.RampUp),
						DurHold = Mathf.Max(0f, schedule.DurHold),
						DurOff = Mathf.Max(0f, schedule.RampDown),
						TargetFrac = mapping.intensity * cue.Intensity * source.Weight,
						RampUpSplitTime = schedule.RampUpSplitTime,
						RampUpSplit = schedule.RampUpSplit,
						RampUpSplitOffset = schedule.RampUpSplitOffset,
						RampDownSplitTime = schedule.RampDownSplitTime,
						RampDownSplit = schedule.RampDownSplit,
						RampDownSplitOffset = schedule.RampDownSplitOffset,
					};




					string easingUp = EnvelopeComputer.ResolveEasing(_rampUpEasingOverride,
						mapping.rampUpEasing, mapping.recipe, ExpressionLibrary,
						_rampUpEasingFallback, true);
					string easingDown = EnvelopeComputer.ResolveEasing(_rampDownEasingOverride,
						mapping.rampDownEasing, mapping.recipe, ExpressionLibrary,
						_rampDownEasingFallback, false);



					_cueProcessor.ContributeEnvelope(mapping.recipe, envelope, evalTime,
						easingUp, easingDown, requestOrdinal, frame.EmotionOrdinal,
						mapping.intensity * cue.Intensity, cue.Intensity,
						mapping.intensity, source.Weight,
						source.EmotionBlendOverride, source.RepeatBlendOverride, (ushort)i);
				}

				FeedMood(cues, i, source.Weight, evalTime);
			}

			_moodCopies.EndRequest(source.RepeatBlendOverride, source.EmotionBlendOverride);
			source.InPerformance = evalTime >= performanceStart && evalTime <= performanceEnd;

			if (leavesAtFall && anyReached && allFalling) FeedResidualFromEndedSource(source);
			return anyLive;
		}




		internal static EmotionEnvelope SplitReferenceEnvelope(string emotion, EmotionLibrary library)
		{
			return new EmotionEnvelope
			{
				rampUp = EnvelopeComputer.ResolveRamp(EmotionCueData.RampUnspecified, emotion, library,
					DefaultRampUpSeconds, DefaultRampDownSeconds, true),
				rampDown = EnvelopeComputer.ResolveRamp(EmotionCueData.RampUnspecified, emotion, library,
					DefaultRampUpSeconds, DefaultRampDownSeconds, false),
			};
		}


		internal float SplitReferenceHold =>
			Mathf.Max(EmotionExpressionScheduleResolver.ReferenceHoldSeconds, MinCueDuration);



		private void ResolveCueRamps(in ParsedEmotionCue cue, out float rampUp, out float rampDown)
		{
			EnvelopeComputer.ResolveCueRamps(cue, _libraryRuntime, _defaultRampUp, _defaultRampDown,
				out rampUp, out rampDown);
		}


		private float MaxStaggerOffset(float effectiveDuration, SecondaryTimingStrategy strategy)
		{
			switch (strategy)
			{
				case SecondaryTimingStrategy.Proportional:
					return _secondaryStaggerFraction * effectiveDuration;
				case SecondaryTimingStrategy.TimeAbsolute:
					return _secondaryEmoteDelay;
				default:
					return 0f;
			}
		}






		private void FoldedEnvelopeExtents(EmotionRecipeReference[] mappings,
			float masterRampUp, float masterRampDown, float cueStart,
			out float envelopeLeadIn, out float envelopeRampDown)
		{
			float widestUp = 0f;
			float widestDown = 0f;

			for (int m = 0; m < mappings.Length; m++)
			{
				var expr = EnvelopeComputer.ResolveExpressionEnvelope(mappings[m].recipe, ExpressionLibrary);





				bool insetUp = mappings[m].hasTiming && mappings[m].start > 0f
					&& mappings[m].rampUp < 0f;
				if (!insetUp)
				{
					float up = EmotionExpressionScheduleResolver.FoldRamp(
						expr.rampUp, masterRampUp, _expressionRampMode);




					if (mappings[m].hasTiming && mappings[m].rampUp >= 0f && masterRampUp > up)
						up = masterRampUp;

					if (up > widestUp) widestUp = up;
				}

				bool insetDown = mappings[m].hasTiming && mappings[m].end < 1f
					&& mappings[m].rampDown < 0f;
				if (!insetDown)
				{
					float down = EmotionExpressionScheduleResolver.FoldRamp(
						expr.rampDown, masterRampDown, _expressionRampMode);

					if (mappings[m].hasTiming && mappings[m].rampDown >= 0f && masterRampDown > down)
						down = masterRampDown;

					if (down > widestDown) widestDown = down;
				}
			}

			envelopeLeadIn = Mathf.Min(widestUp, Mathf.Max(0f, cueStart));
			envelopeRampDown = widestDown;
		}

		[HyponychiumAscus(ballotadeMarbling)] private const string s_arcturusTauonRhumb = "These sources belong to their author, Christos Nasioutzikis.";




		private EmotionRecipeReference[] ResolveCueMappings(string emotion)
		{
			if (_activeEmotionSource == EmotionSource.Solid)
			{
				_solidResolveScratch[0] = new EmotionRecipeReference
				{
					recipe = emotion,
					intensity = 1f,
					hasTiming = false,
				};
				return _solidResolveScratch;
			}

			return Library.GetEmotesForEmotion(emotion);
		}




		private static float MasterTrapezoidProgress(float evalTime, float cueStart,
			float leadIn, float rampDown, float effDuration)
		{
			if (evalTime < cueStart)
				return leadIn > 0f ? Mathf.Clamp01((evalTime - (cueStart - leadIn)) / leadIn) : 1f;
			if (evalTime <= cueStart + effDuration)
				return 1f;
			return rampDown > 0f
				? Mathf.Clamp01(1f - (evalTime - (cueStart + effDuration)) / rampDown)
				: 0f;
		}




		private void TrackDominantContribution(in ParsedEmotionCue cue, float evalTime,
			float leadIn, float rampDown, float effDuration)
		{
			float progress = MasterTrapezoidProgress(evalTime, cue.Start, leadIn, rampDown, effDuration);

			float score = cue.Intensity * progress;
			if (_hasDominant && score <= _dominantScore) return;

			_hasDominant = true;
			_dominantScore = score;
			_dominantEmotion = cue.Emotion;
			_dominantIntensity = cue.Intensity;
		}








		private void PublishBlendedAxes()
		{
			_blendedAgitation = Mathf.Clamp01(_cueLaneAgitationSum);
			_blendedExcitement = Mathf.Clamp01(_cueLaneExcitementSum);
			_blendedAwkwardness = Mathf.Clamp01(_cueLaneAwkwardnessSum);
		}
	}
}
