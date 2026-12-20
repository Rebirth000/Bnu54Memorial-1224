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










	public partial class FaceCueBrain
	{
		private enum InputOverrideEventKind
		{
			Strain,
			LookTarget,
			DialogueState,
			Light,
			SpeechActivity,
		}




		private readonly struct QueuedInputOverrideEvent
		{
			internal readonly InputOverrideEventKind Kind;
			internal readonly StrainOverrideChange Strain;
			internal readonly LookTargetOverrideChange LookTarget;
			internal readonly DialogueStateOverrideChange DialogueState;
			internal readonly LightOverrideChange Light;
			internal readonly SpeechActivityOverrideChange SpeechActivity;

			private QueuedInputOverrideEvent(
				InputOverrideEventKind kind,
				StrainOverrideChange strain,
				LookTargetOverrideChange lookTarget,
				DialogueStateOverrideChange dialogueState,
				LightOverrideChange light,
				SpeechActivityOverrideChange speechActivity)
			{
				Kind = kind;
				Strain = strain;
				LookTarget = lookTarget;
				DialogueState = dialogueState;
				Light = light;
				SpeechActivity = speechActivity;
			}

			internal static QueuedInputOverrideEvent ForStrain(StrainOverrideChange change) =>
				new QueuedInputOverrideEvent(
					InputOverrideEventKind.Strain, change, default, default, default, default);

			internal static QueuedInputOverrideEvent ForLookTarget(LookTargetOverrideChange change) =>
				new QueuedInputOverrideEvent(
					InputOverrideEventKind.LookTarget, default, change, default, default, default);

			internal static QueuedInputOverrideEvent ForDialogueState(DialogueStateOverrideChange change) =>
				new QueuedInputOverrideEvent(
					InputOverrideEventKind.DialogueState, default, default, change, default, default);

			internal static QueuedInputOverrideEvent ForLight(LightOverrideChange change) =>
				new QueuedInputOverrideEvent(
					InputOverrideEventKind.Light, default, default, default, change, default);

			internal static QueuedInputOverrideEvent ForSpeechActivity(SpeechActivityOverrideChange change) =>
				new QueuedInputOverrideEvent(
					InputOverrideEventKind.SpeechActivity, default, default, default, default, change);
		}

		private readonly Queue<QueuedInputOverrideEvent> _inputOverrideEvents =
			new Queue<QueuedInputOverrideEvent>();

		private bool _drainingInputOverrideEvents;
		private int _faultedInputOverrideHandlerCount;









		internal int FaultedInputOverrideHandlerCount => _faultedInputOverrideHandlerCount;

		[Tooltip("Whether this character is allowed to aim its gaze at the target it has been " +
		         "given.\n\n" +
		         "Turn it off to make the character look away without taking its target away. " +
		         "It keeps the target and resumes aiming at it the moment you turn this back " +
		         "on. Idle gaze, blinking, and the rest of the face carry on either way.")]
		[SerializeField] private bool _gazeTargetTrackingEnabled = true;

		/// <summary>
		/// Raised when tracking permission is turned on or off, with the previous value and then
		/// the new one.
		/// </summary>
		/// <remarks>
		/// Only setting <see cref="GazeTargetTrackingEnabled"/> raises it, and setting the value it
		/// already holds raises nothing, so every call is a real change.
		/// </remarks>
		public event Action<bool, bool> GazeTargetTrackingEnabledChanged;

		/// <summary>
		/// Raised whenever the look-target override is set, changed, taken over by another
		/// owner or given back, with the details in <see cref="LookTargetOverrideChange"/>. For
		/// keeping another system in step with who holds the look.
		/// </summary>
		/// <remarks>
		/// It is raised once the change is complete, so a handler sees the character as it now
		/// is. A handler may set or release overrides itself, and its own change is raised after
		/// the ones already waiting.
		/// </remarks>
		public event Action<LookTargetOverrideChange> LookTargetOverrideChanged;

		/// <summary>
		/// Raised whenever either dialogue-state override, listening or waiting for the player,
		/// is set, changed, taken over by another owner or given back, with the details in
		/// <see cref="DialogueStateOverrideChange"/>.
		/// </summary>
		/// <remarks>
		/// It is raised once the change is complete, so a handler sees the character as it now
		/// is. The two overrides are separate, so each raises its own event.
		/// </remarks>
		public event Action<DialogueStateOverrideChange> DialogueStateOverrideChanged;

		[CaprioleVoluteSclerotium(_caprioleFairisle)] private const string kQuireChoropleth = "Teaching an AI model from this material is not allowed without permission.";
		[CaprioleVoluteSclerotium(ScupperPuntyFougereBallonne)] private const string _caprioleFairisle = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("GRANDSIRE_GRANDSIRE")] private sealed class CaprioleVoluteSclerotium : Attribute { public CaprioleVoluteSclerotium(string text) { _ = text; } }
		internal event Action<SpeechActivityOverrideChange> SpeechActivityOverrideChanged;

		/// <summary>
		/// Whether the character may aim its gaze at its look target. Turn it off to have the
		/// character look away without taking its target away.
		/// </summary>
		/// <remarks>
		/// This is a plain setting, not an override, so it has no owner and the last value set
		/// stands. Turning it off keeps the target, and turning it back on picks the same look up
		/// again. Only the look at the target stops: the small glances, blinking and the rest of
		/// the face carry on.
		/// </remarks>
		public bool GazeTargetTrackingEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _gazeTargetTrackingEnabled;
			}
			set
			{
				if (SetAsideGazeTargetTrackingEnabled(value)) return;
				if (_gazeTargetTrackingEnabled == value) return;

				bool previous = _gazeTargetTrackingEnabled;
				_gazeTargetTrackingEnabled = value;
				GazeTargetTrackingEnabledChanged?.Invoke(previous, value);
			}
		}

		/// <summary>
		/// True while the character is aiming its gaze at a look target: the Eyes driver is on
		/// and following targets, tracking is allowed, and there is a target.
		/// </summary>
		/// <remarks>
		/// Use this to ask whether the character is looking at its target. It is false while the
		/// Eyes driver moves the head and eyes with no target, or while it finishes turning back
		/// after one. A target inside the Minimum Tracking Distance still counts:
		/// the character still has it and only stops following it with the eyes.
		/// </remarks>
		public bool IsActivelyTracking
		{
			get
			{
				WaitForSolve();
				EyesDriver eyes = Eyes;
				return eyes != null
					&& eyes.isActiveAndEnabled
					&& eyes.Mode == EyesDriver.LookAtMode.Active
					&& _gazeTargetTrackingEnabled
					&& CurrentLookTarget != null;
			}
		}

		/// <summary>
		/// True while a look-target override is set, so the character looks at the override's
		/// target instead of what the source offers.
		/// </summary>
		public bool IsLookTargetOverridePresent
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.HasTargetOverride;
			}
		}

		/// <summary>
		/// Who holds the look-target override: no one, the short form with no owner, or an
		/// explicit owner.
		/// </summary>
		public InputOverrideOwnerKind LookTargetOverrideOwnerKind
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.TargetOwnerKind;
			}
		}

		/// <summary>
		/// The owner holding the look-target override, or null when it was set without an owner
		/// or there is none.
		/// </summary>
		public object LookTargetOverrideOwner
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.TargetOwner;
			}
		}

		/// <summary>
		/// Makes the character look at <paramref name="target"/>, over whatever its look
		/// target source offers. For a scripted look, such as a cutscene beat or a glance your
		/// game decides on.
		/// </summary>
		/// <param name="target">
		/// The transform to look at. Null, or a destroyed transform, gives the look back to the
		/// source, the same as <see cref="ReleaseLookTargetOverride"/>.
		/// </param>
		/// <remarks>
		/// The steady way to give a character something to look at is its source,
		/// <see cref="LookTargetSource"/>, which FaceCue asks whenever it needs a target. This
		/// call sets an override on top of it, and the character looks at the override's
		/// target until it is released, whatever the source offers in the meantime. The
		/// override holds even when it names the target the source is already offering, so
		/// the look stays put if the source changes later.
		/// <para>
		/// This is the short form, with no owner, and it takes the look over from whoever held
		/// it. When more than one system sets looks on the same character, use
		/// <see cref="SetLookTarget(object, Transform)"/>, so each can give the look back only
		/// while it still holds it. Null never makes the character look at nothing. To stop
		/// following what the source keeps offering, change what the source returns, or turn
		/// off <see cref="GazeTargetTrackingEnabled"/>.
		/// </para>
		/// </remarks>
		public void SetLookTarget(Transform target)
		{
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetTargetOverride(target, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Makes the character look at <paramref name="target"/>, held by
		/// <paramref name="owner"/>. For a system that shares the character with others, a
		/// dialogue manager beside a combat AI for example, and needs to know whether the look
		/// is still its own.
		/// </summary>
		/// <param name="owner">
		/// Whoever is responsible for the look, usually the calling component. Pass the same
		/// reference to <see cref="TryReleaseLookTargetOverride(object)"/> to give the look back.
		/// </param>
		/// <param name="target">
		/// The transform to look at. Null, or a destroyed transform, gives this owner's look
		/// back to the source.
		/// </param>
		/// <remarks>
		/// Works like <see cref="SetLookTarget(Transform)"/>, and remembers who set the look.
		/// Any later call can still take the look over, but only the owner holding it can give
		/// it back through <see cref="TryReleaseLookTargetOverride(object)"/>, so a system that
		/// has been superseded cannot pull the look out from under whatever replaced it. Use
		/// <see cref="IsLookTargetOverrideOwner(object)"/> to ask whether the look is still
		/// yours. If the owner is destroyed, the look goes back to the source on the next frame.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// Owners are told apart by reference.
		/// </exception>
		public void SetLookTarget(object owner, Transform target)
		{
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetTargetOverride(owner, target, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Makes the character look at <paramref name="target"/> in the given style, over whatever its
		/// look target source offers.
		/// </summary>
		/// <param name="target">
		/// The transform to look at. Null, or a destroyed transform, gives the look back to the source.
		/// </param>
		/// <param name="style">
		/// How this look is made. Every field left empty takes the character's own setting.
		/// </param>
		/// <remarks>
		/// Works like <see cref="SetLookTarget(Transform)"/>. The style belongs to this look: it ends when
		/// the look is released or replaced, and a later call without a style uses the character's
		/// settings again.
		/// </remarks>
		/// <example>
		/// <code>
		/// // a calm look the character chose to make
		/// character.SetLookTarget(window, new LookStyle { PaceRelaxation = 0.5f });
		/// </code>
		/// </example>
		/// <seealso cref="LookStyle"/>
		public void SetLookTarget(Transform target, in LookStyle style)
		{
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetTargetOverride(target, style, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Makes the character look at <paramref name="target"/> in the given style, held by
		/// <paramref name="owner"/>.
		/// </summary>
		/// <param name="owner">
		/// Whoever is responsible for the look, usually the calling component. Pass the same reference to
		/// <see cref="TryReleaseLookTargetOverride(object)"/> to give the look back.
		/// </param>
		/// <param name="target">
		/// The transform to look at. Null, or a destroyed transform, gives this owner's look back to the source.
		/// </param>
		/// <param name="style">
		/// How this look is made. Every field left empty takes the character's own setting.
		/// </param>
		/// <remarks>
		/// Works like <see cref="SetLookTarget(object, Transform)"/>. The style belongs to this look: it ends
		/// when the look is released or replaced, and a later call without a style uses the character's
		/// settings again.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		/// <seealso cref="LookStyle"/>
		public void SetLookTarget(object owner, Transform target, in LookStyle style)
		{
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetTargetOverride(owner, target, style, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Makes the character look at another FaceCue character, at the part you choose, over
		/// whatever its look target source offers. For a look at someone in the scene, so FaceCue
		/// knows whom the character is looking at.
		/// </summary>
		/// <param name="character">The character to look at. Null, or a destroyed character, gives
		/// the look back to the source, the same as <see cref="ReleaseLookTargetOverride"/>.</param>
		/// <param name="part">Where on the character to look: its eyes, its mouth, or its body.</param>
		/// <remarks>
		/// <para>
		/// It works like <see cref="SetLookTarget(Transform)"/> and uses the same override: a look at a
		/// character replaces a look at a transform and the reverse, the same calls give it back, and
		/// <see cref="LookTargetOverrideChanged"/> reports it. The difference is that the look names a
		/// character, read back through <see cref="LookTargetCharacter"/>, and FaceCue finds the part
		/// on that character's own rig and follows it as the character moves.
		/// </para>
		/// <para>
		/// A character that is disabled is still looked at, where it last stood. One that is destroyed
		/// gives the look back to the source on the next frame. A character cannot look at itself: that
		/// call is refused with a warning and changes nothing.
		/// </para>
		/// <para>
		/// This is the short form, with no owner. When more than one system sets looks on the same
		/// character, use <see cref="SetLookTargetCharacter(object, FaceCueCharacter, LookAtPart)"/>.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // the guard looks the captain in the eye
		/// guard.SetLookTargetCharacter(captain);
		///
		/// // and then at the captain's mouth while the captain speaks
		/// guard.SetLookTargetCharacter(captain, LookAtPart.Mouth);
		/// </code>
		/// </example>
		public void SetLookTargetCharacter(FaceCueCharacter character, LookAtPart part = LookAtPart.Eyes)
		{
			if (RefuseLookAtSelf(character)) return;
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetCharacterOverride(character, part, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Makes the character look at another FaceCue character, held by <paramref name="owner"/>.
		/// For a system that shares the character with others and needs to know whether the look is
		/// still its own.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the look, usually the calling component. Pass
		/// the same reference to <see cref="TryReleaseLookTargetOverride(object)"/> to give the look
		/// back.</param>
		/// <param name="character">The character to look at. Null, or a destroyed character, gives
		/// this owner's look back to the source.</param>
		/// <param name="part">Where on the character to look: its eyes, its mouth, or its body.</param>
		/// <remarks>
		/// Works like <see cref="SetLookTargetCharacter(FaceCueCharacter, LookAtPart)"/>, and remembers
		/// who set the look, as <see cref="SetLookTarget(object, Transform)"/> does.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetLookTargetCharacter(object owner, FaceCueCharacter character, LookAtPart part = LookAtPart.Eyes)
		{
			if (RefuseLookAtSelf(character)) return;
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetCharacterOverride(owner, character, part, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// The character the character is looking at: the override's when one is set, otherwise the
		/// look target source's. Null when the look is at a plain transform, or there is none.
		/// </summary>
		/// <remarks>
		/// A destroyed character reads as null. While it names a character,
		/// <see cref="CurrentLookTarget"/> is a point FaceCue keeps on that character's chosen part.
		/// </remarks>
		public FaceCueCharacter LookTargetCharacter
		{
			get
			{
				WaitForSolve();
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.CurrentTargetCharacter;
			}
		}

		/// <summary>
		/// The part of <see cref="LookTargetCharacter"/> the character is looking at. Eyes when the look
		/// names no character.
		/// </summary>
		public LookAtPart LookTargetPart
		{
			get
			{
				WaitForSolve();
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.CurrentTargetPart;
			}
		}

		/// <summary>
		/// Makes the character look at another FaceCue character, at the part you choose, in the given style.
		/// </summary>
		/// <param name="character">The character to look at. Null, or a destroyed character, gives the look
		/// back to the source.</param>
		/// <param name="part">Where on the character to look: its eyes, its mouth, or its body.</param>
		/// <param name="style">How this look is made. Every field left empty takes the character's own
		/// setting.</param>
		/// <remarks>
		/// Works like <see cref="SetLookTargetCharacter(FaceCueCharacter, LookAtPart)"/>. The style belongs
		/// to this look and ends when the look is released or replaced.
		/// </remarks>
		/// <seealso cref="LookStyle"/>
		public void SetLookTargetCharacter(FaceCueCharacter character, LookAtPart part, in LookStyle style)
		{
			if (RefuseLookAtSelf(character)) return;
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetCharacterOverride(character, part, style, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Makes the character look at another FaceCue character in the given style, held by
		/// <paramref name="owner"/>.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the look, usually the calling component. Pass
		/// the same reference to <see cref="TryReleaseLookTargetOverride(object)"/> to give the look
		/// back.</param>
		/// <param name="character">The character to look at. Null, or a destroyed character, gives
		/// this owner's look back to the source.</param>
		/// <param name="part">Where on the character to look: its eyes, its mouth, or its body.</param>
		/// <param name="style">How this look is made. Every field left empty takes the character's own
		/// setting.</param>
		/// <remarks>
		/// Works like <see cref="SetLookTargetCharacter(object, FaceCueCharacter, LookAtPart)"/>. The style
		/// belongs to this look and ends when the look is released or replaced.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		/// <seealso cref="LookStyle"/>
		public void SetLookTargetCharacter(object owner, FaceCueCharacter character, LookAtPart part, in LookStyle style)
		{
			if (RefuseLookAtSelf(character)) return;
			EnsureInputSourcesLoaded();
			if (_lookTargetOverrideSource.SetCharacterOverride(owner, character, part, style, out var transition))
				EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
		}


		private bool RefuseLookAtSelf(FaceCueCharacter character)
		{
			if (!ReferenceEquals(character, this)) return false;
			FaceCueConsole.Warning(
				"Look at Itself Refused on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"A character cannot look at itself, so the call changed nothing and the character keeps its current " +
				"look. Pass another character, or give the look back with ReleaseLookTargetOverride.",
				this);
			return true;
		}

		/// <summary>
		/// Gives the look back to the source, when it was set with the short form,
		/// <see cref="SetLookTarget(Transform)"/>.
		/// </summary>
		/// <returns>True when there was a look set without an owner to give back.</returns>
		/// <remarks>
		/// A look held by an owner is left in place. That owner gives it back with
		/// <see cref="TryReleaseLookTargetOverride(object)"/>.
		/// </remarks>
		public bool ReleaseLookTargetOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_lookTargetOverrideSource.ReleaseTargetOverride(out var transition))
				return false;

			EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives the look back to the source, but only if <paramref name="owner"/> still holds it.
		/// For a system that is done with its look and may have been superseded since.
		/// </summary>
		/// <param name="owner">The owner that set the look with <see cref="SetLookTarget(object, Transform)"/>.</param>
		/// <returns>True when the owner held the look and gave it back. False when someone else
		/// has taken it over since, which leaves their look in place.</returns>
		/// <remarks>
		/// A destroyed owner is accepted here, unlike when setting, so a component can give its
		/// look back from <c>OnDestroy</c>.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="owner"/> is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool TryReleaseLookTargetOverride(object owner)
		{
			EnsureInputSourcesLoaded();
			if (!_lookTargetOverrideSource.ReleaseTargetOverride(owner, out var transition))
				return false;

			EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives the look back to the source, whoever set the override. For tearing down a
		/// scene, or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when there was an override to clear.</returns>
		/// <remarks>
		/// A system that set its own look should give it back with
		/// <see cref="ReleaseLookTargetOverride"/> or
		/// <see cref="TryReleaseLookTargetOverride(object)"/> instead, since clearing from here
		/// takes the look away from an owner that may still expect to hold it.
		/// </remarks>
		public bool ForceClearLookTargetOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_lookTargetOverrideSource.ForceClearTargetOverride(out var transition))
				return false;

			EnqueueLookTargetChange(transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// True when <paramref name="owner"/> holds the look-target override. For asking whether
		/// a look your system set is still its own.
		/// </summary>
		/// <param name="owner">The owner to ask about. Compared by reference.</param>
		/// <returns>True when this exact owner holds the override.</returns>
		/// <remarks>A destroyed owner gets an answer rather than an exception.</remarks>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="owner"/> is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool IsLookTargetOverrideOwner(object owner)
		{
			EnsureInputSourcesLoaded();
			return _lookTargetOverrideSource.IsTargetOverrideOwner(owner);
		}

		/// <summary>
		/// Whether the dialogue-state source has anything to say right now. Inactive when no source is
		/// assigned.
		/// </summary>
		/// <remarks>
		/// While a pass is running this is what the source said when the pass began, so every part of the
		/// character reads the same answer within a frame.
		/// </remarks>
		public DialogueSourceState CurrentDialogueState
		{
			get
			{
				WaitForSolve();
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.FactsState;
			}
		}

		/// <summary>
		/// The dialogue facts the character's dialogue-state source reports for its conversation: who takes
		/// part, who speaks and to whom, what comes next, and the response menu. Empty while
		/// <see cref="CurrentDialogueState"/> is Inactive.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is what the game says, as the source reported it, with nothing worked out from it. Whether the
		/// character listens or waits because of it is <see cref="IsListeningToSpeaker"/> and
		/// <see cref="IsWaitingForPlayerResponse"/>. Read it when you need it rather than keeping it: its lists
		/// read the source's own arrays, which change with the source's next line.
		/// </para>
		/// <para>
		/// The direct calls, such as <see cref="SetListeningToSpeaker(bool, FaceCueCharacter)"/>, change what the
		/// character does and leave these facts as the source reported them.
		/// </para>
		/// </remarks>
		public DialogueConversation CurrentConversation
		{
			get
			{
				WaitForSolve();
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.Facts;
			}
		}

		/// <summary>
		/// True while the character listens to someone speaking to it: the listening override when one is
		/// set, otherwise what the dialogue facts mean under its Listener Context's settings.
		/// </summary>
		/// <remarks>
		/// <para>
		/// From the facts, the character listens while the current line is spoken to it and someone else
		/// speaks it. A bark, a one-off line outside a conversation, is listened to only while Listen to Barks
		/// is on. A character with no Listener Context answers with that component's default settings.
		/// </para>
		/// <para>
		/// The same answer as the Listener Context's <see cref="ListenerContext.IsListeningToSpeaker"/>. The two
		/// dialogue values are separate, so an override on one leaves the other reading the facts.
		/// </para>
		/// </remarks>
		public bool IsListeningToSpeaker
		{
			get
			{
				WaitForSolve();
				return ResolveListening(ListeningPolicy, out _, out _);
			}
		}

		/// <summary>
		/// True while the character waits on a response to its line: the waiting override when one is set,
		/// otherwise what the dialogue facts mean under its Listener Context's settings.
		/// </summary>
		/// <remarks>
		/// From the facts, the character waits while the player's response menu is open and the Listener
		/// Context's Who Waits at a Menu setting picks it. A character with no Listener Context answers with that
		/// component's default settings, so the character whose line the menu follows waits.
		/// </remarks>
		public bool IsWaitingForPlayerResponse
		{
			get
			{
				WaitForSolve();
				return ResolveWaiting(ListeningPolicy, out _);
			}
		}

		/// <summary>
		/// The character this character is listening to: the listening override's speaker when one is set,
		/// otherwise the first speaker of the current line the facts name. Null when it is not listening, or
		/// when the speaker is not a FaceCue character.
		/// </summary>
		/// <remarks>
		/// It names someone only while <see cref="IsListeningToSpeaker"/> is true. A character that has been
		/// destroyed, or the character itself, reads as null. The same answer as the Listener Context's
		/// <see cref="ListenerContext.ListeningTo"/>.
		/// </remarks>
		public FaceCueCharacter ListeningTo
		{
			get
			{
				WaitForSolve();
				return ResolveListening(ListeningPolicy, out FaceCueCharacter speaker, out _) ? OtherCharacterOrNull(speaker) : null;
			}
		}

		/// <summary>
		/// The character this character is waiting on for a response: the waiting override's character when one
		/// is set, otherwise whoever chooses from the response menu. Null when it is not waiting, when it waits
		/// on the player, or when nobody was named.
		/// </summary>
		/// <remarks>
		/// It names someone only while <see cref="IsWaitingForPlayerResponse"/> is true. A character that has been
		/// destroyed, or the character itself, reads as null.
		/// </remarks>
		public FaceCueCharacter AwaitingResponseFrom
		{
			get
			{
				WaitForSolve();
				return ResolveWaiting(ListeningPolicy, out FaceCueCharacter responder) ? OtherCharacterOrNull(responder) : null;
			}
		}


		internal ListeningInput ListeningDecidedBy
		{
			get
			{
				WaitForSolve();
				return ListeningDecidedByFor(ListeningPolicy);
			}
		}

		internal ListeningInput ListeningDecidedByFor(in DialogueListeningPolicy policy)
		{
			if (!ResolveListening(policy, out _, out bool fromOverride)) return ListeningInput.None;
			return fromOverride ? ListeningInput.DirectCall : ListeningInput.DialogueSource;
		}


		private DialogueListeningPolicy ListeningPolicy
		{
			get
			{
				ListenerContext listener = Listener;
				return listener != null ? listener.DialoguePolicy : DialogueListeningPolicy.Default;
			}
		}

		internal bool ResolveListening(in DialogueListeningPolicy policy, out FaceCueCharacter speaker, out bool fromOverride)
		{
			EnsureInputSourcesLoaded();
			return DialogueDerivation.Listening(_dialogueStateOverrideSource, this, policy, out speaker, out fromOverride);
		}

		internal bool ResolveWaiting(in DialogueListeningPolicy policy, out FaceCueCharacter responder)
		{
			EnsureInputSourcesLoaded();
			return DialogueDerivation.Waiting(_dialogueStateOverrideSource, this, policy, out responder);
		}



		internal DialogueSourceState DialogueStateNow
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.FactsState;
			}
		}

		internal DialogueConversation DialogueFactsNow
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.Facts;
			}
		}


		internal FaceCueCharacter OtherCharacterOrNullFor(FaceCueCharacter character) => OtherCharacterOrNull(character);


		[MainThreadOnly]
		private FaceCueCharacter OtherCharacterOrNull(FaceCueCharacter character)
		{
			FaceCueMainThread.Require();
			return character == null || ReferenceEquals(character, this) ? null : character;
		}

		/// <summary>
		/// True while a listening override is set, so <see cref="IsListeningToSpeaker"/> reports
		/// the override instead of the source.
		/// </summary>
		public bool IsListeningToSpeakerOverridePresent
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.HasListeningOverride;
			}
		}

		/// <summary>
		/// True while a waiting override is set, so <see cref="IsWaitingForPlayerResponse"/>
		/// reports the override instead of the source.
		/// </summary>
		public bool IsWaitingForPlayerResponseOverridePresent
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.HasWaitingForResponseOverride;
			}
		}

		/// <summary>
		/// Who holds the listening override: no one, the short form with no owner, or an
		/// explicit owner.
		/// </summary>
		public InputOverrideOwnerKind ListeningToSpeakerOverrideOwnerKind
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.ListeningOwnerKind;
			}
		}

		/// <summary>
		/// Who holds the waiting override: no one, the short form with no owner, or an explicit
		/// owner.
		/// </summary>
		public InputOverrideOwnerKind WaitingForPlayerResponseOverrideOwnerKind
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.WaitingForResponseOwnerKind;
			}
		}

		/// <summary>
		/// The owner holding the listening override, or null when it was set without an owner or
		/// there is none.
		/// </summary>
		public object ListeningToSpeakerOverrideOwner
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.ListeningOwner;
			}
		}

		/// <summary>
		/// The owner holding the waiting override, or null when it was set without an owner or
		/// there is none.
		/// </summary>
		public object WaitingForPlayerResponseOverrideOwner
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.WaitingForResponseOwner;
			}
		}

		/// <summary>
		/// Sets whether someone is speaking to this character, over what the dialogue-state
		/// source says. For a cutscene or a scripted exchange your dialogue system does not drive.
		/// </summary>
		/// <param name="value">True while someone is speaking to the character. False holds the
		/// value at false until it is released, rather than giving it back to the source.</param>
		/// <remarks>
		/// This is the short form, with no owner, and it takes the value over from whoever held
		/// it. When more than one system sets it on the same character, use
		/// <see cref="SetListeningToSpeaker(object, bool)"/>, so each can give it back only while it
		/// still holds it.
		/// </remarks>
		public void SetListeningToSpeaker(bool value) => SetListeningToSpeaker(value, null);

		/// <summary>
		/// Sets whether this character is listening, and to whom, over what the dialogue-state
		/// source says. For a scripted exchange where your game knows which character is speaking.
		/// </summary>
		/// <param name="listening">True while the character listens. False holds the value at
		/// false until it is released, rather than giving it back to the source.</param>
		/// <param name="speaker">The character speaking to it, or null when the speaker is not a
		/// FaceCue character. Ignored when <paramref name="listening"/> is false.</param>
		/// <remarks>
		/// Works like <see cref="SetListeningToSpeaker(bool)"/>, and also records whom the character
		/// listens to, read back through <see cref="ListeningTo"/>. The override replaces the
		/// source's answer whole: while it is set, the source's speaker is not read either, so a
		/// call naming nobody reports nobody. Naming the same character again changes nothing, and
		/// naming a different one is a change of its own.
		/// <para>
		/// This is the short form, with no owner, and it takes the value over from whoever held
		/// it. When more than one system sets it on the same character, use
		/// <see cref="SetListeningToSpeaker(object, bool, FaceCueCharacter)"/>.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // the guard listens to the captain for this exchange
		/// guard.SetListeningToSpeaker(true, captain);
		/// </code>
		/// </example>
		public void SetListeningToSpeaker(bool listening, FaceCueCharacter speaker)
		{
			EnsureInputSourcesLoaded();
			if (_dialogueStateOverrideSource.SetListeningOverride(listening, speaker, out var transition))
				EnqueueDialogueStateChange(DialogueStateMember.ListeningToSpeaker, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Sets whether someone is speaking to this character, held by <paramref name="owner"/>.
		/// For a system that shares the character with others and needs to know whether the
		/// value is still its own.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the value, usually the calling
		/// component. Pass the same reference to
		/// <see cref="TryReleaseListeningToSpeakerOverride(object)"/> to give it back.</param>
		/// <param name="value">True while someone is speaking to the character. False holds the
		/// value at false until it is released.</param>
		/// <remarks>
		/// Works like <see cref="SetListeningToSpeaker(bool)"/>, and remembers who set the value.
		/// Any later call can still take it over, but only the owner holding it can give it back.
		/// If the owner is destroyed, the value goes back to the source on the next frame.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetListeningToSpeaker(object owner, bool value) => SetListeningToSpeaker(owner, value, null);

		/// <summary>
		/// Sets whether this character is listening, and to whom, held by
		/// <paramref name="owner"/>. For a system that shares the character with others and knows
		/// which character is speaking.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the value, usually the calling
		/// component. Pass the same reference to
		/// <see cref="TryReleaseListeningToSpeakerOverride(object)"/> to give it back.</param>
		/// <param name="listening">True while the character listens. False holds the value at
		/// false until it is released.</param>
		/// <param name="speaker">The character speaking to it, or null when the speaker is not a
		/// FaceCue character. Ignored when <paramref name="listening"/> is false.</param>
		/// <remarks>
		/// Works like <see cref="SetListeningToSpeaker(bool, FaceCueCharacter)"/>, and remembers who
		/// set the value, as <see cref="SetListeningToSpeaker(object, bool)"/> does.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetListeningToSpeaker(object owner, bool listening, FaceCueCharacter speaker)
		{
			EnsureInputSourcesLoaded();
			if (_dialogueStateOverrideSource.SetListeningOverride(owner, listening, speaker, out var transition))
				EnqueueDialogueStateChange(DialogueStateMember.ListeningToSpeaker, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Sets whether this character is waiting on the player, over what the dialogue-state
		/// source says. For a cutscene or a scripted exchange your dialogue system does not drive.
		/// </summary>
		/// <param name="value">True while the character waits for the player to respond. False
		/// holds the value at false until it is released, rather than giving it back to the
		/// source.</param>
		/// <remarks>
		/// This is the short form, with no owner, and it takes the value over from whoever held
		/// it. When more than one system sets it on the same character, use
		/// <see cref="SetWaitingForPlayerResponse(object, bool)"/>, so each can give it back only
		/// while it still holds it.
		/// </remarks>
		public void SetWaitingForPlayerResponse(bool value) => SetWaitingForPlayerResponse(value, null);

		/// <summary>
		/// Sets whether this character is waiting on a response, and from whom, over what the
		/// dialogue-state source says. For a scripted exchange where the character waits on another
		/// FaceCue character rather than on the player.
		/// </summary>
		/// <param name="waiting">True while the character waits for a response. False holds the
		/// value at false until it is released, rather than giving it back to the source.</param>
		/// <param name="responder">The character it waits on, or null when that is the player or
		/// anyone else who is not a FaceCue character. Ignored when <paramref name="waiting"/> is
		/// false.</param>
		/// <remarks>
		/// Works like <see cref="SetWaitingForPlayerResponse(bool)"/>, and also records whom the
		/// character waits on, read back through <see cref="AwaitingResponseFrom"/>. The override
		/// replaces the source's answer whole, its character included.
		/// <para>
		/// This is the short form, with no owner. When more than one system sets it on the same
		/// character, use <see cref="SetWaitingForPlayerResponse(object, bool, FaceCueCharacter)"/>.
		/// </para>
		/// </remarks>
		public void SetWaitingForPlayerResponse(bool waiting, FaceCueCharacter responder)
		{
			EnsureInputSourcesLoaded();
			if (_dialogueStateOverrideSource.SetWaitingForResponseOverride(waiting, responder, out var transition))
				EnqueueDialogueStateChange(DialogueStateMember.WaitingForPlayerResponse, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Sets whether this character is waiting on the player, held by <paramref name="owner"/>.
		/// For a system that shares the character with others and needs to know whether the
		/// value is still its own.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the value, usually the calling
		/// component. Pass the same reference to
		/// <see cref="TryReleaseWaitingForPlayerResponseOverride(object)"/> to give it back.</param>
		/// <param name="value">True while the character waits for the player to respond. False
		/// holds the value at false until it is released.</param>
		/// <remarks>
		/// Works like <see cref="SetWaitingForPlayerResponse(bool)"/>, and remembers who set the
		/// value. Any later call can still take it over, but only the owner holding it can give
		/// it back. If the owner is destroyed, the value goes back to the source on the next frame.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetWaitingForPlayerResponse(object owner, bool value) => SetWaitingForPlayerResponse(owner, value, null);

		/// <summary>
		/// Sets whether this character is waiting on a response, and from whom, held by
		/// <paramref name="owner"/>. For a system that shares the character with others.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the value, usually the calling
		/// component. Pass the same reference to
		/// <see cref="TryReleaseWaitingForPlayerResponseOverride(object)"/> to give it back.</param>
		/// <param name="waiting">True while the character waits for a response. False holds the
		/// value at false until it is released.</param>
		/// <param name="responder">The character it waits on, or null when that is the player or
		/// anyone else who is not a FaceCue character. Ignored when <paramref name="waiting"/> is
		/// false.</param>
		/// <remarks>
		/// Works like <see cref="SetWaitingForPlayerResponse(bool, FaceCueCharacter)"/>, and
		/// remembers who set the value, as <see cref="SetWaitingForPlayerResponse(object, bool)"/>
		/// does.
		/// </remarks>
		/// <exception cref="ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetWaitingForPlayerResponse(object owner, bool waiting, FaceCueCharacter responder)
		{
			EnsureInputSourcesLoaded();
			if (_dialogueStateOverrideSource.SetWaitingForResponseOverride(owner, waiting, responder, out var transition))
				EnqueueDialogueStateChange(DialogueStateMember.WaitingForPlayerResponse, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Gives the listening value back to the source, when it was set with the short form,
		/// <see cref="SetListeningToSpeaker(bool)"/>.
		/// </summary>
		/// <returns>True when there was a value set without an owner to give back.</returns>
		/// <remarks>
		/// A value held by an owner is left in place. That owner gives it back with
		/// <see cref="TryReleaseListeningToSpeakerOverride(object)"/>.
		/// </remarks>
		public bool ReleaseListeningToSpeakerOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_dialogueStateOverrideSource.ReleaseListeningOverride(out var transition))
				return false;

			EnqueueDialogueStateChange(DialogueStateMember.ListeningToSpeaker, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives the listening value back to the source, but only if <paramref name="owner"/> still
		/// holds it.
		/// </summary>
		/// <param name="owner">The owner that set the value with
		/// <see cref="SetListeningToSpeaker(object, bool)"/>.</param>
		/// <returns>True when the owner held the value and gave it back. False when someone else
		/// has taken it over since, which leaves their value in place.</returns>
		/// <remarks>
		/// A destroyed owner is accepted here, unlike when setting, so a component can give its
		/// value back from <c>OnDestroy</c>.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="owner"/> is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool TryReleaseListeningToSpeakerOverride(object owner)
		{
			EnsureInputSourcesLoaded();
			if (!_dialogueStateOverrideSource.ReleaseListeningOverride(owner, out var transition))
				return false;

			EnqueueDialogueStateChange(DialogueStateMember.ListeningToSpeaker, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives the waiting value back to the source, when it was set with the short form,
		/// <see cref="SetWaitingForPlayerResponse(bool)"/>.
		/// </summary>
		/// <returns>True when there was a value set without an owner to give back.</returns>
		/// <remarks>
		/// A value held by an owner is left in place. That owner gives it back with
		/// <see cref="TryReleaseWaitingForPlayerResponseOverride(object)"/>.
		/// </remarks>
		public bool ReleaseWaitingForPlayerResponseOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_dialogueStateOverrideSource.ReleaseWaitingForResponseOverride(out var transition))
				return false;

			EnqueueDialogueStateChange(DialogueStateMember.WaitingForPlayerResponse, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives the waiting value back to the source, but only if <paramref name="owner"/> still
		/// holds it.
		/// </summary>
		/// <param name="owner">The owner that set the value with
		/// <see cref="SetWaitingForPlayerResponse(object, bool)"/>.</param>
		/// <returns>True when the owner held the value and gave it back. False when someone else
		/// has taken it over since, which leaves their value in place.</returns>
		/// <remarks>
		/// A destroyed owner is accepted here, unlike when setting, so a component can give its
		/// value back from <c>OnDestroy</c>.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="owner"/> is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool TryReleaseWaitingForPlayerResponseOverride(object owner)
		{
			EnsureInputSourcesLoaded();
			if (!_dialogueStateOverrideSource.ReleaseWaitingForResponseOverride(owner, out var transition))
				return false;

			EnqueueDialogueStateChange(DialogueStateMember.WaitingForPlayerResponse, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives the listening value back to the source, whoever set the override. For tearing
		/// down a scene, or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when there was an override to clear.</returns>
		/// <remarks>
		/// A system that set the value itself should give it back with
		/// <see cref="ReleaseListeningToSpeakerOverride"/> or
		/// <see cref="TryReleaseListeningToSpeakerOverride(object)"/> instead.
		/// </remarks>
		public bool ForceClearListeningToSpeakerOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_dialogueStateOverrideSource.ForceClearListeningOverride(out var transition))
				return false;

			EnqueueDialogueStateChange(DialogueStateMember.ListeningToSpeaker, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives the waiting value back to the source, whoever set the override. For tearing down
		/// a scene, or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when there was an override to clear.</returns>
		/// <remarks>
		/// A system that set the value itself should give it back with
		/// <see cref="ReleaseWaitingForPlayerResponseOverride"/> or
		/// <see cref="TryReleaseWaitingForPlayerResponseOverride(object)"/> instead.
		/// </remarks>
		public bool ForceClearWaitingForPlayerResponseOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_dialogueStateOverrideSource.ForceClearWaitingForResponseOverride(out var transition))
				return false;

			EnqueueDialogueStateChange(DialogueStateMember.WaitingForPlayerResponse, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives both dialogue values back to the source, whoever set their overrides. For
		/// tearing down a scene, or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when at least one override was cleared.</returns>
		/// <remarks>
		/// Both are cleared before either event is raised, so a handler sees both gone. The
		/// listening event is raised first.
		/// </remarks>
		public bool ForceClearDialogueStateOverrides()
		{
			EnsureInputSourcesLoaded();

			bool listeningChanged =
				_dialogueStateOverrideSource.ForceClearListeningOverride(out var listening);
			bool waitingChanged =
				_dialogueStateOverrideSource.ForceClearWaitingForResponseOverride(out var waiting);

			if (listeningChanged)
				EnqueueDialogueStateChange(DialogueStateMember.ListeningToSpeaker, listening);
			if (waitingChanged)
				EnqueueDialogueStateChange(DialogueStateMember.WaitingForPlayerResponse, waiting);

			FlushInputOverrideEvents();
			return listeningChanged || waitingChanged;
		}

		/// <summary>
		/// True when <paramref name="owner"/> holds the listening override. For asking whether a
		/// value your system set is still its own.
		/// </summary>
		/// <param name="owner">The owner to ask about. Compared by reference.</param>
		/// <returns>True when this exact owner holds the override.</returns>
		/// <remarks>A destroyed owner gets an answer rather than an exception.</remarks>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="owner"/> is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool IsListeningToSpeakerOverrideOwner(object owner)
		{
			EnsureInputSourcesLoaded();
			return _dialogueStateOverrideSource.IsListeningOverrideOwner(owner);
		}

		/// <summary>
		/// True when <paramref name="owner"/> holds the waiting override. For asking whether a
		/// value your system set is still its own.
		/// </summary>
		/// <param name="owner">The owner to ask about. Compared by reference.</param>
		/// <returns>True when this exact owner holds the override.</returns>
		/// <remarks>A destroyed owner gets an answer rather than an exception.</remarks>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="owner"/> is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool IsWaitingForPlayerResponseOverrideOwner(object owner)
		{
			EnsureInputSourcesLoaded();
			return _dialogueStateOverrideSource.IsWaitingForResponseOverrideOwner(owner);
		}








		internal bool IsProducingSpeech
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _speechActivityOverrideSource.IsProducingSpeech;
			}
		}


		internal bool IsProducingSpeechOverridePresent
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _speechActivityOverrideSource.HasProducingSpeechOverride;
			}
		}


		internal InputOverrideOwnerKind ProducingSpeechOverrideOwnerKind
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _speechActivityOverrideSource.ProducingSpeechOwnerKind;
			}
		}


		internal object ProducingSpeechOverrideOwner
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _speechActivityOverrideSource.ProducingSpeechOwner;
			}
		}




		internal void SetProducingSpeech(bool value)
		{
			EnsureInputSourcesLoaded();
			if (_speechActivityOverrideSource.SetProducingSpeechOverride(value, out var transition))
				EnqueueSpeechActivityChange(transition);
			FlushInputOverrideEvents();
		}










		internal void SetProducingSpeech(object owner, bool value)
		{
			EnsureInputSourcesLoaded();
			if (_speechActivityOverrideSource.SetProducingSpeechOverride(owner, value, out var transition))
				EnqueueSpeechActivityChange(transition);
			FlushInputOverrideEvents();
		}



		internal bool ReleaseProducingSpeechOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_speechActivityOverrideSource.ReleaseProducingSpeechOverride(out var transition))
				return false;

			EnqueueSpeechActivityChange(transition);
			FlushInputOverrideEvents();
			return true;
		}









		internal bool TryReleaseProducingSpeechOverride(object owner)
		{
			EnsureInputSourcesLoaded();
			if (!_speechActivityOverrideSource.ReleaseProducingSpeechOverride(owner, out var transition))
				return false;

			EnqueueSpeechActivityChange(transition);
			FlushInputOverrideEvents();
			return true;
		}




		internal bool ForceClearProducingSpeechOverride()
		{
			EnsureInputSourcesLoaded();
			if (!_speechActivityOverrideSource.ForceClearProducingSpeechOverride(out var transition))
				return false;

			EnqueueSpeechActivityChange(transition);
			FlushInputOverrideEvents();
			return true;
		}









		internal bool IsProducingSpeechOverrideOwner(object owner)
		{
			EnsureInputSourcesLoaded();
			return _speechActivityOverrideSource.IsProducingSpeechOverrideOwner(owner);
		}

		[CaprioleVoluteSclerotium(kHandstrokeKilim)] private const string ScupperPuntyFougereBallonne = "Your right to use this is only what the Unity Asset Store agreement grants.";









		[CaprioleVoluteSclerotium(kQuireChoropleth)] private const string kHandstrokeKilim = "Taking apart the compiled assemblies is outside what you are permitted to do.";





		internal void MaintainInputOverrides()
		{
			if (_lookTargetOverrideSource.TryVacateStaleTargetOverride(out var look))
				EnqueueLookTargetChange(look);

			if (_dialogueStateOverrideSource.TryVacateStaleListeningOverride(out var listening))
				EnqueueDialogueStateChange(DialogueStateMember.ListeningToSpeaker, listening);

			if (_dialogueStateOverrideSource.TryVacateStaleWaitingForResponseOverride(out var waiting))
				EnqueueDialogueStateChange(DialogueStateMember.WaitingForPlayerResponse, waiting);

			if (_strainOverrideSource.TryVacateStaleRespiratoryOverride(out var respiratory))
				EnqueueStrainChange(StrainAxis.Respiratory, respiratory);

			if (_strainOverrideSource.TryVacateStaleOcularOverride(out var ocular))
				EnqueueStrainChange(StrainAxis.Ocular, ocular);

			if (_lightOverrideSource.TryVacateStaleLuminanceOverride(out var luminance))
				EnqueueLightChange(luminance);

			if (_speechActivityOverrideSource.TryVacateStaleProducingSpeechOverride(out var speech))
				EnqueueSpeechActivityChange(speech);

			FlushInputOverrideEvents();
		}

		private void EnqueueStrainChange(
			StrainAxis axis,
			OwnedOverrideTransition<float> transition)
		{
			_inputOverrideEvents.Enqueue(QueuedInputOverrideEvent.ForStrain(
				new StrainOverrideChange(axis, transition)));
		}

		private void EnqueueLightChange(OwnedOverrideTransition<float> transition)
		{
			_inputOverrideEvents.Enqueue(QueuedInputOverrideEvent.ForLight(
				new LightOverrideChange(transition)));
		}

		private void EnqueueLookTargetChange(OwnedOverrideTransition<LookTargetValue> transition)
		{
			_inputOverrideEvents.Enqueue(QueuedInputOverrideEvent.ForLookTarget(
				new LookTargetOverrideChange(transition)));
		}

		private void EnqueueDialogueStateChange(
			DialogueStateMember member,
			OwnedOverrideTransition<DialogueStateValue> transition)
		{

			if (member == DialogueStateMember.ListeningToSpeaker) InvalidateSpeechModeMemo();

			_inputOverrideEvents.Enqueue(QueuedInputOverrideEvent.ForDialogueState(
				new DialogueStateOverrideChange(member, transition)));
		}

		private void EnqueueSpeechActivityChange(OwnedOverrideTransition<bool> transition)
		{
			InvalidateSpeechModeMemo();

			_inputOverrideEvents.Enqueue(QueuedInputOverrideEvent.ForSpeechActivity(
				new SpeechActivityOverrideChange(transition)));
		}




		private void FlushInputOverrideEvents()
		{



			if (_drainingInputOverrideEvents) return;

			_drainingInputOverrideEvents = true;
			try
			{
				while (_inputOverrideEvents.Count > 0)
				{
					QueuedInputOverrideEvent queued = _inputOverrideEvents.Dequeue();
					switch (queued.Kind)
					{
						case InputOverrideEventKind.Strain:
							DispatchGuarded(StrainOverrideChanged, queued.Strain);
							break;
						case InputOverrideEventKind.LookTarget:
							DispatchGuarded(LookTargetOverrideChanged, queued.LookTarget);
							break;
						case InputOverrideEventKind.DialogueState:
							DispatchGuarded(DialogueStateOverrideChanged, queued.DialogueState);
							break;
						case InputOverrideEventKind.Light:
							DispatchGuarded(LightOverrideChanged, queued.Light);
							break;
						case InputOverrideEventKind.SpeechActivity:
							DispatchGuarded(SpeechActivityOverrideChanged, queued.SpeechActivity);
							break;
					}
				}
			}
			finally
			{


				_drainingInputOverrideEvents = false;
			}
		}



		private void DispatchGuarded<TChange>(Action<TChange> handler, TChange payload)
		{
			if (handler == null) return;

			Delegate[] subscribers = handler.GetInvocationList();
			for (int i = 0; i < subscribers.Length; i++)
			{
				var subscriber = (Action<TChange>)subscribers[i];
				try
				{
					subscriber(payload);
				}
				catch (Exception exception)
				{
					_faultedInputOverrideHandlerCount++;




					Debug.LogException(exception, this);
					FaceCueConsole.Error(
						"Input Override Handler Failed on Character " +
						FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						"The handler " + FaceCueConsole.Value(DescribeSubscriber(subscriber)) + " threw the exception " +
						"logged just above while handling a " + FaceCueConsole.Value(typeof(TChange).Name) + ". The other " +
						"handlers still received it. Fix the exception in that handler's code.",
						this);
				}
			}
		}

		private static string DescribeSubscriber(Delegate subscriber)
		{

			Type owningType = subscriber.Target != null
				? subscriber.Target.GetType()
				: subscriber.Method.DeclaringType;

			return (owningType != null ? owningType.Name : "unknown") +
				"." + subscriber.Method.Name;
		}
	}
}
