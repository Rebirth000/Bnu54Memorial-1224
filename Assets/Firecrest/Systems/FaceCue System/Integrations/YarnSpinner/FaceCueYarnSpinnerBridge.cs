// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if FACECUE_YARN_SPINNER
#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	/// <summary>
	/// Lets a FaceCue character speak in Yarn Spinner, and tells FaceCue what Yarn Spinner knows about its conversation.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Put it on the FaceCue character, set <see cref="YarnCharacter"/> to the name Yarn Spinner gives the character, and make
	/// it the FaceCue Brain's Dialogue State Source. The OneClick Wizard does all three. Whenever a line names the character, its
	/// mouth follows the line's voice.
	/// </para>
	/// <para>
	/// The scene needs a <see cref="FaceCueYarnSpinnerIntegrationManager"/>, and each Dialogue Runner a
	/// <see cref="FaceCueVoiceOverPresenter"/>. When the game runs without a manager, the first bridge makes one with the
	/// default settings.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Yarn Spinner Bridge")]
	public class FaceCueYarnSpinnerBridge : FaceCueDialogueToolBridge
	{
		[Tooltip("This character as Yarn Spinner names it: the name before the colon in its lines, such as Ana in " +
		         "\"Ana: Hello.\"\n\n" +
		         "Lines that carry this name move this character's mouth.")]
		[SerializeField] private string _yarnCharacter = "";

		[Tooltip("Where this character's lines play.\n\n" +
		         "Inherit: as the Integration Manager's Lines Play On says.\n" +
		         "Yarn Spinner's: on the Voice Over presenter's own Audio Source, with this character's mouth following it.\n" +
		         "Character's Own: on this character's own Audio Source.")]
		[SerializeField] private YarnCharacterLineAudioSource _linesPlayOn = YarnCharacterLineAudioSource.Inherit;

		private FaceCueYarnSpinnerIntegrationManager? _manager;
		private bool _started;


		private readonly List<Part> _parts = new List<Part>();
		private readonly List<Part> _spareParts = new List<Part>();
		private Part? _primary;
		private int _order;

		internal sealed class Part
		{
			internal object? Track;
			internal readonly DialogueConversationBuilder Builder = new DialogueConversationBuilder();
			internal DialogueConversation Facts;
			internal bool SpeaksOrIsAddressed;
			internal int Order;
		}

		/// <summary>
		/// This character as Yarn Spinner names it: the name before the colon in its lines, such as <c>Ana</c> in
		/// <c>Ana: Hello.</c>
		/// </summary>
		/// <remarks>Compared letter for letter. A change takes effect at once, also while the game runs.</remarks>
		public string YarnCharacter
		{
			get => _yarnCharacter;
			set
			{
				_yarnCharacter = value ?? "";
				if (_manager != null) _manager.BridgeNameChanged();
			}
		}

		/// <summary>
		/// Where this character's lines play, or <see cref="YarnCharacterLineAudioSource.Inherit"/> to follow the Integration
		/// Manager's <see cref="FaceCueYarnSpinnerIntegrationManager.LinesPlayOn"/>.
		/// </summary>
		/// <remarks>Read when each line starts.</remarks>
		public YarnCharacterLineAudioSource LinesPlayOn
		{
			get => _linesPlayOn;
			set => _linesPlayOn = value;
		}

		/// <summary>
		/// The Integration Manager following this bridge's lines, or null when none is running.
		/// </summary>
		public FaceCueYarnSpinnerIntegrationManager? Manager => _manager;

		/// <inheritdoc/>
		protected override DialogueSourceState ToolState =>
			_primary != null ? DialogueSourceState.Active : DialogueSourceState.Inactive;

		/// <inheritdoc/>
		protected override DialogueConversation ToolConversation => _primary != null ? _primary.Facts : default;

		/// <inheritdoc/>
		protected override void OnValidate()
		{
			base.OnValidate();
			if (_manager != null) _manager.BridgeNameChanged();
		}

		private void OnEnable()
		{
			FaceCueYarnSpinnerIntegrationManager? manager = FaceCueYarnSpinnerIntegrationManager.Active;
			if (manager == null && _started) manager = FaceCueYarnSpinnerIntegrationManager.MakeDefault();
			if (manager != null) manager.Register(this);
		}



		private void Start()
		{
			_started = true;
			if (_manager != null) return;
			FaceCueYarnSpinnerIntegrationManager manager = FaceCueYarnSpinnerIntegrationManager.Active
			                                               ?? FaceCueYarnSpinnerIntegrationManager.MakeDefault();
			manager.Register(this);
		}

		private void OnDisable()
		{
			if (_manager != null) _manager.Unregister(this);
			ClearParts();
			FaceCueVoiceFollow.Release(Character);
		}

		internal void AttachTo(FaceCueYarnSpinnerIntegrationManager manager) => _manager = manager;

		internal void Detach(FaceCueYarnSpinnerIntegrationManager manager)
		{
			if (_manager != manager) return;
			_manager = null;
			ClearParts();
		}




		internal DialogueConversationBuilder BeginLine(object track)
		{
			Part? part = Find(track);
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
			Part? part = Find(track);
			if (part == null) return;
			part.Facts = part.Builder.Build();
			part.SpeaksOrIsAddressed = speaksOrIsAddressed;
			part.Order = ++_order;
			PickPrimary();
		}


		internal DialogueConversationBuilder? BuilderFor(object track) => Find(track)?.Builder;

		internal void Rebuild(object track)
		{
			Part? part = Find(track);
			if (part != null) part.Facts = part.Builder.Build();
		}

		internal bool IsIn(object track) => Find(track) != null;

		internal void Leave(object track)
		{
			for (int i = _parts.Count - 1; i >= 0; i--)
				if (ReferenceEquals(_parts[i].Track, track)) Release(i);
			PickPrimary();
		}

		internal void ClearParts()
		{
			for (int i = _parts.Count - 1; i >= 0; i--) Release(i);
			_primary = null;
		}

		private Part? Find(object track)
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
			Part? best = null;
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
