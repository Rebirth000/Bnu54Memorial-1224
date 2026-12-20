// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	internal static class FaceCueEmotionClipSeeding
	{
		private const string EaseInField = "m_EaseInDuration";
		private const string EaseOutField = "m_EaseOutDuration";
		private const string ClipInField = "m_ClipIn";
		private const string AssetField = "m_Asset";


		internal enum DefaultSource
		{

			BoundCharacter,


			NoCharacterBound,


			CharacterWithoutLibrary,
		}














		internal static double ReadRawEase(TimelineClip clip, bool isRise)
		{
			SerializedProperty element = FindElement(clip, out SerializedObject _);
			if (element == null) return 0.0;

			return element.FindPropertyRelative(isRise ? EaseInField : EaseOutField).doubleValue;
		}




		internal static double ReadRawClipIn(TimelineClip clip)
		{
			SerializedProperty element = FindElement(clip, out SerializedObject _);
			return element == null ? 0.0 : element.FindPropertyRelative(ClipInField).doubleValue;
		}












		internal static void WriteRawEase(TimelineClip clip, bool isRise, double seconds)
		{
			SerializedProperty element = FindElement(clip, out SerializedObject track);
			if (element == null) return;

			element.FindPropertyRelative(isRise ? EaseInField : EaseOutField).doubleValue =
				Mathf.Max(0f, (float)seconds);
			track.ApplyModifiedProperties();
		}



		internal static void ClearRawClipIn(TimelineClip clip)
		{
			SerializedProperty element = FindElement(clip, out SerializedObject track);
			if (element == null) return;

			element.FindPropertyRelative(ClipInField).doubleValue = 0.0;
			track.ApplyModifiedProperties();
		}






		private static SerializedProperty FindElement(TimelineClip clip, out SerializedObject track)
		{
			track = null;
			TrackAsset parent = clip != null ? clip.GetParentTrack() : null;
			if (parent == null || clip.asset == null) return null;

			var serialized = new SerializedObject(parent);
			SerializedProperty clips = serialized.FindProperty("m_Clips");
			if (clips == null) return null;

			SerializedProperty found = null;
			for (int i = 0; i < clips.arraySize; i++)
			{
				SerializedProperty element = clips.GetArrayElementAtIndex(i);
				if (element.FindPropertyRelative(AssetField).objectReferenceValue != clip.asset) continue;
				if (found != null) return null;
				found = element;
			}
			if (found == null) return null;

			track = serialized;
			return found;
		}
















		internal static DefaultSource ResolveDefaults(TimelineClip clip, FaceCueEmotionClip asset,
			out float rise, out float fall)
		{
			EmotionDriver driver = FaceCueEmotionClipBinding.ResolveDriver(clip);

			DefaultSource source;
			if (driver == null) source = DefaultSource.NoCharacterBound;
			else if (driver.LibraryAsset == null) source = DefaultSource.CharacterWithoutLibrary;
			else source = DefaultSource.BoundCharacter;

			EmotionLibraryAsset libraryAsset = driver != null ? driver.LibraryAsset : null;
			EmotionLibrary library = EmotionLibrary.FromData(
				libraryAsset != null ? libraryAsset.data : EmotionLibraryData.CreateDefault());

			float up = driver != null ? driver.DefaultRampUp : EmotionDriver.DefaultRampUpSeconds;
			float down = driver != null ? driver.DefaultRampDown : EmotionDriver.DefaultRampDownSeconds;

			string emotion = asset.ResolveEmotionName();
			if (emotion != null && library.TryResolveName(emotion, out string resolved))
				emotion = resolved;

			rise = FaceCueEmotionClip.DefaultFor(emotion, library, up, down, true);
			fall = FaceCueEmotionClip.DefaultFor(emotion, library, up, down, false);
			return source;
		}














		internal static void Seed(TimelineClip clip, FaceCueEmotionClip asset, string undoLabel)
			=> Seed(clip, asset, undoLabel, true, true);










		internal static void Seed(TimelineClip clip, FaceCueEmotionClip asset, string undoLabel,
			bool doRise, bool doFall)
		{
			if (!doRise && !doFall) return;

			TrackAsset track = clip.GetParentTrack();
			if (track == null) return;

			ResolveDefaults(clip, asset, out float rise, out float fall);

			Undo.RecordObjects(new Object[] { track, asset }, undoLabel);

			if (doRise)
			{
				WriteRawEase(clip, true, rise);
				asset.MarkSeeded(true, rise);
			}
			if (doFall)
			{
				WriteRawEase(clip, false, fall);
				asset.MarkSeeded(false, fall);
			}

			EditorUtility.SetDirty(asset);
			EditorUtility.SetDirty(track);
		}
















		internal static void SeedForEmotionChange(TimelineClip clip, FaceCueEmotionClip asset,
			bool isFirstChoice)
		{
			bool doRise = isFirstChoice || asset.RiseFollowsEmotion;
			bool doFall = isFirstChoice || asset.FallFollowsEmotion;
			Seed(clip, asset, "Set Emotion Clip Emotion", doRise, doFall);
		}













		internal static void NoticeChange(TimelineClip clip, FaceCueEmotionClip asset)
		{
			if (clip == null || asset == null) return;

			bool riseMoved = asset.RiseFollowsEmotion &&
				!Mathf.Approximately((float)ReadRawEase(clip, true), asset.SeededRise);
			bool fallMoved = asset.FallFollowsEmotion &&
				!Mathf.Approximately((float)ReadRawEase(clip, false), asset.SeededFall);

			if (!riseMoved && !fallMoved) return;

			Undo.RecordObject(asset, "Edit Emotion Clip Timing");
			if (riseMoved) asset.MarkAuthors(true);
			if (fallMoved) asset.MarkAuthors(false);
			EditorUtility.SetDirty(asset);
		}







		internal static int Refresh(IEnumerable<TimelineClip> clips, string undoLabel)
		{
			int count = 0;
			foreach (TimelineClip clip in clips)
			{
				if (!(clip.asset is FaceCueEmotionClip asset)) continue;
				if (asset.Mode != FaceCueEmotionClip.SourceMode.Emotion) continue;
				if (asset.ResolveEmotionName() == null) continue;

				Seed(clip, asset, undoLabel);
				count++;
			}
			return count;
		}









		internal static bool IsStale(TimelineClip clip, FaceCueEmotionClip asset, float rise, float fall)
		{
			if (asset.RiseFollowsEmotion &&
				!Mathf.Approximately((float)ReadRawEase(clip, true), rise)) return true;

			return asset.FallFollowsEmotion &&
				!Mathf.Approximately((float)ReadRawEase(clip, false), fall);
		}
	}
}
#endif
