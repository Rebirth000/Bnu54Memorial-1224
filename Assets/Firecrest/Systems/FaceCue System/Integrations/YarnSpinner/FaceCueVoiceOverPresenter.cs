// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	/// <summary>
	/// Plays the voice of each line a Yarn Spinner Dialogue Runner presents, so the speaking FaceCue character's mouth
	/// follows it. Use it in place of Yarn Spinner's own Voice Over presenter.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Yarn Spinner's Voice Over presenter plays its lines in a way FaceCue cannot follow, so with it no mouth moves. This
	/// presenter plays them so the speaker's mouth follows, and otherwise behaves as Yarn Spinner's does: the same five
	/// settings, the same waits before and after a line, the same fade when a line is skipped, and the same request for the
	/// next line when the voice ends.
	/// </para>
	/// <para>
	/// Put it in the Dialogue Runner's list of presenters instead of Yarn Spinner's Voice Over presenter, never beside it,
	/// or every line plays twice. The Integration Manager's Replace button and the component's context menu swap one for the
	/// other with every setting kept. The swap is made in the editor: a runner created while the game runs takes it through
	/// the prefab it is made from.
	/// </para>
	/// <para>
	/// Listed first, it also takes FaceCue's tags out of each line and choice before the presenters after it show them, as
	/// the Integration Manager's <see cref="FaceCueYarnSpinnerIntegrationManager.CleanShownText"/> sets.
	/// </para>
	/// <para>
	/// The scene needs a <see cref="FaceCueYarnSpinnerIntegrationManager"/>, which decides where each line plays and which
	/// character's mouth follows it. Without one, lines play on this presenter's Audio Source and no mouth moves.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager"/>
	/// <seealso cref="FaceCueYarnSpinnerBridge"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Voice Over Presenter")]
	public class FaceCueVoiceOverPresenter : DialoguePresenterBase
	{

		internal const string MatchedYarnVersion = "3.3.2";

		/// <summary>
		/// Whether the presenter asks the Dialogue Runner for the next line as soon as a line's voice has finished.
		/// </summary>
		/// <remarks>
		/// A line with no voice asks at once. Off, the line stays until something else moves the dialogue on, such as
		/// the player.
		/// </remarks>
		[Tooltip("Moves the dialogue on to the next line as soon as a line's voice has finished.\n\n" +
		         "Off, the line stays until something else moves the dialogue on, such as the player.")]
		public bool endLineWhenVoiceoverComplete = true;

		/// <summary>
		/// How long, in seconds, the voice takes to fade out when its line is cut short, such as when the player skips it.
		/// </summary>
		[Tooltip("How long the voice takes to fade out when its line is cut short, such as when the player skips it.")]
		public float fadeOutTimeOnLineFinish = 0.05f;

		/// <summary>
		/// How long, in seconds, the presenter waits after a line starts before its voice plays.
		/// </summary>
		[Tooltip("How long to wait after a line starts before its voice plays.")]
		public float waitTimeBeforeLineStart;

		/// <summary>
		/// How long, in seconds, the presenter waits after a line's voice ends before the line counts as delivered.
		/// </summary>
		/// <remarks>Skipped when the line is cut short.</remarks>
		[Tooltip("How long to wait after a line's voice ends before moving on.\n\n" +
		         "Skipped when the line is cut short.")]
		public float waitTimeAfterLineComplete;

		/// <summary>
		/// The presenter's own Audio Source, where its lines play unless they play on the speaking character's own.
		/// </summary>
		/// <remarks>
		/// When it is empty as the game starts, the presenter adds one to its object, heard the same wherever the listener
		/// stands. Where each line plays is set by the Integration Manager's Lines Play On, and by each character's bridge.
		/// </remarks>
		[Tooltip("The Audio Source the voice plays on when it doesn't play on the character's own.\n\n" +
		         "Leave it empty to add one as the game starts, heard the same wherever the listener stands.")]
		public AudioSource? audioSource;

#if FACECUE_YARN_SPINNER_BEFORE_3_1
		/// <summary>
		/// The Dialogue Runner this presenter belongs to. Left empty, the presenter finds the runner that lists it.
		/// </summary>
		/// <remarks>Yarn Spinner 3.0 only, where a line does not say which runner presents it.</remarks>
		[Tooltip("The Dialogue Runner this presenter belongs to.\n\n" +
		         "Leave it empty to use the runner that lists this presenter.")]
		public DialogueRunner? dialogueRunner;
#endif

		[Tooltip("What this Dialogue Runner plays.\n\n" +
		         "Conversation: a conversation, from the dialogue's start to its end.\n" +
		         "Barks: one-off lines outside a conversation, such as a remark in passing.")]
		[SerializeField] private YarnRunnerPlays _runnerPlays = YarnRunnerPlays.Conversation;


		private readonly List<string> _optionLineIds = new List<string>();
		private DialogueRunner? _runner;
		private YarnVoiceLine? _playing;
		private bool _lineChosen;

		/// <summary>
		/// What the Dialogue Runner this presenter belongs to plays: a conversation, or barks.
		/// </summary>
		/// <remarks>
		/// Read when each line starts. The Integration Manager's Mouth Priority can put a conversation's lines ahead of
		/// barks, and a bark's facts say it is one.
		/// </remarks>
		public YarnRunnerPlays RunnerPlays
		{
			get => _runnerPlays;
			set => _runnerPlays = value;
		}

		/// <summary>
		/// The Dialogue Runner this presenter last presented a line for, or null before its first line.
		/// </summary>
		public DialogueRunner? Runner => _runner;

		/// <summary>
		/// Adds the presenter's own Audio Source when none is assigned. A presenter derived from this one that has its own
		/// <c>Awake</c> calls this one.
		/// </summary>
		protected virtual void Awake()
		{
			if (audioSource != null) return;
			audioSource = gameObject.AddComponent<AudioSource>();

			audioSource.spatialBlend = 0f;
		}

		private void Reset()
		{
			if (audioSource == null) audioSource = GetComponentInChildren<AudioSource>();
		}

		/// <summary>
		/// Lets the Integration Manager release the characters this presenter's lines hold. A presenter derived from this
		/// one that has its own <c>OnDisable</c> calls this one.
		/// </summary>
		protected virtual void OnDisable()
		{
			FaceCueYarnSpinnerIntegrationManager.Active?.PresenterDisabled(this);
		}



		/// <summary>
		/// Plays the voice of a line. Called by the Dialogue Runner, never by your own code.
		/// </summary>
		/// <param name="line">The line the runner presents.</param>
		/// <param name="token">The runner's token for moving on from the line.</param>
		/// <returns>A task that completes once the voice and the wait after it are over, or the line is cut short.</returns>
		public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
		{

			FaceCueYarnSpinnerIntegrationManager.CleanShownLine(line, _runnerPlays == YarnRunnerPlays.Barks, this);
			DialogueRunner? runner = RunnerOf(line);
			if (runner != null) _runner = runner;
			bool chosenOption = TakeChosenOption(line.TextID);
			bool voiced = HasVoice(line);
			FaceCueYarnSpinnerIntegrationManager.LineStartedFor(this, runner, line, voiced, chosenOption);

			if (!voiced)
			{
				if (!FaceCueYarnSpinnerIntegrationManager.VoiceMayPlayElsewhere(this, line))
					YarnSpinnerRuntimeChecks.WarnLineWithoutVoice(this, line.TextID);
				if (endLineWhenVoiceoverComplete && runner != null) RequestNext(runner);
				return;
			}

			AudioSource own = OwnSource;

			if (own.isPlaying) own.Stop();

			if (waitTimeBeforeLineStart > 0f)
				await YarnTask.Delay(TimeSpan.FromSeconds(waitTimeBeforeLineStart), NextToken(token)).SuppressCancellationThrow();
			if (!DialogueRunner.IsInPlaymode) return;

			_lineChosen = chosenOption;
			bool live;
			try
			{
				live = await PlayVoiceAsync(line, token);
			}
			finally
			{

				FaceCueYarnSpinnerIntegrationManager.VoiceEndedFor(this, line);
			}
			if (!live) return;

			if (!IsNextRequested(token) && waitTimeAfterLineComplete > 0f)
				await YarnTask.Delay(TimeSpan.FromSeconds(waitTimeAfterLineComplete), NextToken(token)).SuppressCancellationThrow();
			if (!DialogueRunner.IsInPlaymode) return;

			if (endLineWhenVoiceoverComplete && runner != null) RequestNext(runner);
		}

		/// <summary>
		/// Whether a line has a voice this presenter plays.
		/// </summary>
		/// <param name="line">The line the runner presents.</param>
		/// <returns>True when the line's asset is an audio clip, or gives one.</returns>
		/// <remarks>
		/// Override it, with <see cref="PlayVoiceAsync"/>, in a presenter that plays its lines' voices another way, such as
		/// through FMOD. A line with no voice moves on at once when <see cref="endLineWhenVoiceoverComplete"/> is on, and
		/// its speaker is told it speaks it without a voice of its own.
		/// </remarks>
		protected virtual bool HasVoice(LocalizedLine line) => ClipOf(line) != null;

		/// <summary>
		/// Plays a line's voice, and completes once it has ended or the line is cut short.
		/// </summary>
		/// <param name="line">The line the runner presents, one <see cref="HasVoice"/> said has a voice.</param>
		/// <param name="token">The runner's token for moving on from the line.</param>
		/// <returns>A task giving false when play mode ended partway, true otherwise.</returns>
		/// <remarks>
		/// <para>
		/// This presenter plays the line's audio clip where the Integration Manager's Lines Play On says, so the speaker's
		/// mouth follows it. Override it, with <see cref="HasVoice"/>, to play the voice another way, such as an FMOD event,
		/// and have the mouth follow it through the voice source the character's Speaker Context watches, such as FaceCue's
		/// FMOD Bridge. Return once the voice is over, or soon after the token asks for the next line.
		/// </para>
		/// <para>
		/// The waits before and after the voice, the request for the next line, and telling FaceCue the voice ended stay
		/// with this presenter.
		/// </para>
		/// </remarks>
		protected virtual async YarnTask<bool> PlayVoiceAsync(LocalizedLine line, LineCancellationToken token)
		{
			AudioClip? clip = ClipOf(line);
			if (clip == null) return DialogueRunner.IsInPlaymode;
			return await PlayClip(line, RunnerOf(line), clip, _lineChosen, token);
		}


		private async YarnTask<bool> PlayClip(LocalizedLine line, DialogueRunner? runner, AudioClip clip, bool chosenOption,
			LineCancellationToken token)
		{
			YarnVoiceLine voice = FaceCueYarnSpinnerIntegrationManager.BeginVoice(this, runner, line, clip, chosenOption);
			_playing = voice;
			try
			{
				AudioSource source = voice.Source;
				if (!voice.Silenced)
				{
					source.clip = clip;
					source.Play();
					await YarnTask.WaitUntil(() => source == null || source.isPlaying, NextToken(token)).SuppressCancellationThrow();
					if (!DialogueRunner.IsInPlaymode) return false;

					await YarnTask.WaitUntil(() => !Holds(source, clip), NextToken(token)).SuppressCancellationThrow();
					if (!DialogueRunner.IsInPlaymode) return false;

					if (Holds(source, clip) && IsNextRequested(token)) await FadeOut(source, clip);
					if (source != null && ReferenceEquals(source.clip, clip)) source.Stop();
				}

				if (voice.SilentFor > 0f) await WaitSilently(voice.SilentFor, token);
				return DialogueRunner.IsInPlaymode;
			}
			finally
			{
				FaceCueYarnSpinnerIntegrationManager.EndVoice(voice);
				if (ReferenceEquals(_playing, voice)) _playing = null;
			}
		}



		private async YarnTask FadeOut(AudioSource source, AudioClip clip)
		{
			float start = source.volume;
			float t = 0f;
			while (source != null && source.volume != 0f && ReferenceEquals(source.clip, clip))
			{
				t += Time.unscaledDeltaTime / fadeOutTimeOnLineFinish;
				source.volume = Mathf.Lerp(start, 0f, t);
				await YarnTask.Yield();
			}
			if (source != null) source.volume = start;
		}


		private static async YarnTask WaitSilently(float seconds, LineCancellationToken token)
		{
			float left = seconds;
			while (left > 0f && !IsNextRequested(token) && DialogueRunner.IsInPlaymode)
			{
				await YarnTask.Yield();
				left -= Time.unscaledDeltaTime;
			}
		}

		private static bool Holds(AudioSource source, AudioClip clip) =>
			source != null && source.isPlaying && ReferenceEquals(source.clip, clip);

		private static AudioClip? ClipOf(LocalizedLine line)
		{
			if (line.Asset is AudioClip clip) return clip;
			if (line.Asset is IAssetProvider provider && provider.TryGetAsset(out AudioClip? provided)) return provided;
			return null;
		}

		internal AudioSource OwnSource
		{
			get
			{

				if (audioSource == null) Awake();
				return audioSource!;
			}
		}



		private YarnTask<DialogueOption?> OptionsShown(DialogueOption[] options)
		{
			FaceCueYarnSpinnerIntegrationManager.CleanShownOptions(options, this);
			FaceCueYarnSpinnerIntegrationManager.OptionsShownFor(this, KnownRunner(), options);
			_optionLineIds.Clear();
			for (int i = 0; i < options.Length; i++)
				if (options[i] != null) _optionLineIds.Add(options[i].Line.TextID);
			return DialogueRunner.NoOptionSelected;
		}


		private bool TakeChosenOption(string lineId)
		{
			bool chosen = _optionLineIds.Contains(lineId);
			_optionLineIds.Clear();
			return chosen;
		}



		private void DialogueStarted()
		{
			_optionLineIds.Clear();
			FaceCueYarnSpinnerIntegrationManager.DialogueStartedFor(this, KnownRunner());
		}

		private void DialogueCompleted()
		{
			FaceCueYarnSpinnerIntegrationManager.DialogueCompletedFor(this);
			_optionLineIds.Clear();

			OwnSource.Stop();
			YarnVoiceLine? playing = _playing;
			if (playing != null && playing.Sounding) playing.Source.Stop();
		}



		private DialogueRunner? RunnerOf(LocalizedLine line)
		{
#if FACECUE_YARN_SPINNER_BEFORE_3_1
			if (dialogueRunner == null) dialogueRunner = FindListingRunner();
			return dialogueRunner;
#else
			return line.Source as DialogueRunner;
#endif
		}


		private DialogueRunner? KnownRunner()
		{
#if FACECUE_YARN_SPINNER_BEFORE_3_1
			if (dialogueRunner != null) return dialogueRunner;
#endif
			if (_runner == null) _runner = FindListingRunner();
			return _runner;
		}


		private DialogueRunner? FindListingRunner()
		{
#if UNITY_6000_6_OR_NEWER
			DialogueRunner[] runners = FindObjectsByType<DialogueRunner>();
#elif UNITY_2023_1_OR_NEWER
			DialogueRunner[] runners = FindObjectsByType<DialogueRunner>(FindObjectsSortMode.None);
#else
			DialogueRunner[] runners = FindObjectsOfType<DialogueRunner>();
#endif
			for (int i = 0; i < runners.Length; i++)
				foreach (DialoguePresenterBase? presenter in runners[i].DialoguePresenters)
					if (ReferenceEquals(presenter, this)) return runners[i];
			return null;
		}

#if FACECUE_YARN_SPINNER_BEFORE_3_1
		private static CancellationToken NextToken(LineCancellationToken token) => token.NextLineToken;

		/// <summary>
		/// Whether the Dialogue Runner has asked to move on from the line, read the same way on every Yarn Spinner release the
		/// presenter supports.
		/// </summary>
		/// <param name="token">The runner's token for the line.</param>
		/// <returns>True once the next line is asked for, such as when the player skips this one.</returns>
		protected static bool IsNextRequested(LineCancellationToken token) => token.IsNextLineRequested;

		private static void RequestNext(DialogueRunner runner) => runner.RequestNextLine();

		/// <summary>Records the options a Dialogue Runner shows, and chooses none. Called by the runner.</summary>
		/// <param name="dialogueOptions">The options shown.</param>
		/// <param name="cancellationToken">The runner's token for the option set.</param>
		/// <returns>No selection: the runner's options presenter is the one that chooses.</returns>
		public override YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions,
			CancellationToken cancellationToken) => OptionsShown(dialogueOptions);
#else
		private static CancellationToken NextToken(LineCancellationToken token) => token.NextContentToken;

		/// <summary>
		/// Whether the Dialogue Runner has asked to move on from the line, read the same way on every Yarn Spinner release the
		/// presenter supports.
		/// </summary>
		/// <param name="token">The runner's token for the line.</param>
		/// <returns>True once the next line is asked for, such as when the player skips this one.</returns>
		protected static bool IsNextRequested(LineCancellationToken token) => token.IsNextContentRequested;

#if FACECUE_YARN_SPINNER_BEFORE_3_3
		private static void RequestNext(DialogueRunner runner) => runner.RequestNextLine();
#else
		private static void RequestNext(DialogueRunner runner) => runner.RequestNextContent();
#endif

		/// <summary>Records the options a Dialogue Runner shows, and chooses none. Called by the runner.</summary>
		/// <param name="dialogueOptions">The options shown.</param>
		/// <param name="cancellationToken">The runner's token for the option set.</param>
		/// <returns>No selection: the runner's options presenter is the one that chooses.</returns>
		public override YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions,
			LineCancellationToken cancellationToken) => OptionsShown(dialogueOptions);
#endif

#if FACECUE_YARN_SPINNER_BEFORE_3_3
		/// <summary>Called by the Dialogue Runner as its dialogue starts.</summary>
		/// <returns>A completed task.</returns>
		public override YarnTask OnDialogueStartedAsync()
		{
			DialogueStarted();
			return YarnTask.CompletedTask;
		}

		/// <summary>Stops this presenter's voice as the Dialogue Runner's dialogue ends. Called by the runner.</summary>
		/// <returns>A completed task.</returns>
		public override YarnTask OnDialogueCompleteAsync()
		{
			DialogueCompleted();
			return YarnTask.CompletedTask;
		}
#else
		/// <summary>Called by the Dialogue Runner as its dialogue starts.</summary>
		/// <param name="token">The runner's token for the dialogue.</param>
		/// <returns>A completed task.</returns>
		public override YarnTask OnDialogueStartedAsync(CancellationToken token)
		{
			DialogueStarted();
			return YarnTask.CompletedTask;
		}

		/// <summary>Stops this presenter's voice as the Dialogue Runner's dialogue ends. Called by the runner.</summary>
		/// <param name="token">The runner's token for the dialogue.</param>
		/// <returns>A completed task.</returns>
		public override YarnTask OnDialogueCompleteAsync(CancellationToken token)
		{
			DialogueCompleted();
			return YarnTask.CompletedTask;
		}

		/// <summary>
		/// Notes which Dialogue Runner runs a FaceCue command, so the command can read that runner's dialogue. Called by the
		/// runner before it runs each command, never by your own code.
		/// </summary>
		/// <param name="command">The command the runner is about to run.</param>
		/// <param name="cancellationToken">The runner's token for the command.</param>
		/// <returns>A completed task: the runner does not wait on this presenter.</returns>
		public override YarnTask RunCommand(Yarn.Command command, LineCancellationToken cancellationToken)
		{
			FaceCueYarnSpinnerIntegrationManager.CommandArrived(KnownRunner(), command.Text, cancellationToken.NextContentToken);
			return YarnTask.CompletedTask;
		}
#endif
	}
}
#endif
