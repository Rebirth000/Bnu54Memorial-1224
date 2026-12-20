// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{






	/// <summary>
	/// What a play call hands back, <see cref="EmotionDriver.Play"/> or
	/// <see cref="FaceCueBrain.PlayPhonemes"/> for example: your control over what the call
	/// started, for ending it early or hearing when it has finished.
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="Release"/> ends what the call started. For speech, the mouth goes back
	/// at once to whatever was driving it before, and the pose carries across with no
	/// jump. For emotion, release is graceful: the emotion falls away from where it is,
	/// over its own fall, and ends once it has left the face.
	/// </para>
	/// <para>
	/// <see cref="IsActive"/> says whether the work is still yours to control, and
	/// <see cref="Finished"/> says when it has left the face, whatever ended it.
	/// </para>
	/// <para>
	/// FaceCue implements it. Your code receives handles and never implements one.
	/// </para>
	/// </remarks>
	public interface IDriveHandle
	{
		/// <summary>
		/// True while what the handle started is still playing and has not been released.
		/// </summary>
		/// <remarks>
		/// Goes false the moment <see cref="Release"/> is called, even while an emotion is still
		/// falling away. It also goes false when the work ends on its own: a one-shot emotion that
		/// has played out, a set of emotion cues with no time source once its last cue has fallen
		/// away, speech with no time source once its last phoneme has played, or speech whose time
		/// source has stopped being fed. And it goes false when the component the work plays on is
		/// destroyed. To learn when the work has actually left the face, use <see cref="Finished"/>.
		/// </remarks>
		bool IsActive { get; }

		/// <summary>
		/// Ends what the handle started. Releasing a handle that is already released or finished
		/// does nothing.
		/// </summary>
		void Release();

		/// <summary>
		/// Raised once, when what the handle started has left the face, whatever ended it.
		/// The handle that finished is passed to each handler.
		/// </summary>
		/// <remarks>
		/// <para>
		/// For emotion, that is once the emotion has fallen away completely: a one-shot that has
		/// played out, a set of cues whose last cue has faded, anything released once its fall has
		/// finished, and a time source that stopped being fed once the fade that follows has
		/// finished. It is raised after the fall, never at the moment of <see cref="Release"/>.
		/// It lands close to the moment the face clears, a little after it for some emotions,
		/// and with output smoothing on the last trace can still be settling for a frame or two
		/// when it arrives. For speech, it is raised when the mouth is handed back: on release,
		/// when speech with no time source reaches its end, or when its time source has stopped
		/// being fed. Emotion cues passed in with the speech may still be falling away at that
		/// moment.
		/// </para>
		/// <para>
		/// It is raised from the character's own update, once the step in which the work ended is
		/// over, never from inside the call that ended it. So speech released from your own code
		/// finishes on the character's next update, and a handler can safely start or release
		/// anything, on this character or another. Nothing is raised between the call that
		/// returns a handle and your next line, so subscribing straight after the call never
		/// misses it. A handler added after the event has been raised is never called. An
		/// exception thrown by one handler is logged to the Console and does not stop the others.
		/// </para>
		/// <para>
		/// It is not raised when the component the work plays on is destroyed first, and emotion
		/// handles add one more case (see <see cref="IEmotionHandle"/>). <see cref="IsActive"/>
		/// going false is the signal then.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// var handle = emotionDriver.Play("Surprised", 0.8f);
		/// handle.Finished += finished => emotionDriver.Play("Amused", 0.5f);
		/// </code>
		/// </example>
		event Action<IDriveHandle> Finished;
	}

	/// <summary>
	/// What every emotion handle has in common, whether it came from <c>EmotionDriver.Play</c>
	/// or <c>EmotionDriver.PlayEmotions</c>. Each adds its own knob on top:
	/// <see cref="IEmotionPlayHandle"/> the intensity, <see cref="IEmotionCuesHandle"/> the weight.
	/// </summary>
	/// <remarks>
	/// Disabling the Emotion driver ends every emotion playing on it at once. Its handles'
	/// <see cref="IDriveHandle.IsActive"/> goes false and <see cref="IDriveHandle.Finished"/> is
	/// not raised.
	/// </remarks>
	public interface IEmotionHandle : IDriveHandle
	{
		/// <summary>
		/// Sets whether what this handle plays leaves a residual mood when it ends, so the
		/// emotion lingers on the face instead of clearing with it.
		/// </summary>
		/// <param name="leaveResidualMood">True to leave a mood behind, false to end clean.</param>
		/// <remarks>
		/// Starts as the call's <c>leaveResidualMood</c>. Can be changed until the emotion starts to
		/// fall away, which is when the mood takes over. A one-shot starts to fall at
		/// <see cref="IDriveHandle.Release"/>, so set this first.
		/// </remarks>
		/// <example>
		/// <code>
		/// var handle = emotionDriver.Play("Proud", 0.8f);
		/// handle.LeaveResidualMood(true);
		/// </code>
		/// </example>
		void LeaveResidualMood(bool leaveResidualMood);
	}

	/// <summary>
	/// Handle for one emotion played with <c>EmotionDriver.Play</c>. Adds the emotion's
	/// intensity, which can change while it plays.
	/// </summary>
	public interface IEmotionPlayHandle : IEmotionHandle
	{
		/// <summary>
		/// Changes how strongly the character feels the playing emotion.
		/// </summary>
		/// <param name="intensity">The new peak intensity. Clamped to <c>[0, 1]</c>.</param>
		/// <remarks>
		/// <para>
		/// Only the strength changes. The emotion keeps its place in its rise, hold or fall, so
		/// nothing restarts and no second copy of the emotion starts.
		/// </para>
		/// <para>
		/// This is the same intensity <c>EmotionDriver.Play</c> was given, so everything that reads
		/// it follows: the face, the driver's dominant emotion, the mood readouts such as
		/// <see cref="EmotionDriver.Agitation"/>, and the residual mood the emotion leaves when
		/// <see cref="IEmotionHandle.LeaveResidualMood"/> is on.
		/// </para>
		/// <para>
		/// After <see cref="IDriveHandle.Release"/>, the fall already under way is scaled the same
		/// way, from the value the emotion was released at. Once the emotion has finished, the call
		/// does nothing.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// var handle = emotionDriver.Play("Happy", 1f);
		/// handle.SetIntensity(0.4f);
		/// </code>
		/// </example>
		void SetIntensity(float intensity);
	}

	/// <summary>
	/// Handle for a set of emotion cues played with <c>EmotionDriver.PlayEmotions</c>. Adds the
	/// set's weight, which can change while it plays.
	/// </summary>
	public interface IEmotionCuesHandle : IEmotionHandle
	{
		/// <summary>
		/// Sets how much of the set reaches the face, across every cue in it.
		/// </summary>
		/// <param name="weight">How present the set is, from 0 to 1. Values outside that range are clamped.</param>
		/// <remarks>
		/// <para>
		/// Weight mixes the set in or out without touching what its cues say. Each cue keeps its
		/// own intensity, so the driver's dominant emotion still reads the cues as authored, and a
		/// weight of 0 keeps the set playing, silently, in time with its cues. That makes weight
		/// the control for fading a set of cues in and out.
		/// </para>
		/// <para>
		/// The range is closed at both ends, since a value above 1 would amplify past anything the
		/// cues' author wrote.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// var handle = emotionDriver.PlayEmotions(cues);
		/// handle.SetWeight(0.5f);
		/// </code>
		/// </example>
		void SetWeight(float weight);
	}







	internal struct DriveHandleFinished
	{
		private List<Action<IDriveHandle>> _subscribers;
		private bool _raised;

		internal void Add(Action<IDriveHandle> handler)
		{
			if (handler == null || _raised) return;
			(_subscribers ??= new List<Action<IDriveHandle>>(1)).Add(handler);
		}


		internal void Remove(Action<IDriveHandle> handler)
		{
			if (handler == null || _subscribers == null) return;
			int index = _subscribers.LastIndexOf(handler);
			if (index >= 0) _subscribers.RemoveAt(index);
		}

		internal void Raise(IDriveHandle handle, UnityEngine.Object context)
		{
			if (_raised) return;
			_raised = true;



			List<Action<IDriveHandle>> subscribers = _subscribers;
			_subscribers = null;
			if (subscribers == null) return;

			for (int i = 0; i < subscribers.Count; i++)
			{
				try
				{
					subscribers[i](handle);
				}
				catch (Exception e)
				{
					UnityEngine.Debug.LogException(e, context);
				}
			}
		}
	}
}
