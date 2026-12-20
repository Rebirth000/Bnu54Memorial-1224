// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_NANINOVEL
using System.Collections.Generic;
using Naninovel;
using Naninovel.Commands;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	public partial class FaceCueNaninovelIntegrationManager
	{

		internal const float DefaultVoiceStartWait = 5f;

		private enum VoiceKind
		{

			Print,

			Authored,

			Unauthored,
		}


		private sealed class FollowedVoice
		{
			internal FaceCueNaninovelIntegrationManager Owner;
			internal AudioTrack Track;
			internal AudioSource Source;
			internal readonly System.Action OnStop;

			internal FollowedVoice() => OnStop = Stopped;

			private void Stopped()
			{
				if (Owner != null) Owner.OnFollowedStopped(this);
			}
		}

		private IResourceLoader<AudioClip> _voiceLoader;
		private string _voicePrefix;
		private string _localizationPrefix;

		private string _startedVoice;
		private VoiceKind _startedKind;
		private string _startedAuthors;
		private float _waitUntil = -1f;
		private bool _voiceSincePrint;



		private bool _lineVoicedAll;
		private string _lineVoiceAuthors;
		private FollowedVoice _lineVoice;

		private readonly Dictionary<string, string> _codeAuthors = new Dictionary<string, string>(System.StringComparer.Ordinal);
		private readonly Dictionary<string, string[]> _authorLists = new Dictionary<string, string[]>(System.StringComparer.Ordinal);
		private readonly List<IScriptTrack> _tracks = new List<IScriptTrack>();
		private readonly List<FaceCueCharacter> _speakers = new List<FaceCueCharacter>();
		private readonly List<FaceCueNaninovelBridge> _speakerBridges = new List<FaceCueNaninovelBridge>();
		private readonly List<FollowedVoice> _followed = new List<FollowedVoice>();
		private readonly List<FollowedVoice> _spareFollowed = new List<FollowedVoice>();
		private readonly List<Resource<AudioClip>> _loaded = new List<Resource<AudioClip>>();
		private readonly HashSet<AudioClip> _named = new HashSet<AudioClip>();

		private readonly Dictionary<AudioClip, string> _cueNames = new Dictionary<AudioClip, string>();


		private FollowedVoice _lineInSource;

		/// <summary>
		/// Names the character who speaks a voice your own code is about to play through Naninovel's audio manager, so its
		/// mouth follows the voice.
		/// </summary>
		/// <param name="voicePath">The voice's path, as you pass it to Naninovel's <c>PlayVoice</c>.</param>
		/// <param name="authorId">
		/// The ID of the Naninovel character who speaks it, several separated by commas, or <c>*</c> for every character on
		/// stage. Null or empty forgets a name set before for <paramref name="voicePath"/>.
		/// </param>
		/// <remarks>
		/// <para>
		/// Call it just before playing the voice. The name is used once, for the next time that voice path starts, and the
		/// character's mouth follows the voice until it ends. A voice your scripts play needs no call: a line's voice belongs
		/// to the line's authors, and a voice command to the author it names.
		/// </para>
		/// <para>
		/// For audio you play on the character's own Audio Source, outside Naninovel, nothing is needed: the mouth already
		/// follows it.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// FaceCueNaninovelIntegrationManager.Active.SetVoiceAuthor("Barks/Hey", "Kohaku");
		/// Engine.GetService&lt;IAudioManager&gt;().PlayVoice("Barks/Hey", authorId: "Kohaku");
		/// </code>
		/// </example>
		public void SetVoiceAuthor(string voicePath, string authorId)
		{
			if (string.IsNullOrEmpty(voicePath)) return;
			if (string.IsNullOrEmpty(authorId)) _codeAuthors.Remove(voicePath);
			else _codeAuthors[voicePath] = authorId;
		}

		private void HookVoices()
		{
			_voicePrefix = _audio.Configuration != null && _audio.Configuration.VoiceLoader != null
				? _audio.Configuration.VoiceLoader.PathPrefix
				: global::Naninovel.AudioConfiguration.DefaultVoicePathPrefix;
			_localizationPrefix = _l10n != null && _l10n.Configuration != null && _l10n.Configuration.Loader != null
				? _l10n.Configuration.Loader.PathPrefix
				: null;

			_audio.OnPlayVoice += OnPlayVoice;
			_voiceLoader = _audio.VoiceLoader as IResourceLoader<AudioClip>;
			if (_voiceLoader != null)
			{
				_voiceLoader.OnLoaded += OnVoiceLoaded;
				_voiceLoader.OnUnloaded += OnVoiceUnloaded;

				_loaded.Clear();
				_voiceLoader.CollectLoaded(_loaded);
				for (int i = 0; i < _loaded.Count; i++) OnVoiceLoaded(_loaded[i]);
				_loaded.Clear();
			}
			_player.OnStop += OnTrackStopped;
			Dialogue.OnExited += OnDialogueExited;
		}

		private void UnhookVoices(bool releaseNow)
		{
			if (_audio != null) _audio.OnPlayVoice -= OnPlayVoice;
			if (_voiceLoader != null)
			{
				_voiceLoader.OnLoaded -= OnVoiceLoaded;
				_voiceLoader.OnUnloaded -= OnVoiceUnloaded;
			}
			if (_player != null) _player.OnStop -= OnTrackStopped;
			Dialogue.OnExited -= OnDialogueExited;

			foreach (AudioClip named in _named)
				if (named != null) FaceCueAudio.ReleaseClipIdOverride(named);
			_named.Clear();
			_cueNames.Clear();
			ReleaseFollowed(releaseNow);
			_voiceLoader = null;
			_startedVoice = null;
			_voiceSincePrint = false;
			_lineInSource = null;
			_lineVoice = null;
		}

		private void Update()
		{
			UpdateCommands();
			EndIfStillStopped();
			WaitForVoiceEnd();
			if (_waitUntil < 0f) return;
			if (_startedVoice == null || _startedKind != VoiceKind.Authored)
			{
				_waitUntil = -1f;
				return;
			}
			if (HandOver(_startedVoice, _startedAuthors, out _)) _waitUntil = -1f;
			else if (Time.unscaledTime > _waitUntil)
			{
				_waitUntil = -1f;
				_startedVoice = null;
			}
		}



		private void OnPlayVoice(string path)
		{
			if (Active != this || string.IsNullOrEmpty(path)) return;
			_startedVoice = path;
			_startedAuthors = null;
			_waitUntil = -1f;
			_voiceSincePrint = true;
			RefreshVoiceLanguage();

			if (_codeAuthors.TryGetValue(path, out string named))
			{
				_codeAuthors.Remove(path);
				_startedKind = VoiceKind.Authored;
				_startedAuthors = named;
			}
			else _startedKind = Classify(path, out _startedAuthors);


			if (_startedKind == VoiceKind.Authored && !HandOver(path, _startedAuthors, out _))
				_waitUntil = Time.unscaledTime + Mathf.Max(0f, _voiceStartWait);
		}



		private VoiceKind Classify(string path, out string authors)
		{
			authors = null;
			bool printing = false;
			bool command = false;
			_tracks.Clear();
			_player.CollectTracks(_tracks);
			for (int i = 0; i < _tracks.Count; i++)
			{
				Command played = _tracks[i]?.PlayedCommand;

				if (played is PlayVoice voice && Command.Assigned(voice.VoicePath)
				    && string.Equals(voice.VoicePath.Value, path, System.StringComparison.Ordinal))
				{
					command = true;
					if (Command.Assigned(voice.AuthorId) && !string.IsNullOrEmpty(voice.AuthorId.Value))
						authors = voice.AuthorId.Value;
					break;
				}
				if (played is PrintText) printing = true;
			}
			_tracks.Clear();
			if (command) return authors != null ? VoiceKind.Authored : VoiceKind.Unauthored;
			return printing ? VoiceKind.Print : VoiceKind.Unauthored;
		}

		private void OnPrintStarted(PrintMessageArgs args)
		{
			if (Active != this) return;
			string authors = args.Message.Author?.Id;
			AdvanceCommandLine(authors);
			_lineVoicedAll = false;
			_lineVoiceAuthors = null;
			_lineVoice = null;
			if (_startedVoice != null && _startedKind != VoiceKind.Authored)
			{
				bool takes = _startedKind == VoiceKind.Print || _voicesWithoutAuthorGoToNextLine;


				if (takes && string.Equals(_audio.GetPlayedVoice(), _startedVoice, System.StringComparison.Ordinal))
				{
					HandOver(_startedVoice, authors, out _lineVoice);
					_lineVoicedAll = _lineVoice != null;
				}
				_startedVoice = null;
			}
			else if (_voiceSincePrint && _startedVoice != null && _audio.IsVoicePlaying(_startedVoice))
			{

				_lineVoiceAuthors = _startedAuthors;
				_lineVoice = FollowedFor(_audio.GetVoiceTrack(_startedVoice));
			}
			_voiceSincePrint = false;
			OnLineStarted(args, authors);
		}





		private bool HandOver(string path, string authors, out FollowedVoice followed)
		{
			followed = null;
			IAudioTrack track = _audio.GetVoiceTrack(path);
			if (track == null) return false;
			if (!(track is AudioTrack audioTrack) || audioTrack.Source == null)
			{
				NaninovelRuntimeChecks.WarnNoAudioSourceOnce(this, track.GetType().Name);
				return true;
			}

			CollectSpeakers(authors, _speakerBridges);
			_speakers.Clear();
			for (int i = 0; i < _speakerBridges.Count; i++)
				if (_speakerBridges[i].Character != null) _speakers.Add(_speakerBridges[i].Character);
			_speakerBridges.Clear();


			AudioSource source = audioTrack.Source;
			FaceCueVoiceFollow.Follow(source, _speakers);
			if (_speakers.Count > 0)
			{
				followed = Follow(audioTrack, source);
				FollowLineLanguage(path, followed);
			}
			_speakers.Clear();
			return true;
		}


		private void CollectSpeakers(string authors, List<FaceCueNaninovelBridge> into)
		{
			into.Clear();
			if (string.IsNullOrEmpty(authors)) return;
			if (authors == "*")
			{
				CollectVisible(into);
				return;
			}
			string[] ids = AuthorIds(authors);
			for (int i = 0; i < ids.Length; i++)
			{
				FaceCueNaninovelBridge bridge = BridgeFor(ids[i]);
				if (bridge != null && !into.Contains(bridge)) into.Add(bridge);
			}
		}


		private string[] AuthorIds(string authors)
		{
			if (_authorLists.TryGetValue(authors, out string[] ids)) return ids;
			ids = authors.Split(',');
			for (int i = 0; i < ids.Length; i++) ids[i] = ids[i].Trim();
			_authorLists[authors] = ids;
			return ids;
		}

		private FollowedVoice FollowedFor(IAudioTrack track)
		{
			if (track == null) return null;
			for (int i = 0; i < _followed.Count; i++)
				if (ReferenceEquals(_followed[i].Track, track)) return _followed[i];
			return null;
		}

		private FollowedVoice Follow(AudioTrack track, AudioSource source)
		{
			for (int i = 0; i < _followed.Count; i++)
				if (ReferenceEquals(_followed[i].Track, track)) return _followed[i];

			FollowedVoice followed;
			if (_spareFollowed.Count > 0)
			{
				followed = _spareFollowed[_spareFollowed.Count - 1];
				_spareFollowed.RemoveAt(_spareFollowed.Count - 1);
			}
			else followed = new FollowedVoice();
			followed.Owner = this;
			followed.Track = track;
			followed.Source = source;
			track.OnStop += followed.OnStop;
			_followed.Add(followed);
			return followed;
		}

		private void OnFollowedStopped(FollowedVoice followed)
		{
			int index = _followed.IndexOf(followed);
			if (index < 0) return;
			if (ReferenceEquals(followed, _lineVoice)) OnLineVoiceStopped(followed.Source);
			FaceCueVoiceFollow.ReleaseAtClipEnd(followed.Source);
			Forget(index);
		}

		private void Forget(int index)
		{
			FollowedVoice followed = _followed[index];
			_followed.RemoveAt(index);

			if (ReferenceEquals(_lineVoice, followed)) _lineVoice = null;
			if (followed.Track != null) followed.Track.OnStop -= followed.OnStop;
			if (ReferenceEquals(_lineInSource, followed))
			{
				_lineInSource = null;
				RefreshVoiceLanguage();
			}
			followed.Owner = null;
			followed.Track = null;
			followed.Source = null;
			_spareFollowed.Add(followed);
		}

		private void ReleaseFollowed(bool now)
		{
			for (int i = _followed.Count - 1; i >= 0; i--)
			{
				AudioSource source = _followed[i].Source;
				if (now) FaceCueVoiceFollow.Release(source);
				else
				{

					if (ReferenceEquals(_followed[i], _lineVoice)) OnLineVoiceStopped(source);
					FaceCueVoiceFollow.ReleaseAtClipEnd(source);
				}
				Forget(i);
			}
		}


		private void OnTrackStopped(IScriptTrack track)
		{
			if (Active == this && track != null && ReferenceEquals(track, _player.MainTrack)) ReleaseFollowed(false);
		}

		private void OnDialogueExited()
		{
			if (Active == this) ReleaseFollowed(false);
		}




		private void FollowLineLanguage(string path, FollowedVoice followed)
		{
			if (!SetsVoiceLanguage || _l10n == null || _voiceLoader == null) return;
			Resource<AudioClip> resource = _voiceLoader.GetLoaded(path);
			if (resource == null) return;
			FaceCueNaninovelVoiceNames.TrySplit(resource.FullPath, _voicePrefix, _localizationPrefix, out _, out string from);
			TryGetToolVoiceLanguage(out string heard);
			if (from != null || string.IsNullOrEmpty(heard) || _l10n.IsSourceLocale(heard)) return;
			_lineInSource = followed;
			ApplyVoiceLanguage(_l10n.Configuration.SourceLocale);
		}



		private void OnVoiceLoaded(Resource<AudioClip> resource)
		{
			if (resource == null) return;
			AudioClip clip = resource.Object;
			if (clip == null) return;
			string clipName = clip.name;
			string name = FaceCueNaninovelVoiceNames.NameFor(resource.FullPath, clipName, _voicePrefix, _localizationPrefix,
				FaceCueNaninovelVoiceNames.Current);
			_cueNames[clip] = name ?? clipName;
			if (name == null) return;
			FaceCueAudio.SetClipIdOverride(clip, name);
			_named.Add(clip);
		}

		private void OnVoiceUnloaded(Resource<AudioClip> resource)
		{
			AudioClip clip = resource?.Object;
			if (clip == null) return;
			_cueNames.Remove(clip);
			if (!_named.Remove(clip)) return;
			FaceCueAudio.ReleaseClipIdOverride(clip);
		}
	}
}
#endif
