// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A voice FaceCue follows the way it follows an Audio Source, for a character whose lines are played by
	/// something Unity's audio does not see, such as an audio middleware. It tells FaceCue which line is
	/// playing and how far into it the voice is. Implement it on a component and assign it to the character's
	/// <see cref="SpeakerContext.VoiceSource"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// FaceCue reads the voice every frame and does the rest itself. It finds the line's cues by
	/// <see cref="ClipId"/>, starts the line when the voice starts, holds the character through a pause and
	/// ends the line when the voice ends. Nothing has to be called as a line starts or stops.
	/// </para>
	/// <para>
	/// The members are read on the main thread, every frame while the character is updated, so return them
	/// cheaply, without side effects and without allocating. A voice that plays on another thread keeps the
	/// values it reports here up to date itself.
	/// </para>
	/// <para>
	/// A character can have an Audio Source and a Voice Source at once. Whichever starts a line last has the
	/// mouth, and the other gets it back when that line ends.
	/// </para>
	/// <para>
	/// To let Live Viseme and Live Amplitude follow the line, along with the settings that follow how loud it
	/// is, implement <see cref="IVoiceSamples"/> on the same component. Without it a baked line still plays in
	/// full, and a line with no baked cues has no speech mode that can play it.
	/// </para>
	/// </remarks>
	/// <seealso cref="IVoiceSamples"/>
	public interface IVoiceSource
	{
		/// <summary>
		/// The clip ID of the line the voice is playing, the name the line's cue files were baked under.
		/// </summary>
		/// <remarks>
		/// It is read the same way as the name of a line's audio clip, so a name the clip would carry finds
		/// the same cues. Null or empty for a voice with no baked cues, which then plays with whatever the
		/// character can do from the sound alone.
		/// </remarks>
		string ClipId { get; }

		/// <summary>
		/// A number that changes each time the voice starts a line.
		/// </summary>
		/// <remarks>
		/// FaceCue takes a change as a new line, so the same line played again starts again from its first
		/// cue. Any value works, as long as it differs from the one the previous line reported.
		/// </remarks>
		int LineNumber { get; }

		/// <summary>
		/// True from the moment the line's voice starts until it ends, a pause included.
		/// </summary>
		/// <remarks>
		/// This is the voice itself, not whatever plays it. An event or a track that carries on after the
		/// voice has finished reports false from the voice's end, so the character stops speaking with it.
		/// </remarks>
		bool IsPlaying { get; }

		/// <summary>
		/// True while the line is paused part of the way through. The character holds where it is, and
		/// carries on when the voice does.
		/// </summary>
		bool IsPaused { get; }

		/// <summary>
		/// How far into the line the voice is, in seconds. 0 when the voice starts, whatever came before it
		/// in the event or track that plays it.
		/// </summary>
		/// <remarks>
		/// This is a position in the line, not a clock: it holds still through a pause and moves faster at a
		/// higher <see cref="Pitch"/>.
		/// </remarks>
		float LinePositionSeconds { get; }

		/// <summary>
		/// How fast the voice plays, as a multiple of the speed it was recorded at. 1 is as recorded.
		/// </summary>
		float Pitch { get; }

		/// <summary>
		/// The length of the line in seconds, or 0 when it is not known.
		/// </summary>
		float LineLengthSeconds { get; }

		/// <summary>
		/// How far <see cref="LinePositionSeconds"/> moves each time it changes, in seconds, for a voice whose
		/// position only moves when its audio is mixed, a block at a time. 0 for a position that already moves
		/// smoothly.
		/// </summary>
		/// <remarks>
		/// With a step given, the character keeps moving smoothly between two changes and stays in time with
		/// the sound. An audio engine's block length in seconds is the usual value.
		/// </remarks>
		float PositionStepSeconds { get; }
	}

	/// <summary>
	/// Whether an <see cref="IVoiceSamples"/> can give FaceCue the audio of the line playing now.
	/// </summary>
	/// <seealso cref="IVoiceSamples.SamplesState"/>
	public enum VoiceSamplesState
	{
		/// <summary>
		/// This line has no audio to give FaceCue. The live modes are not offered for it, and a baked line still
		/// plays in full.
		/// </summary>
		Unavailable = 0,

		/// <summary>
		/// This line's audio is on its way, such as a copy still opening. FaceCue waits for it.
		/// </summary>
		Preparing = 1,

		/// <summary>
		/// The line's audio can be read, from <see cref="IVoiceSamples.FirstReadableSample"/> to
		/// <see cref="IVoiceSamples.LastReadableSample"/>.
		/// </summary>
		Ready = 2,
	}

	/// <summary>
	/// The audio of the line an <see cref="IVoiceSource"/> is playing, for the speech modes and settings that
	/// follow the sound itself. Implement it on the same component as the voice source.
	/// </summary>
	/// <remarks>
	/// <para>
	/// With the audio, a line plays everything an audio clip does. Live Viseme and Live Amplitude follow it, a
	/// line with no baked cues falls back to them, and the settings that follow how loud the line is, such as
	/// the Amplitude setting of Talking Detection or a live Loudness Source, have it to follow.
	/// </para>
	/// <para>
	/// A Voice Source gives FaceCue a line's audio in one of two ways. One that has the whole line's audio lets
	/// any of it be read, so the mouth can lead each sound. One that can only give the audio that has already
	/// played lets that be read, so the mouth moves with each sound. <see cref="FirstReadableSample"/> and
	/// <see cref="LastReadableSample"/> say which samples can be read now, and FaceCue reads as far ahead as
	/// they allow.
	/// </para>
	/// <para>
	/// Every position counts samples for one channel from the line's first sample, in the line as it was
	/// recorded, whatever speed it plays at. The line's position now, in the same count, is
	/// <see cref="IVoiceSource.LinePositionSeconds"/> times <see cref="SampleRate"/>.
	/// </para>
	/// <para>
	/// Give the line as it was recorded, before the volume, distance and effects it is played with, so a
	/// character far from the listener does not read as a quiet one.
	/// </para>
	/// <para>
	/// The members are read on the main thread, several times a frame while a line plays. Return them cheaply
	/// and without allocating.
	/// </para>
	/// </remarks>
	public interface IVoiceSamples
	{
		/// <summary>
		/// Whether the samples of the line playing now can be read.
		/// </summary>
		/// <remarks>
		/// The other members are read only while this is <see cref="VoiceSamplesState.Ready"/>. While it is
		/// <see cref="VoiceSamplesState.Preparing"/> FaceCue waits for the audio, and for a line that is
		/// <see cref="VoiceSamplesState.Unavailable"/> it plays what the character can do without it.
		/// </remarks>
		VoiceSamplesState SamplesState { get; }

		/// <summary>
		/// The rate of the samples in Hz. For the whole line's audio, the line's own rate. For audio given as it
		/// plays, usually the rate the audio engine mixes at.
		/// </summary>
		int SampleRate { get; }

		/// <summary>How many channels the samples are interleaved over.</summary>
		int Channels { get; }

		/// <summary>
		/// The line's length in samples, counted for one channel, or 0 when it is not known.
		/// </summary>
		/// <remarks>
		/// A line whose length is not known ends when its voice does.
		/// </remarks>
		int SampleCount { get; }

		/// <summary>
		/// The first sample that can be read now: 0 when the whole line's audio is there, otherwise the oldest
		/// sample still kept.
		/// </summary>
		int FirstReadableSample { get; }

		/// <summary>
		/// The last sample that can be read now: the line's last when the whole line's audio is there, otherwise
		/// the newest sample that has played.
		/// </summary>
		int LastReadableSample { get; }

		/// <summary>
		/// Fills an array with the line's samples from a position.
		/// </summary>
		/// <param name="destination">The array to fill. Fill all of it, with the channels interleaved, and
		/// with silence for any part that falls past the end of the line.</param>
		/// <param name="startSample">Where the read starts, in samples counted for one channel from the start
		/// of the line.</param>
		/// <returns>True when the array was filled. False when the samples cannot be read, in which case
		/// FaceCue asks again on a later frame.</returns>
		/// <remarks>
		/// FaceCue asks only for samples from <see cref="FirstReadableSample"/> to
		/// <see cref="LastReadableSample"/>.
		/// </remarks>
		bool ReadSamples(float[] destination, int startSample);

		/// <summary>
		/// True when the line is a live voice, such as a microphone or another player's voice in voice chat: heard as
		/// it is made, with no recording of the whole line to give instead, and no set end.
		/// </summary>
		/// <remarks>
		/// FaceCue treats a live voice the way it treats a microphone on the character's Audio Source. Its messages
		/// speak of a microphone and never suggest giving the whole line, and the live modes follow it whatever
		/// Unreadable Clips is set to. False for a recorded line, including one that can only be given as it plays.
		/// </remarks>
		bool IsLiveVoice { get; }
	}

	/// <summary>
	/// How long the sound of the line an <see cref="IVoiceSource"/> is playing takes to leave its audio engine,
	/// for a voice whose reported time runs ahead of what is heard. Implement it on the same component as the
	/// voice source.
	/// </summary>
	/// <remarks>
	/// <para>
	/// An audio engine mixes a little ahead of what it plays, so the time it reports for a line is ahead of the
	/// line's sound. With the delay given, the character follows the sound instead of the reported time, and the
	/// mouth leads it by the Anticipatory Offset whichever engine plays the line and however its buffers are set.
	/// </para>
	/// <para>
	/// Without it the character follows <see cref="IVoiceSource.LinePositionSeconds"/> as reported.
	/// </para>
	/// <para>
	/// The member is read on the main thread, every frame while a line plays. Return it cheaply and without
	/// allocating.
	/// </para>
	/// </remarks>
	/// <seealso cref="IVoiceSource"/>
	public interface IVoiceOutputDelay
	{
		/// <summary>
		/// How long after <see cref="IVoiceSource.LinePositionSeconds"/> reports a moment of the line that moment's
		/// sound leaves the audio engine, in seconds. 0 for a voice whose reported position is already the sound's.
		/// </summary>
		/// <remarks>
		/// An audio engine's buffer length times its buffer count, divided by its sample rate, is the usual value.
		/// What happens to the sound after the engine, in the operating system and the output device, is not part
		/// of it.
		/// </remarks>
		float OutputDelaySeconds { get; }
	}

	/// <summary>
	/// Sentences a Voice Source gives FaceCue's Console messages about its lines, for what only the audio engine behind it
	/// knows. Optional: implement it on the same component as the voice source.
	/// </summary>
	/// <seealso cref="IVoiceSource"/>
	public interface IVoiceSourceLogMessages
	{
		/// <summary>
		/// What to do so FaceCue gets the whole of the line playing now, as one full sentence shown as it is. Null or empty
		/// to use FaceCue's own sentence.
		/// </summary>
		/// <remarks>
		/// Read when FaceCue reports that it can only follow the line as it plays.
		/// </remarks>
		string WholeLineFix { get; }
	}
}
