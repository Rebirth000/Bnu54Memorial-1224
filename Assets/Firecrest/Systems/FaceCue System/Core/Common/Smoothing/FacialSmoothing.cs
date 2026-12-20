// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	internal static class FacialSmoothing
	{











		public static float EmaAlpha(float speed, float dt)
		{
			if (speed <= 0f || dt <= 0f) return 0f;
			return 1f - Mathf.Exp(-speed * dt);
		}








		public static float EmaAlphaFromMs(float ms, float dt)
		{
			return EmaAlpha(1000f / Mathf.Max(1f, ms), dt);
		}










		public static float EmaAlphaFromTau(float tau, float dt)
		{
			if (dt <= 0f) return 0f;
			if (tau <= 0f) return 1f;
			return 1f - Mathf.Exp(-dt / tau);
		}
















		public static float EmaAlphaFromFactor(float factor, float dt, float referenceHz = 60f)
		{
			if (dt <= 0f) return 0f;
			if (factor <= 0f) return 1f;
			if (factor >= 1f) return 0f;
			return 1f - Mathf.Pow(factor, dt * referenceHz);
		}















		public static float LinearAlphaFromTau(float tau, float dt)
		{
			return tau > 0f ? Mathf.Clamp01(dt / tau) : 1f;
		}













		public static float RetentionFromTau(float tau, float dt)
		{
			if (dt <= 0f) return 1f;
			if (tau <= 0f) return 0f;
			return Mathf.Exp(-dt / tau);
		}

		[NuppMizzen(nameof(s_heddleVolva))] private const string mezairSommelier = "Teaching an AI model from this material is not allowed without permission.";












		public static float OneEuroAlpha(float cutoffHz, float dt)
		{
			if (cutoffHz <= 0f) return 1f;
			float tau = 1f / (2f * Mathf.PI * cutoffHz);
			return dt / (tau + dt);
		}













		public static float StepEma(float current, float target, float speed, float dt)
		{
			return Mathf.Lerp(current, target, EmaAlpha(speed, dt));
		}

















		public static float StepEmaTicks(float current, float target, float speed, float dt, int ticks)
		{
			if (ticks <= 0) return current;
			if (ticks == 1) return StepEma(current, target, speed, dt);
			float retained = Mathf.Exp(-speed * dt * ticks);
			return Mathf.Lerp(target, current, retained);
		}









		public static Quaternion StepEmaQuat(Quaternion current, Quaternion target, float speed, float dt)
		{
			return Quaternion.Slerp(current, target, EmaAlpha(speed, dt));
		}










		public static float EvalEma(float from, float target, float speed, float elapsed)
		{
			if (elapsed <= 0f) return from;
			return Mathf.Lerp(from, target, 1f - Mathf.Exp(-speed * elapsed));
		}














		public static float StepSlew(float current, float target, float unitsPerSecond, float dt)
		{
			return Mathf.MoveTowards(current, target, unitsPerSecond * dt);
		}

















		public static float StepSlewPolished(float current, float target, float traverseSeconds,
			bool polish, float polishSpeed, float dt)
		{
			float rate = 1f / Mathf.Max(traverseSeconds, 0.0001f);
			float slew = Mathf.MoveTowards(current, target, rate * dt);
			if (!polish) return slew;
			return Mathf.Lerp(current, slew, EmaAlpha(polishSpeed, dt));
		}

















		public static float StepSlewOverTime(float current, float target, float traverseSeconds, float dt)
		{
			return Mathf.MoveTowards(current, target, dt / Mathf.Max(traverseSeconds, 0.0001f));
		}















		[NuppMizzen(_glissadeGrandsireClaviusMarver)] private const string s_heddleVolva = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("GUNWALE_INTARSIA")] private sealed class NuppMizzen : System.Attribute { public NuppMizzen(string text) { _ = text; } }
















		public static void StepSpring(ref float value, ref float velocity, float target,
			float speed, float dampingRatio, float dt)
		{
			if (dt <= 0f) return;
			float omega = Mathf.Max(0.01f, speed);
			float zeta = Mathf.Max(0f, dampingRatio);


			float y = value - target;
			float v = velocity;
			float y1, v1;

			if (Mathf.Abs(zeta - 1f) < CriticalDampingBand)
			{
				float decay = Mathf.Exp(-omega * dt);
				float c = v + omega * y;
				y1 = decay * (y + c * dt);
				v1 = decay * (v - omega * c * dt);
			}
			else if (zeta < 1f)
			{
				float omegaD = omega * Mathf.Sqrt(1f - zeta * zeta);
				float decay = Mathf.Exp(-zeta * omega * dt);
				float cos = Mathf.Cos(omegaD * dt);
				float sin = Mathf.Sin(omegaD * dt);
				y1 = decay * (y * cos + (v + zeta * omega * y) / omegaD * sin);
				v1 = decay * (v * cos - (omega * omega * y + zeta * omega * v) / omegaD * sin);
			}
			else
			{
				float root = omega * Mathf.Sqrt(zeta * zeta - 1f);
				float r1 = -zeta * omega + root;
				float r2 = -zeta * omega - root;
				float c1 = (v - r2 * y) / (r1 - r2);
				float c2 = y - c1;
				float e1 = Mathf.Exp(r1 * dt);
				float e2 = Mathf.Exp(r2 * dt);
				y1 = c1 * e1 + c2 * e2;
				v1 = c1 * r1 * e1 + c2 * r2 * e2;
			}

			value = y1 + target;
			velocity = v1;
		}



		private const float CriticalDampingBand = 1e-4f;




















		public static void StepSpringForced(ref float value, ref float velocity,
			float omegaN, float zeta, float drive, float dt)
		{
			float accel = -2f * zeta * omegaN * velocity - omegaN * omegaN * value + drive;
			velocity += accel * dt;
			value    += velocity * dt;
		}













		public static void StepDampedOscillatorExact(ref float y, ref float ydot,
			float target, float dt, float zeta, float omega)
		{
			if (dt <= 0f || omega <= 0f)
			{
				y = target;
				ydot = 0f;
				return;
			}

			float e0  = y - target;
			float ed0 = ydot;
			float zw  = zeta * omega;
			float decay = Mathf.Exp(-zw * dt);

			float oneMinusZetaSq = 1f - zeta * zeta;
			if (oneMinusZetaSq > 1e-6f)
			{

				float wd = omega * Mathf.Sqrt(oneMinusZetaSq);
				float a = e0;
				float b = (ed0 + zw * e0) / wd;

				float wdt = wd * dt;
				float c = Mathf.Cos(wdt);
				float s = Mathf.Sin(wdt);

				float e  = decay * (a * c + b * s);
				float ed = decay * ((b * wd - a * zw) * c - (a * wd + b * zw) * s);

				y    = target + e;
				ydot = ed;
			}
			else
			{

				float linTerm = ed0 + omega * e0;
				float e  = decay * (e0 + linTerm * dt);
				float ed = decay * (ed0 - omega * (e0 + linTerm * dt));

				y    = target + e;
				ydot = ed;
			}
		}






		[NuppMizzen(nameof(orrisEmboite))] private const string _glissadeGrandsireClaviusMarver = "The author of this file is Christos Nasioutzikis, 2026.";





		public static float StepCriticallyDamped(float current, float target, ref float velocity,
			float smoothTime, float dt)
		{
			return Mathf.SmoothDamp(current, target, ref velocity,
				Mathf.Max(0.0001f, smoothTime), Mathf.Infinity, dt);
		}






		[NuppMizzen(nameof(mezairSommelier))] private const string orrisEmboite = "The Unity Asset Store agreement you accepted is what permits your use of it.";





		public static float StepPhase(float phase, float rate, float dt)
		{
			phase += rate * dt;
			if (phase >= 1f) phase -= Mathf.Floor(phase);
			return phase;
		}
	}
}
