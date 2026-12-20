// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// A look target source that points a character's eyes along its
// conversation. It reads the dialogue facts on the character's FaceCue
// Brain, so it works with any dialogue tool's bridge or with a dialogue
// source of your own.
//
// Every frame it looks for, in order:
//   1. another speaker of the current line, close and in front,
//   2. while the character speaks, the ones it speaks to,
//   3. while it waits at a response menu, whoever picks from the menu,
//   4. the player, close and in front.
// With none of these it hands back nothing, and the character's own
// resting gaze runs.
//
// Common reasons to fork or replace this script in a real project:
//   - Add steps of your own, such as something the scene wants noticed.
//   - Check line of sight before looking at someone.
//
// =====================================================================

using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Dialogue
{
	/// <summary>Why a <see cref="DialogueLookTargetSource"/> looks where it does.</summary>
	public enum DialogueLookReason
	{
		/// <summary>Nothing holds the character's attention, so its own resting gaze runs.</summary>
		Nothing,

		/// <summary>Another speaker of the current line.</summary>
		Speaker,

		/// <summary>One the character speaks to, or another in the conversation while it speaks to nobody named.</summary>
		Listener,

		/// <summary>Whoever picks from the response menu the character waits at.</summary>
		Chooser,

		/// <summary>The player, close and in front of the character.</summary>
		Player,
	}

	/// <summary>
	/// Example <see cref="ILookTargetSource"/> that points a character's eyes along its conversation: at whoever speaks,
	/// at the ones it speaks to, at whoever picks from a response menu, and at the player nearby. Assign it as the
	/// character's <see cref="FaceCueBrain.LookTargetSource"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is example code. See the file header for the reasons a shipping game might want to change it. It reads the
	/// dialogue facts the character's brain holds, <see cref="FaceCueBrain.CurrentConversation"/>, so it works with any
	/// dialogue-state source.
	/// </para>
	/// <para>
	/// Someone with a FaceCue character is looked at in the eyes. Anyone else is looked at by the head of their humanoid
	/// Animator, found above or below their object, otherwise at their object itself, raised by
	/// <see cref="eyeHeight"/> while <see cref="useEyeHeight"/> is on.
	/// </para>
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Dialogue Look Target Source (Example)")]
	[DisallowMultipleComponent]
	public class DialogueLookTargetSource : MonoBehaviour, ILookTargetSource
	{
		[Tooltip("The character's FaceCue Brain, whose conversation this reads and whose eyes it points. Found on this " +
		         "object or a parent when left empty.")]
		public FaceCueBrain brain;

		[Tooltip("The character looks at whoever speaks the current line, while they are within Range and inside the " +
		         "Side Limit and Up and Down Limit.\n\n" +
		         "When several speak the line together, it looks at the one leading them, or at the nearest when none leads.")]
		public bool lookAtSpeakers = true;

		[Tooltip("While the character speaks, it looks at the ones it speaks to, the player included, from any " +
		         "distance.\n\n" +
		         "With several, it moves between them, favouring the player and whoever stands in front of it. When the " +
		         "line names nobody, it looks around the others in the conversation within Range.")]
		public bool lookAtListeners = true;

		[Tooltip("While the character waits on an answer at a response menu, it looks at whoever picks from the menu, " +
		         "usually the player. Who Waits at a Menu, on the Listener Context, decides which characters wait.")]
		public bool lookAtChooser = true;

		[Tooltip("When nothing in the conversation holds its attention, the character looks at the player while they " +
		         "are within Range and inside the limits. Off, or with the player away, its own resting gaze runs.")]
		public bool lookAtPlayerNearby = true;

		[Tooltip("What stands for the player, such as the player's camera or the player's own character.\n\n" +
		         "Leave it empty to use the main camera, found when the game starts.")]
		public Transform playerStandIn;

		[Tooltip("How close someone must be to catch the character's eye. The ones it speaks to are looked at from any " +
		         "distance.")]
		[Min(0f)] public float range = 5f;

		[Tooltip("How far to either side of the character someone can stand and still catch its eye. Past it, they are " +
		         "behind the character.")]
		[Range(0f, 180f)] public float sideLimit = 120f;

		[Tooltip("How far above or below the character's eyes someone can be and still catch its eye.")]
		[Range(0f, 90f)] public float upDownLimit = 45f;

		[Tooltip("How much the character favours the player among the ones it speaks to.\n\n" +
		         "Lower: the player is one listener among the others.\n" +
		         "Higher: the character looks at the player most of the time.")]
		[Range(0f, 1f)] public float playerPreference = 0.35f;

		[Tooltip("How likely the character is to stay on the same listener when it next chooses whom to look at.\n\n" +
		         "Lower: it moves around its listeners freely.\n" +
		         "Higher: it holds one listener for longer.")]
		[Range(0f, 1f)] public float stickiness = 0.25f;

		[Tooltip("The shortest time the character looks at one listener before it chooses again. Each time, it picks a " +
		         "time between this and Longest Look Time.")]
		[Min(0f)] public float shortestLookTime = 1f;

		[Tooltip("The longest time the character looks at one listener before it chooses again.")]
		[Min(0f)] public float longestLookTime = 3f;

		[Tooltip("For someone without FaceCue or a humanoid Animator, the character looks above their object by Eye " +
		         "Height, so it meets their eyes. Off, it looks at the object itself, for a setup that already keeps that " +
		         "object at eye level.\n\n" +
		         "Anyone with a humanoid Animator is looked at by the head, whatever this says.")]
		public bool useEyeHeight;

		[Tooltip("How far above their object the character looks, for someone without FaceCue or a humanoid Animator.")]
		[Min(0f)] public float eyeHeight = 1.6f;

		// when the character chooses whom to look at, a listener straight ahead is the likeliest pick, one this far to the side
		// only rarely, so a speaker still looks around a group standing beside it
		private const float FacingPreferenceAngle = 60f;
		// so a listener far away or behind can still be picked, just rarely
		private const float SmallestWeight = 0.0001f;

		private Transform _target;
		private FaceCueCharacter _targetCharacter;
		private Vector3 _eyes;

		private Transform _mainCamera;
		private Transform _playerResolvedFor;
		private DialogueCharacterRef _player;

		private DialogueCharacterRef _listener;
		private float _nextChoiceTime;
		private readonly List<DialogueCharacterRef> _candidates = new List<DialogueCharacterRef>();

		private readonly Dictionary<Transform, Transform> _heads = new Dictionary<Transform, Transform>();
		private Transform _eyeHeightPoint;

		/// <inheritdoc />
		public Transform CurrentTarget => _target;

		/// <inheritdoc />
		public FaceCueCharacter CurrentTargetCharacter => _targetCharacter;

		/// <summary>Why the character looks where it does this frame.</summary>
		public DialogueLookReason CurrentReason { get; private set; }

		/// <summary>
		/// Whom the character looks at this frame, as the dialogue facts name them. Names nobody while
		/// <see cref="CurrentReason"/> is <see cref="DialogueLookReason.Nothing"/>.
		/// </summary>
		public DialogueCharacterRef LookingAt { get; private set; }

		private void Start()
		{
			if (brain == null) brain = GetComponentInParent<FaceCueBrain>();
			if (Camera.main != null) _mainCamera = Camera.main.transform;
		}

		private void OnDestroy()
		{
			if (_eyeHeightPoint != null) Destroy(_eyeHeightPoint.gameObject);
		}

		private void Update()
		{
			LookAtNothing();
			if (brain == null) return;
			_eyes = brain.GetLookAtPartPosition(LookAtPart.Eyes);
			ResolvePlayer();

			if (brain.CurrentDialogueState == DialogueSourceState.Active)
			{
				DialogueConversation facts = brain.CurrentConversation;
				if (lookAtSpeakers && TryLookAtSpeaker(facts)) return;
				if (lookAtListeners && facts.Speaking == DialogueYesNo.Yes && TryLookAtListener(facts)) return;
				if (lookAtChooser && brain.IsWaitingForPlayerResponse && TryLookAtChooser(facts)) return;
			}
			if (lookAtPlayerNearby) TryLookAtPlayer();
		}

		// ── the four steps ─────────────────────────────────────────────────────

		// another speaker of the line, close and in front: the one leading a chorus, otherwise the nearest
		private bool TryLookAtSpeaker(DialogueConversation facts)
		{
			DialogueCharacterRef nearest = default;
			float nearestDistance = float.MaxValue;
			foreach (DialogueCharacterRef speaker in facts.LineSpeakers)
			{
				if (IsSelf(speaker) || !CanSee(speaker)) continue;
				if (Leads(speaker))
				{
					LookAt(speaker, DialogueLookReason.Speaker);
					return true;
				}
				float distance = Vector3.Distance(_eyes, PointOf(speaker));
				if (distance < nearestDistance)
				{
					nearest = speaker;
					nearestDistance = distance;
				}
			}
			if (nearest.IsEmpty) return false;
			LookAt(nearest, DialogueLookReason.Speaker);
			return true;
		}

		// the ones it speaks to, or with nobody named the others in the conversation within range
		private bool TryLookAtListener(DialogueConversation facts)
		{
			_candidates.Clear();
			foreach (DialogueCharacterRef addressee in facts.Addressees)
				if (!IsSelf(addressee) && HasPoint(addressee)) _candidates.Add(addressee);
			if (_candidates.Count == 0)
			{
				foreach (DialogueCharacterRef participant in facts.Participants)
					if (!IsSelf(participant) && HasPoint(participant) && InRange(PointOf(participant))) _candidates.Add(participant);
			}
			if (_candidates.Count == 0) return false;

			// stay on the same listener until its time is up, and now and then a while longer
			int current = IndexOfCandidate(_listener);
			if (current >= 0 && (Time.time < _nextChoiceTime || Random.value < stickiness))
			{
				if (Time.time >= _nextChoiceTime) _nextChoiceTime = Time.time + RandomLookTime();
				LookAt(_candidates[current], DialogueLookReason.Listener);
				return true;
			}

			// a random pick, where a listener in front, nearby or the player is more likely
			float total = 0f;
			for (int i = 0; i < _candidates.Count; i++) total += Weight(_candidates[i]);
			float pick = Random.value * total;
			int chosen = _candidates.Count - 1;
			for (int i = 0; i < _candidates.Count; i++)
			{
				pick -= Weight(_candidates[i]);
				if (pick <= 0f)
				{
					chosen = i;
					break;
				}
			}

			_listener = _candidates[chosen];
			_nextChoiceTime = Time.time + RandomLookTime();
			LookAt(_listener, DialogueLookReason.Listener);
			return true;
		}

		private bool TryLookAtChooser(DialogueConversation facts)
		{
			if (facts.Menu.State != DialogueMenuState.Open) return false;
			DialogueCharacterRef chooser = facts.Menu.Chooser;
			if (IsSelf(chooser) || !HasPoint(chooser)) return false;
			LookAt(chooser, DialogueLookReason.Chooser);
			return true;
		}

		private bool TryLookAtPlayer()
		{
			if (IsSelf(_player) || !CanSee(_player)) return false;
			LookAt(_player, DialogueLookReason.Player);
			return true;
		}

		// ── who and where ──────────────────────────────────────────────────────

		private void LookAt(DialogueCharacterRef who, DialogueLookReason reason)
		{
			if (who.Character != null)
			{
				_targetCharacter = who.Character;
				_target = who.Character.GetLookAtPartTransform(LookAtPart.Eyes);
			}
			else
			{
				_targetCharacter = null;
				_target = LookPointFor(who.Transform);
			}
			LookingAt = who;
			CurrentReason = reason;
		}

		private void LookAtNothing()
		{
			_target = null;
			_targetCharacter = null;
			LookingAt = default;
			CurrentReason = DialogueLookReason.Nothing;
		}

		// a character is itself, a transform is self when it sits on this character or holds it
		private bool IsSelf(DialogueCharacterRef who)
		{
			if (who.Character != null) return who.Character == brain;
			Transform own = brain.transform;
			return who.Transform != null && (who.Transform.IsChildOf(own) || own.IsChildOf(who.Transform));
		}

		private bool Leads(DialogueCharacterRef speaker)
		{
			FaceCueBrain speakerBrain = speaker.Character as FaceCueBrain;
			return speakerBrain != null
			       && speakerBrain.CurrentDialogueState == DialogueSourceState.Active
			       && speakerBrain.CurrentConversation.Lead == DialogueYesNo.Yes;
		}

		private bool IsPlayer(DialogueCharacterRef who)
		{
			if (who.Character != null || _player.Character != null) return who.Character == _player.Character;
			if (who.Transform == null || _player.Transform == null) return false;
			return who.Transform.IsChildOf(_player.Transform) || _player.Transform.IsChildOf(who.Transform);
		}

		private void ResolvePlayer()
		{
			Transform player = playerStandIn != null ? playerStandIn : _mainCamera;
			if (player == _playerResolvedFor) return;
			// searches the player's hierarchy for a FaceCue character, so only when the stand-in changes
			_playerResolvedFor = player;
			_player = player != null ? DialogueCharacterRef.Resolve(player.gameObject) : default;
		}

		private int IndexOfCandidate(DialogueCharacterRef who)
		{
			if (who.IsEmpty) return -1;
			for (int i = 0; i < _candidates.Count; i++)
			{
				DialogueCharacterRef candidate = _candidates[i];
				bool same = who.Character != null || candidate.Character != null
					? who.Character == candidate.Character
					: who.Transform == candidate.Transform;
				if (same) return i;
			}
			return -1;
		}

		// facing and nearness each count, and the player preference lifts the player toward a sure pick
		private float Weight(DialogueCharacterRef who)
		{
			Vector3 toTarget = PointOf(who) - _eyes;
			float nearness = range > 0f ? Mathf.SmoothStep(0f, 1f, 1f - toTarget.magnitude / range) : 1f;
			float facing = Mathf.SmoothStep(0f, 1f, 1f - Vector3.Angle(transform.forward, toTarget) / FacingPreferenceAngle);
			float weight = Mathf.Max(nearness * facing, SmallestWeight);
			return IsPlayer(who) ? Mathf.Lerp(weight, 1f, playerPreference) : weight;
		}

		private float RandomLookTime()
		{
			return Random.Range(Mathf.Min(shortestLookTime, longestLookTime), Mathf.Max(shortestLookTime, longestLookTime));
		}

		private bool CanSee(DialogueCharacterRef who)
		{
			if (!HasPoint(who)) return false;
			Vector3 point = PointOf(who);
			return InRange(point) && InFront(point);
		}

		private bool InRange(Vector3 point)
		{
			return (point - _eyes).sqrMagnitude <= range * range;
		}

		// side: around the character, on the ground. up and down: above or below the character's eyes
		private bool InFront(Vector3 point)
		{
			Vector3 toTarget = point - _eyes;
			if (toTarget.sqrMagnitude < 0.0001f) return true;
			Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
			float side = Vector3.Angle(forward, Vector3.ProjectOnPlane(toTarget, Vector3.up));
			float upDown = Mathf.Abs(Mathf.Asin(toTarget.normalized.y) * Mathf.Rad2Deg);
			return side <= sideLimit && upDown <= upDownLimit;
		}

		private static bool HasPoint(DialogueCharacterRef who)
		{
			return who.Character != null || who.Transform != null;
		}

		private Vector3 PointOf(DialogueCharacterRef who)
		{
			if (who.Character != null) return who.Character.GetLookAtPartPosition(LookAtPart.Eyes);
			Transform head = HeadOf(who.Transform);
			if (head != null) return head.position;
			return useEyeHeight ? who.Transform.position + Vector3.up * eyeHeight : who.Transform.position;
		}

		private Transform LookPointFor(Transform target)
		{
			Transform head = HeadOf(target);
			if (head != null) return head;
			if (!useEyeHeight) return target;

			// the eyes follow a transform, so one hidden point is kept at eye height above the target
			if (_eyeHeightPoint == null)
			{
				var point = new GameObject("Dialogue Look Point") { hideFlags = HideFlags.HideAndDontSave };
				_eyeHeightPoint = point.transform;
			}
			_eyeHeightPoint.position = target.position + Vector3.up * eyeHeight;
			return _eyeHeightPoint;
		}

		// the head of a humanoid Animator above or below the transform, looked up once per transform
		private Transform HeadOf(Transform target)
		{
			if (_heads.TryGetValue(target, out Transform head)) return head;

			Animator animator = target.GetComponentInParent<Animator>();
			if (animator == null || !animator.isHuman) animator = target.GetComponentInChildren<Animator>();
			head = animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.Head) : null;
			_heads.Add(target, head);
			return head;
		}
	}
}
