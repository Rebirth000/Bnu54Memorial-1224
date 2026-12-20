// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{









	internal static class EditorAudioUtil
	{
		private static readonly Type _audioUtilType = ResolveAudioUtilType();

		private static Action<AudioClip, int, bool> _doPlay;
		private static Action _doStopAll;
		private static Action<AudioClip> _doPause;
		private static Action<AudioClip> _doResume;
		private static Func<AudioClip, bool> _doIsPlaying;
		private static Func<AudioClip, int> _doGetSamplePos;
		private static Action<AudioClip, int> _doSetSamplePos;

		private static bool _resolved;
		private static bool _typeWarned;

		private static Type ResolveAudioUtilType()
		{

			Type t = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
			if (t != null) return t;


			foreach (Assembly a in FaceCueAssemblies.Loaded())
			{
				t = a.GetType("UnityEditor.AudioUtil");
				if (t != null) return t;
			}
			return null;
		}

		private static void EnsureResolved()
		{
			if (_resolved) return;
			_resolved = true;

			if (_audioUtilType == null)
			{
				if (!_typeWarned)
				{
					_typeWarned = true;
					FaceCueConsole.Warning(
						"Audio Preview Unavailable.",
						"This Unity version does not offer the editor audio player the Cue Clip Composer plays clips " +
						"through, so the composer cannot play audio. Editing cues still works.",
						null);
				}
				return;
			}

			_doPlay = BuildPlay(FindMethod("PlayPreviewClip", "PlayClip"));
			_doStopAll = BuildStopAll(FindMethod("StopAllPreviewClips", "StopAllClips"));
			_doPause = BuildClipAction(FindMethod("PausePreviewClip", "PauseClip"));
			_doResume = BuildClipAction(FindMethod("ResumePreviewClip", "ResumeClip"));
			_doIsPlaying = BuildIsPlaying(FindMethod("IsPreviewClipPlaying", "IsClipPlaying"));
			_doGetSamplePos = BuildGetSamplePos(FindMethod("GetPreviewClipSamplePosition", "GetClipSamplePosition"));
			_doSetSamplePos = BuildSetSamplePos(FindMethod("SetPreviewClipSamplePosition", "SetClipSamplePosition"));
		}

		private static MethodInfo FindMethod(params string[] names)
		{
			const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo[] all = _audioUtilType.GetMethods(flags);
			for (int n = 0; n < names.Length; n++)
			{
				for (int m = 0; m < all.Length; m++)
				{
					if (all[m].Name == names[n]) return all[m];
				}
			}
			return null;
		}

		private static Action<AudioClip, int, bool> BuildPlay(MethodInfo mi)
		{
			if (mi == null) return null;
			ParameterInfo[] ps = mi.GetParameters();
			if (ps.Length == 3)
				return (clip, sample, loop) => SafeInvoke(mi, new object[] { clip, sample, loop });
			if (ps.Length == 2)
				return (clip, sample, _) => SafeInvoke(mi, new object[] { clip, sample });
			if (ps.Length == 1)
				return (clip, _, _) => SafeInvoke(mi, new object[] { clip });
			return null;
		}

		private static Action BuildStopAll(MethodInfo mi)
		{
			if (mi == null) return null;
			return () => SafeInvoke(mi, null);
		}

		private static Action<AudioClip> BuildClipAction(MethodInfo mi)
		{
			if (mi == null) return null;
			ParameterInfo[] ps = mi.GetParameters();
			if (ps.Length == 1) return clip => SafeInvoke(mi, new object[] { clip });
			if (ps.Length == 0) return _ => SafeInvoke(mi, null);
			return null;
		}

		private static Func<AudioClip, bool> BuildIsPlaying(MethodInfo mi)
		{
			if (mi == null) return null;
			ParameterInfo[] ps = mi.GetParameters();
			if (ps.Length == 1)
				return clip => { object r = SafeInvoke(mi, new object[] { clip }); return r is bool b && b; };
			if (ps.Length == 0)
				return _ => { object r = SafeInvoke(mi, null); return r is bool b && b; };
			return null;
		}

		private static Func<AudioClip, int> BuildGetSamplePos(MethodInfo mi)
		{
			if (mi == null) return null;
			ParameterInfo[] ps = mi.GetParameters();
			if (ps.Length == 1)
				return clip => { object r = SafeInvoke(mi, new object[] { clip }); return r is int i ? i : 0; };
			if (ps.Length == 0)
				return _ => { object r = SafeInvoke(mi, null); return r is int i ? i : 0; };
			return null;
		}

		private static Action<AudioClip, int> BuildSetSamplePos(MethodInfo mi)
		{
			if (mi == null) return null;
			ParameterInfo[] ps = mi.GetParameters();
			if (ps.Length == 2) return (clip, sample) => SafeInvoke(mi, new object[] { clip, sample });
			if (ps.Length == 1) return (_, sample) => SafeInvoke(mi, new object[] { sample });
			return null;
		}

		private static object SafeInvoke(MethodInfo mi, object[] args)
		{
			try { return mi.Invoke(null, args); }
			catch (Exception e)
			{
				FaceCueConsole.Warning(
					"Audio Preview Call Failed.",
					"Unity's editor audio player refused " + FaceCueConsole.Value(mi.Name) + ", so that playback step " +
					"was skipped. The player reported: " + FaceCueConsole.Value(e.GetBaseException().Message),
					null);
				return null;
			}
		}

		[FessBrocadeJacquard(nameof(s_bordureSelvedge))] private const string kSelvedgeBunjinAcroterion = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("AMBRETTE_YARNOVER_PUNTY")] private sealed class FessBrocadeJacquard : Attribute { public FessBrocadeJacquard(string text) { _ = text; } }

		[FessBrocadeJacquard(nameof(kSelvedgeBunjinAcroterion))] private const string s_bordureSelvedge = "Keeping this statement in place is a condition of the licence.";

		public static bool Play(AudioClip clip, int startSample = 0, bool loop = false)
		{
			if (clip == null) return false;
			EnsureResolved();
			if (_doPlay == null) return false;
			_doPlay(clip, startSample, loop);
			return true;
		}

		public static bool StopAll()
		{
			EnsureResolved();
			if (_doStopAll == null) return false;
			_doStopAll();
			return true;
		}

		public static bool Pause(AudioClip clip)
		{
			if (clip == null) return false;
			EnsureResolved();
			if (_doPause == null) return false;
			_doPause(clip);
			return true;
		}

		public static bool Resume(AudioClip clip)
		{
			if (clip == null) return false;
			EnsureResolved();
			if (_doResume == null) return false;
			_doResume(clip);
			return true;
		}

		public static bool IsPlaying(AudioClip clip)
		{
			if (clip == null) return false;
			EnsureResolved();
			if (_doIsPlaying == null) return false;
			return _doIsPlaying(clip);
		}

		public static int GetSamplePosition(AudioClip clip)
		{
			if (clip == null) return 0;
			EnsureResolved();
			if (_doGetSamplePos == null) return 0;
			return _doGetSamplePos(clip);
		}

		public static bool SetSamplePosition(AudioClip clip, int sample)
		{
			if (clip == null) return false;
			EnsureResolved();
			if (_doSetSamplePos == null) return false;
			_doSetSamplePos(clip, sample);
			return true;
		}

		public static float GetTimeSeconds(AudioClip clip)
		{
			if (clip == null || clip.frequency <= 0) return 0f;
			return GetSamplePosition(clip) / (float)clip.frequency;
		}

		public static bool SetTimeSeconds(AudioClip clip, float seconds)
		{
			if (clip == null || clip.frequency <= 0) return false;
			int sample = Mathf.Clamp(Mathf.RoundToInt(seconds * clip.frequency), 0, Mathf.Max(0, clip.samples - 1));
			return SetSamplePosition(clip, sample);
		}
	}
}
#endif
