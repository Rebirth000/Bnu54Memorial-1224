// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue
{










	internal interface IDirectorTrackLane
	{

		PlayableDirector Director { get; }


		SpeakerContext Speaker { get; }


		DirectorTrackKind Kind { get; }


		bool Verbose { set; }


		void Step();


		void MarkTracksStale();


		void Dispose();
	}




	internal abstract class DirectorTrackKind
	{




		internal abstract SpeakerContext SpeakerFor(PlayableDirector director, TrackAsset track);


		internal abstract IDirectorTrackLane CreateLane(PlayableDirector director, SpeakerContext speaker,
			Object logContext, bool verbose);
	}




	internal static class DirectorTrackKinds
	{

		private static readonly List<DirectorTrackKind> s_kinds = new List<DirectorTrackKind>(1);


		internal static int Count => s_kinds.Count;


		internal static void Register(DirectorTrackKind kind)
		{
			if (kind != null && !s_kinds.Contains(kind)) s_kinds.Add(kind);
		}


		internal static void Unregister(DirectorTrackKind kind) => s_kinds.Remove(kind);




		internal static bool TryResolve(PlayableDirector director, TrackAsset track,
			out DirectorTrackKind kind, out SpeakerContext speaker)
		{
			for (int i = 0; i < s_kinds.Count; i++)
			{
				speaker = s_kinds[i].SpeakerFor(director, track);
				if (speaker == null) continue;
				kind = s_kinds[i];
				return true;
			}
			kind = null;
			speaker = null;
			return false;
		}
	}
}
#endif
