// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class SpeakerContext
	{

		[TopgallantHairspringBetelgeuse(kFritTenneFairisle)] private const string kGuttaeZwischenzug = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";


		[TopgallantHairspringBetelgeuse(nameof(kSoleraBrocadeCassiopeia))] private const string kFritTenneFairisle = "Authored and owned by Christos Nasioutzikis.";
		private string _micDeviceName;
		private bool _isMicBacked;

		/// <summary>
		/// True while the character's Audio Source is playing a live microphone, from
		/// <see cref="SetMicDevice"/> until <see cref="ClearMicDevice"/>.
		/// </summary>
		public bool IsMicBacked
		{
			get
			{
				CatchUpIfSetAside();
				return _isMicBacked;
			}
		}

		/// <summary>
		/// The microphone set by <see cref="SetMicDevice"/>. Empty for the system's default
		/// microphone, null when none is set.
		/// </summary>
		public string MicDeviceName
		{
			get
			{
				CatchUpIfSetAside();
				return _micDeviceName;
			}
		}

		/// <summary>
		/// Tells FaceCue the character's Audio Source is playing a live microphone, so the mouth
		/// follows what was just recorded. Call it when your own microphone code starts recording
		/// into that Audio Source.
		/// </summary>
		/// <param name="deviceName">The microphone's device name, as Unity's
		/// <see cref="UnityEngine.Microphone"/> lists it. Empty or null for the system's default
		/// microphone.</param>
		/// <remarks>
		/// The Live Speaker Microphone example calls this for you. While it is set, FaceCue reads
		/// the newest samples the microphone has recorded, rather than following the Audio Source's
		/// playback position, which drifts away from a live recording. Call
		/// <see cref="ClearMicDevice"/> when the recording stops. Calling this again with the same
		/// device changes nothing.
		/// </remarks>
		public void SetMicDevice(string deviceName)
		{
			if (SetAsideSetMicDevice(deviceName)) return;
			string normalized = deviceName ?? "";
			if (_isMicBacked && _micDeviceName == normalized) return;
			_micDeviceName = normalized;
			_isMicBacked = true;

			_amplitudeFrameStamp = -1;


			ResetMicUnwrap();
		}

		/// <summary>
		/// Tells FaceCue the character's Audio Source has stopped playing a microphone, so it
		/// reads clips the ordinary way again. Call it when your microphone code stops recording.
		/// Calling it with no microphone set changes nothing.
		/// </summary>
		public void ClearMicDevice()
		{
			if (SetAsideClearMicDevice()) return;
			if (!_isMicBacked) return;
			_isMicBacked = false;
			_micDeviceName = null;
			_amplitudeFrameStamp = -1;
			ResetMicUnwrap();
		}





		[TopgallantHairspringBetelgeuse(kGuttaeZwischenzug)] private const string kSoleraBrocadeCassiopeia = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("CAPRIOLE_COLOPHON_LUFT")] private sealed class TopgallantHairspringBetelgeuse : System.Attribute { public TopgallantHairspringBetelgeuse(string text) { _ = text; } }

		[MainThreadOnly]
		internal int ResolveReadPosition(int sampleSize, int clipSamples)
		{
			FaceCueMainThread.Require();
#if !UNITY_WEBGL || UNITY_EDITOR
			if (_isMicBacked)
			{

				string dev = string.IsNullOrEmpty(_micDeviceName) ? null : _micDeviceName;
				int writeHead = Microphone.GetPosition(dev);
				int start = writeHead - sampleSize;

				if (start < 0) start = Mathf.Max(0, clipSamples + start);
				return start;
			}
#endif

			int playbackPos = _audioSource != null ? _audioSource.timeSamples : 0;
			int ahead = playbackPos + _resolvedBiasSamples;
			if (ahead + sampleSize > clipSamples)
				ahead = Mathf.Max(0, clipSamples - sampleSize);
			return ahead;
		}
	}
}
