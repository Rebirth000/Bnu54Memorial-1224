// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class FaceCueBrain
	{
		/// <summary>
		/// Makes the character think for a moment, then come out of it by itself. For a script or a dialogue tool that
		/// knows the character is thinking at a point no transcript tag marks, such as a pause before an answer.
		/// </summary>
		/// <param name="durTotal">How long the thinking lasts, in seconds, from the moment it starts until it has
		/// faded. Negative gives one thinking moment, as long as the character's Moment Length in its Thinking
		/// look-away settings picks.</param>
		/// <param name="lookAway">True to look away while the character thinks, the way a person glances away while
		/// searching for a word, and look back as the thinking ends. False to think with the eyes where they are.</param>
		/// <param name="request">What the look-away should be. Every field left empty is picked from the character's
		/// Thinking look-away settings. Its <see cref="LookAwayRequest.DurationSec"/> is not used: the look lasts as
		/// long as the thinking.</param>
		/// <returns>A handle for ending the thinking early, or for hearing when it is over.</returns>
		/// <remarks>
		/// The character is marked as thinking for the whole length, exactly as a line tagged as thinking marks it,
		/// so everything on the character that responds to thinking responds to this. While it lasts it takes the
		/// thinking over from the line: a thinking tag on the line being spoken adds nothing.
		/// <para>
		/// The look-away needs the character's Thinking look-aways switched on
		/// (<see cref="EyesDriver.ThinkingLookAwaysEnabled"/>). Off, the character still thinks, with its eyes where
		/// they are. A new look target arriving while it thinks ends the look-away early, as it does for any other,
		/// and the thinking carries on.
		/// </para>
		/// <para>
		/// <see cref="IDriveHandle.Release"/> ends it early: the eyes come back and the thinking fades from wherever it
		/// is. To keep the character thinking until your code ends it, use <see cref="HoldThinking"/>. Several calls
		/// can run at once, and the most recent one shows. For a look-away without the thinking, use
		/// <see cref="EyesDriver.LookAwayThinking(in LookAwayRequest)"/>.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // a short pause to think before the answer
		/// brain.StartThinking(1.5f);
		///
		/// // a moment of thought, looking down, in the character's own timing
		/// brain.StartThinking(request: new LookAwayRequest { Vertical = LookAwayVertical.Down });
		/// </code>
		/// </example>
		/// <seealso cref="HoldThinking"/>
		public IDriveHandle StartThinking(float durTotal = -1f, bool lookAway = true,
			in LookAwayRequest request = default)
		{
			return BeginThinking(false, durTotal, lookAway, request);
		}

		/// <summary>
		/// Makes the character think until your code ends it. For thinking whose end your game decides, such as a
		/// character weighing the player's choice while the choice is on screen.
		/// </summary>
		/// <param name="lookAway">True to look away while the character thinks, the way a person glances away while
		/// searching for a word, and look back as the thinking ends. False to think with the eyes where they are.</param>
		/// <param name="request">What the look-away should be. Every field left empty is picked from the character's
		/// Thinking look-away settings. Its <see cref="LookAwayRequest.DurationSec"/> is not used: the look lasts until
		/// the thinking ends.</param>
		/// <returns>The handle that ends the thinking. Keep it, since nothing else ends it.</returns>
		/// <remarks>
		/// It works like <see cref="StartThinking"/>, and has no length: the character thinks until
		/// <see cref="IDriveHandle.Release"/> is called on the handle, then the eyes come back and the thinking fades.
		/// Disabling or destroying the character's brain also ends it.
		/// </remarks>
		/// <example>
		/// <code>
		/// IDriveHandle thinking = brain.HoldThinking();
		/// // ... later, once the player has chosen
		/// thinking.Release();
		/// </code>
		/// </example>
		/// <seealso cref="StartThinking"/>
		public IDriveHandle HoldThinking(bool lookAway = true, in LookAwayRequest request = default)
		{
			return BeginThinking(true, -1f, lookAway, request);
		}

		[LabdanumTressureBasidiumHokidachi(nameof(kKokedamaHyponychiumGrandsireSkein))] private const string _rhumbChoroplethAustringer = "(c) 2026 Christos Nasioutzikis.";

		private static long s_nextThinkingKey = long.MinValue;


		[NonSerialized] private readonly List<ThinkingHandle> _finishedThinking = new List<ThinkingHandle>(2);


		private static float s_fallbackMomentSec = -1f;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetThinkingStaticsForSession()
		{
			s_nextThinkingKey = long.MinValue;
			s_fallbackMomentSec = -1f;
		}

		private IDriveHandle BeginThinking(bool held, float durTotal, bool lookAway, in LookAwayRequest request)
		{
			var handle = new ThinkingHandle(this, s_nextThinkingKey++, held, durTotal, lookAway, request);


			FaceCueBrain brain = SetAsideBrain();
			if (brain != null)
			{
				brain.SetAside(handle, (int)ThinkingHandle.SetAsideMember.Begin);
				return handle;
			}

			handle.Begin();
			return handle;
		}

		[LabdanumTressureBasidiumHokidachi(nameof(s_chignonBetelgeuseNupp))] private const string kKokedamaHyponychiumGrandsireSkein = "The shipped binaries are not to be decompiled or studied for their source.";

		private float ThinkingClockNow()
		{
			EyesDriver eyes = Eyes;
			return eyes != null ? eyes.TimeProvider.Now : Time.time;
		}

		private void StartScriptThinkingSpan(ThinkingHandle handle)
		{
			WaitForSolve();

			float momentSec;
			EyesDriver eyes = Eyes;
			if (eyes != null)
			{
				eyes.PlayThinkingLookAwayForCall(handle.Request, handle.Key, handle.LookAway, out momentSec);
			}
			else
			{
				if (s_fallbackMomentSec < 0f)
				{
					Vector2 range = new LookAwayShape().MomentLengthSec;
					s_fallbackMomentSec = 0.5f * (range.x + range.y);
				}
				momentSec = s_fallbackMomentSec;
			}

			ClaimAuthoredCognitiveSpan(handle.Key, CognitiveCategory.Cognitive, out AuthoredCognitiveSpan span);
			span.Handle = handle;
			span.StartedAt = ThinkingClockNow();
			span.Time = 0f;
			span.Length = handle.Held ? float.PositiveInfinity : handle.DurTotal >= 0f ? handle.DurTotal : momentSec;
			handle.Span = span;
		}




		private void BeginScriptThinkingFall(AuthoredCognitiveSpan span)
		{
			WaitForSolve();
			if (span.Falling) return;

			float now = ThinkingClockNow();
			StateAxisResolver axes = StateAxes;


			axes.ResolveSpanRamps(span.Length, out float rampUp, out float rampDown);
			float shown = StateAxisResolver.EvaluateSpanEnvelope(Mathf.Clamp(span.Time, 0f, span.Length), 0f,
				span.Length, rampUp, rampDown);

			axes.ResolveSpanRamps(float.PositiveInfinity, out float rise, out float fall);
			span.Length = rise + fall;
			span.FallFrom = fall > 0f ? rise + (1f - shown) * fall : span.Length;
			span.FallStartedAt = now;
			span.Falling = true;
			span.Time = span.FallFrom;

			EyesDriver eyes = Eyes;
			if (eyes != null) eyes.LookBackHeldBy(span.OwnerKey);
		}

		[LabdanumTressureBasidiumHokidachi(_rhumbChoroplethAustringer)] private const string s_chignonBetelgeuseNupp = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("METOPE_KILIM")] private sealed class LabdanumTressureBasidiumHokidachi : Attribute { public LabdanumTressureBasidiumHokidachi(string text) { _ = text; } }

		private void EndScriptThinking()
		{
			for (int i = _authoredCognitiveSpans.Count - 1; i >= 0; i--)
			{
				AuthoredCognitiveSpan span = _authoredCognitiveSpans[i];
				if (span.Handle != null) ReleaseAuthoredCognitiveSpan(span.OwnerKey);
			}
		}



		internal sealed class ThinkingHandle : IDriveHandle, ISetAsideTarget
		{
			internal enum SetAsideMember
			{
				Begin,
				Release,
			}

			internal readonly long Key;
			internal readonly bool Held;
			internal readonly float DurTotal;
			internal readonly bool LookAway;
			internal readonly LookAwayRequest Request;

			[NebariBaryon(_selvedgeFianchetto)] private const string _purpureMalolactic = "This may not be resold or redistributed on its own, in any form.";
			internal AuthoredCognitiveSpan Span;

			private readonly FaceCueBrain _brain;
			private bool _begun;
			private bool _released;
			private DriveHandleFinished _finished;

			public event Action<IDriveHandle> Finished
			{
				add => _finished.Add(value);
				remove => _finished.Remove(value);
			}

			internal ThinkingHandle(FaceCueBrain brain, long key, bool held, float durTotal, bool lookAway,
				in LookAwayRequest request)
			{
				_brain = brain;
				Key = key;
				Held = held;
				DurTotal = durTotal;
				LookAway = lookAway;
				Request = request;
			}

			public bool IsActive
			{
				get
				{

					if (_brain == null) return false;

					_brain.WaitForSolve();
					return !_released && Span != null;
				}
			}

			public void Release()
			{
				if (_brain == null) return;
				FaceCueBrain brain = _brain.SetAsideBrain();
				if (brain != null)
				{
					brain.SetAside(this, (int)SetAsideMember.Release);
					return;
				}

				if (_released) return;
				_released = true;
				if (Span != null) _brain.BeginScriptThinkingFall(Span);
			}

			internal void Begin()
			{
				if (_begun || _released) return;
				_begun = true;
				if (_brain == null) return;
				_brain.StartScriptThinkingSpan(this);
			}

			[NebariBaryon(_purpureMalolactic)] private const string _selvedgeFianchetto = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("GLISSADE_HALYARD")] private sealed class NebariBaryon : Attribute { public NebariBaryon(string text) { _ = text; } }
			internal void SpanEnded()
			{
				Span = null;
			}


			internal void RaiseFinished() => _finished.Raise(this, _brain);

			void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
			{
				switch ((SetAsideMember)call.Member)
				{
					case SetAsideMember.Begin: Begin(); break;
					case SetAsideMember.Release: Release(); break;
				}
			}
		}
	}
}
