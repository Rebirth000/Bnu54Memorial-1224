// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_ADVENTURE_CREATOR
using System.Collections.Generic;
using AC;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	/// <summary>
	/// Tells FaceCue what Adventure Creator knows about this character's conversations: who speaks, the conversation menu,
	/// and the lines that may come next.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Put it on the Adventure Creator character, beside its Char or NPC component, and make it the FaceCue Brain's Dialogue
	/// State Source. The OneClick Wizard does both. The scene needs a <see cref="FaceCueAdventureCreatorIntegrationManager"/>,
	/// which follows every line and fills in each bridge. When the game runs without one, the first bridge adds one with
	/// the default settings.
	/// </para>
	/// <para>
	/// Adventure Creator names who speaks each line and never whom it is spoken to, so the bridge leaves that unknown unless
	/// the Integration Manager is set to work it out for two-person conversations.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueAdventureCreatorIntegrationManager"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Adventure Creator Bridge")]
	public class FaceCueAdventureCreatorBridge : FaceCueDialogueToolBridge
	{
		/// <summary>Who shows this character's expressions: the Integration Manager's choice, or one of its own.</summary>
		public enum ExpressionOwnerChoice
		{
			/// <summary>As the Integration Manager's <see cref="FaceCueAdventureCreatorIntegrationManager.Expressions"/>.</summary>
			Inherit = 0,

			/// <summary><see cref="FaceCueAdventureCreatorExpressionOwner.FaceCue"/>.</summary>
			[InspectorName("FaceCue")]
			FaceCue = 1,

			/// <summary><see cref="FaceCueAdventureCreatorExpressionOwner.AdventureCreator"/>.</summary>
			AdventureCreator = 2,

			/// <summary><see cref="FaceCueAdventureCreatorExpressionOwner.Both"/>.</summary>
			Both = 3,
		}

		/// <summary>What plays inside this character's baked lines: the Integration Manager's choice, or one of its own.</summary>
		public enum ExpressionPreferenceChoice
		{
			/// <summary>As the Integration Manager's <see cref="FaceCueAdventureCreatorIntegrationManager.ExpressionPreference"/>.</summary>
			Inherit = 0,

			/// <summary><see cref="FaceCueAdventureCreatorExpressionPreference.Baked"/>.</summary>
			Baked = 1,

			/// <summary><see cref="FaceCueAdventureCreatorExpressionPreference.Both"/>.</summary>
			Both = 2,
		}

		/// <summary>How this character's expressions inside a line are timed: the Integration Manager's choice, or its own.</summary>
		public enum LineTimingChoice
		{
			/// <summary>As the Integration Manager's <see cref="FaceCueAdventureCreatorIntegrationManager.LineTiming"/>.</summary>
			Inherit = 0,

			/// <summary><see cref="FaceCueAdventureCreatorLineTiming.Planned"/>.</summary>
			Planned = 1,

			/// <summary><see cref="FaceCueAdventureCreatorLineTiming.AsRevealed"/>.</summary>
			AsRevealed = 2,
		}

		[Tooltip("The Adventure Creator character this bridge speaks for. Leave it empty to use the one on this object, " +
		         "above it or below it.")]
		[SerializeField] private Char _adventureCreatorCharacter;

		[Tooltip("Who shows this character's Adventure Creator expressions on its face.\n\n" +
		         "Inherit: as the Integration Manager's Expressions.\n" +
		         "FaceCue: FaceCue plays them, and a Shapeable the character maps its expressions to is switched off while " +
		         "the game runs.\n" +
		         "Adventure Creator: only Adventure Creator's own mapping shows them.\n" +
		         "Both: both move the face.")]
		[SerializeField] private ExpressionOwnerChoice _expressions = ExpressionOwnerChoice.Inherit;

		[Tooltip("What plays inside this character's lines whose cues already carry emotion.\n\n" +
		         "Inherit: as the Integration Manager's In Baked Lines.\n" +
		         "Baked: the baked emotion alone.\n" +
		         "Both: the expressions too, timed by Expression Timing.")]
		[SerializeField] private ExpressionPreferenceChoice _expressionPreference = ExpressionPreferenceChoice.Inherit;

		[Tooltip("How this character's expressions inside a line are timed when FaceCue plays them as the line runs.\n\n" +
		         "Inherit: as the Integration Manager's Expression Timing.\n" +
		         "Planned: set when the line starts, blending like a baked line.\n" +
		         "As Revealed: each starts as the text reaches it.")]
		[SerializeField] private LineTimingChoice _lineTiming = LineTimingChoice.Inherit;

		[Tooltip("Lets this character's mouth follow its lines when Adventure Creator plays them on a Speech Audio Source " +
		         "other than the one FaceCue watches, such as one object every character's voice plays on.\n\n" +
		         "Off, the mouth stays on the character's own Audio Source, for a character whose voice always plays there.")]
		[SerializeField] private bool _followSharedVoiceSources = true;

		private readonly List<Part> _parts = new List<Part>();
		private readonly List<Part> _spareParts = new List<Part>();
		private Part _primary;
		private int _order;
		private FaceCueAdventureCreatorIntegrationManager _manager;
		private Char _resolvedChar;
		private bool _started;


		internal sealed class Part
		{
			internal object Track;
			internal readonly DialogueConversationBuilder Builder = new DialogueConversationBuilder();
			internal DialogueConversation Facts;
			internal bool SpeaksOrIsAddressed;
			internal int Order;
		}

		/// <summary>
		/// The Adventure Creator character this bridge speaks for: the one assigned on the bridge, otherwise the first Char
		/// on this object, above it or below it. Null when there is none.
		/// </summary>
		/// <remarks>Readable in the editor as well as while the game runs.</remarks>
		public Char AdventureCreatorCharacter
		{
			get
			{
				if (_adventureCreatorCharacter != null) return _adventureCreatorCharacter;
				if (Application.isPlaying && _resolvedChar != null) return _resolvedChar;
				Char found = GetComponentInParent<Char>();
				if (found == null) found = GetComponentInChildren<Char>();
				if (Application.isPlaying) _resolvedChar = found;
				return found;
			}
			set
			{
				_adventureCreatorCharacter = value;
				_resolvedChar = null;
			}
		}

		/// <summary>
		/// The Integration Manager following this bridge's lines, or null when none is running.
		/// </summary>
		public FaceCueAdventureCreatorIntegrationManager Manager => _manager;

		/// <summary>Who shows this character's expressions, in place of the Integration Manager's choice.</summary>
		/// <remarks>Read at each expression and each line.</remarks>
		public ExpressionOwnerChoice ExpressionsOverride
		{
			get => _expressions;
			set => _expressions = value;
		}

		/// <summary>What plays inside this character's baked lines, in place of the Integration Manager's choice.</summary>
		/// <remarks>Read as each line starts.</remarks>
		public ExpressionPreferenceChoice ExpressionPreferenceOverride
		{
			get => _expressionPreference;
			set => _expressionPreference = value;
		}

		/// <summary>How this character's expressions inside a line are timed, in place of the Integration Manager's choice.</summary>
		/// <remarks>Read as each line starts.</remarks>
		public LineTimingChoice LineTimingOverride
		{
			get => _lineTiming;
			set => _lineTiming = value;
		}

		/// <summary>
		/// Whether this character's mouth follows its lines when Adventure Creator plays them on a Speech Audio Source other
		/// than the one the character's Speaker Context watches.
		/// </summary>
		/// <remarks>
		/// Adventure Creator plays each character's lines on that character's Speech Audio Source, which a game can point at
		/// an object several characters share. On, the mouth follows each line there and goes back to the character's own
		/// Audio Source when the line stops. False keeps the mouth on the character's own Audio Source, for a character whose
		/// voice always plays there. Changing it while a line plays takes effect from the next line.
		/// </remarks>
		public bool FollowSharedVoiceSources
		{
			get => _followSharedVoiceSources;
			set => _followSharedVoiceSources = value;
		}


		internal AdventureCreatorExpressions.State ExpressionState;

		/// <inheritdoc/>
		protected override DialogueSourceState ToolState =>
			_primary != null ? DialogueSourceState.Active : DialogueSourceState.Inactive;

		/// <inheritdoc/>
		protected override DialogueConversation ToolConversation => _primary != null ? _primary.Facts : default;

		private void OnEnable()
		{
			FaceCueAdventureCreatorIntegrationManager manager = FaceCueAdventureCreatorIntegrationManager.Active;
			if (manager == null && _started) manager = FaceCueAdventureCreatorIntegrationManager.MakeDefault();
			if (manager != null) manager.Register(this);
			AdventureCreatorRuntimeChecks.WarnLipSyncOnce(this);
		}



		private void Start()
		{
			_started = true;
			if (_manager != null) return;
			FaceCueAdventureCreatorIntegrationManager manager = FaceCueAdventureCreatorIntegrationManager.Active
			                                                    ?? FaceCueAdventureCreatorIntegrationManager.MakeDefault();
			manager.Register(this);
		}

		private void OnDisable()
		{
			if (_manager != null) _manager.Unregister(this);
			ClearParts();
		}

		internal void AttachTo(FaceCueAdventureCreatorIntegrationManager manager) => _manager = manager;

		internal void Detach(FaceCueAdventureCreatorIntegrationManager manager)
		{
			if (_manager != manager) return;
			_manager = null;
			ClearParts();
		}


		internal DialogueConversationBuilder BeginLine(object track)
		{
			Part part = Find(track);
			if (part == null)
			{
				part = _spareParts.Count > 0 ? TakeSpare() : new Part();
				part.Track = track;
				part.Facts = default;
				part.SpeaksOrIsAddressed = false;
				_parts.Add(part);
			}
			return part.Builder;
		}


		internal void EndLine(object track, bool speaksOrIsAddressed)
		{
			Part part = Find(track);
			if (part == null) return;
			part.Facts = part.Builder.Build();
			part.SpeaksOrIsAddressed = speaksOrIsAddressed;
			part.Order = ++_order;
			PickPrimary();
		}


		internal void Rebuild(object track, DialogueResponseMenu menu)
		{
			Part part = Find(track);
			if (part == null) return;
			part.Builder.Menu = menu;
			part.Facts = part.Builder.Build();
		}

		internal bool IsIn(object track) => Find(track) != null;


		internal DialogueConversationBuilder BuilderFor(object track) => Find(track)?.Builder;


		internal void Rebuild(object track)
		{
			Part part = Find(track);
			if (part != null) part.Facts = part.Builder.Build();
		}

		internal void Leave(object track)
		{
			for (int i = _parts.Count - 1; i >= 0; i--)
			{
				if (!ReferenceEquals(_parts[i].Track, track)) continue;
				Release(i);
			}
			PickPrimary();
		}

		internal void ClearParts()
		{
			for (int i = _parts.Count - 1; i >= 0; i--) Release(i);
			_primary = null;
		}

		private Part Find(object track)
		{
			for (int i = 0; i < _parts.Count; i++)
				if (ReferenceEquals(_parts[i].Track, track)) return _parts[i];
			return null;
		}

		private Part TakeSpare()
		{
			int last = _spareParts.Count - 1;
			Part part = _spareParts[last];
			_spareParts.RemoveAt(last);
			return part;
		}

		private void Release(int index)
		{
			Part part = _parts[index];
			_parts.RemoveAt(index);
			part.Track = null;
			part.Facts = default;
			part.Order = 0;
			_spareParts.Add(part);
		}


		private void PickPrimary()
		{
			Part best = null;
			for (int i = 0; i < _parts.Count; i++)
			{
				Part part = _parts[i];
				if (part.Order == 0) continue;
				if (best == null
				    || (part.SpeaksOrIsAddressed && !best.SpeaksOrIsAddressed)
				    || (part.SpeaksOrIsAddressed == best.SpeaksOrIsAddressed && part.Order > best.Order))
					best = part;
			}
			_primary = best;
		}
	}
}
#endif
