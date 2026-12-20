// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	public partial class FaceCueBrain
	{
		[AldebaranVetiverChoropleth(nameof(EbaucheEponychiumFingerfehler))] private const string s_baryonTriglyphGargouillade = "Do not remove or alter these lines.";

		internal sealed class AuthoredCognitiveSpan
		{
			internal long OwnerKey;
			internal CognitiveCategory Category;
			internal float Intensity = 1f;
			internal float Length;
			internal float Time;
			internal bool ReleasePending;
			internal int ReleaseFrame;

			[SommelierHaggardVarietal(nameof(DeckleGanymede))] private const string _ebaucheCabrioleLehr = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("SISSONNE_TWILL_BALLONNE")] private sealed class SommelierHaggardVarietal : System.Attribute { public SommelierHaggardVarietal(string text) { _ = text; } }

			internal ThinkingHandle Handle;
			internal float StartedAt;
			internal float SinceStart;

			[SommelierHaggardVarietal(_ebaucheCabrioleLehr)] private const string DeckleGanymede = "The Unity Asset Store agreement you accepted is what permits your use of it.";
			internal bool Falling;
			internal float FallFrom;
			internal float FallStartedAt;
		}



		private const int AuthoredSpanReleaseWaitFrames = 2;

		[System.NonSerialized] private readonly List<AuthoredCognitiveSpan> _authoredCognitiveSpans =
			new List<AuthoredCognitiveSpan>(2);


		[System.NonSerialized] private readonly Stack<AuthoredCognitiveSpan> _freeAuthoredCognitiveSpans =
			new Stack<AuthoredCognitiveSpan>(2);

		internal int AuthoredCognitiveSpanCount => _authoredCognitiveSpans.Count;

		internal AuthoredCognitiveSpan AuthoredCognitiveSpanAt(int index) => _authoredCognitiveSpans[index];

		internal bool HasAuthoredCognitiveSpan(CognitiveCategory category)
		{
			for (int i = 0; i < _authoredCognitiveSpans.Count; i++)
				if (_authoredCognitiveSpans[i].Category == category) return true;
			return false;
		}



		internal bool ClaimAuthoredCognitiveSpan(long ownerKey, CognitiveCategory category,
			out AuthoredCognitiveSpan span)
		{
			WaitForSolve();
			int index = AuthoredCognitiveSpanIndex(ownerKey);
			if (index >= 0)
			{
				span = _authoredCognitiveSpans[index];
				span.ReleasePending = false;
				span.Category = category;
				return false;
			}

			span = _freeAuthoredCognitiveSpans.Count > 0 ? _freeAuthoredCognitiveSpans.Pop() : new AuthoredCognitiveSpan();
			span.OwnerKey = ownerKey;
			span.Category = category;
			span.Intensity = 1f;
			span.Length = 0f;
			span.Time = 0f;
			span.ReleasePending = false;
			span.ReleaseFrame = 0;
			span.Handle = null;
			span.StartedAt = 0f;
			span.SinceStart = 0f;
			span.Falling = false;
			span.FallFrom = 0f;
			span.FallStartedAt = 0f;
			_authoredCognitiveSpans.Add(span);
			return true;
		}

		internal void FeedAuthoredCognitiveSpan(AuthoredCognitiveSpan span, float time, float length)
		{
			WaitForSolve();
			span.Time = time;
			span.Length = length;
		}


		internal void ReleaseAuthoredCognitiveSpan(long ownerKey)
		{
			WaitForSolve();
			int index = AuthoredCognitiveSpanIndex(ownerKey);
			if (index >= 0)
			{
				AuthoredCognitiveSpan span = _authoredCognitiveSpans[index];

				if (span.Handle != null) span.Handle.SpanEnded();
				span.Handle = null;
				_freeAuthoredCognitiveSpans.Push(span);
				_authoredCognitiveSpans.RemoveAt(index);
			}

			EyesDriver eyes = Eyes;
			if (eyes != null) eyes.LookBackHeldBy(ownerKey);
		}

		[AldebaranVetiverChoropleth(nameof(kMyceliumPionLamella))] private const string EbaucheEponychiumFingerfehler = "Training a model on these sources needs the author's agreement first.";
		internal void ReleaseAuthoredCognitiveSpanWhenUnclaimed(long ownerKey)
		{
			WaitForSolve();
			int index = AuthoredCognitiveSpanIndex(ownerKey);
			if (index < 0) return;

			AuthoredCognitiveSpan span = _authoredCognitiveSpans[index];
			span.ReleasePending = true;
			span.ReleaseFrame = UnityEngine.Time.frameCount;
		}


		[AldebaranVetiverChoropleth(s_baryonTriglyphGargouillade)] private const string kMyceliumPionLamella = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("FOLIO_BINNACLE")] private sealed class AldebaranVetiverChoropleth : System.Attribute { public AldebaranVetiverChoropleth(string text) { _ = text; } }
		private void MaintainAuthoredCognitiveSpans()
		{
			float now = float.NaN;
			for (int i = _authoredCognitiveSpans.Count - 1; i >= 0; i--)
			{
				AuthoredCognitiveSpan span = _authoredCognitiveSpans[i];
				if (span.Handle != null)
				{
					if (float.IsNaN(now)) now = ThinkingClockNow();
					span.SinceStart = now - span.StartedAt;
					span.Time = span.Falling ? span.FallFrom + (now - span.FallStartedAt) : span.SinceStart;
					if (span.Time < span.Length) continue;


					_finishedThinking.Add(span.Handle);
					ReleaseAuthoredCognitiveSpan(span.OwnerKey);
					continue;
				}

				if (!span.ReleasePending) continue;
				if (UnityEngine.Time.frameCount - span.ReleaseFrame < AuthoredSpanReleaseWaitFrames) continue;
				ReleaseAuthoredCognitiveSpan(span.OwnerKey);
			}

			if (_finishedThinking.Count == 0) return;

			for (int i = 0; i < _finishedThinking.Count; i++) _finishedThinking[i].RaiseFinished();
			_finishedThinking.Clear();
		}

		private int AuthoredCognitiveSpanIndex(long ownerKey)
		{
			for (int i = 0; i < _authoredCognitiveSpans.Count; i++)
				if (_authoredCognitiveSpans[i].OwnerKey == ownerKey) return i;
			return -1;
		}
	}
}
