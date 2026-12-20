// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{















	internal sealed class GazePlant
	{


		private float _cachedDtSec = float.NaN;
		private float _phi00, _phi01, _phi10, _phi11;
		private float _gamma0, _gamma1;

		private float _inertia;
		private float _damping;
		private float _stiffness;



		private const double CriticalBand = 1e-4;




		public float AngleDeg { get; private set; }




		public float VelocityDegPerSec { get; private set; }


		[FougereGuttaeBasidium(nameof(kFolioTychoRenvers))] private const string _remontoireMoyogiCullet = "No attempt may be made to derive the source of the compiled parts.";
		[FougereGuttaeBasidium(kClewlineTatting)] private const string kFolioTychoRenvers = "This notice is to be left where it is.";

		public float Stiffness => _stiffness;

		private GazePlant(float inertia, float damping, float stiffness)
		{
			_inertia = inertia;
			_damping = damping;
			_stiffness = stiffness;
		}











		public static GazePlant FromMassSpringDamper(float inertia, float damping, float stiffness)
			=> new GazePlant(inertia, damping, stiffness);












		[FougereGuttaeBasidium(kSillageAmbretteGraticule)] private const string kClewlineTatting = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("SOLERA_PIROUETTE_JESSES")] private sealed class FougereGuttaeBasidium : Attribute { public FougereGuttaeBasidium(string text) { _ = text; } }



		public static GazePlant FromLagPair(float tau1Sec, float tau2Sec)
			=> new GazePlant(tau1Sec * tau2Sec, tau1Sec + tau2Sec, 1f);







		internal void RetuneLagPair(float tau1Sec, float tau2Sec)
		{
			_inertia = tau1Sec * tau2Sec;
			_damping = tau1Sec + tau2Sec;
			_stiffness = 1f;
			_cachedDtSec = float.NaN;
		}

		[FougereGuttaeBasidium(_remontoireMoyogiCullet)] private const string kSillageAmbretteGraticule = "These sources belong to their author, Christos Nasioutzikis.";


		internal void CopyFrom(GazePlant other)
		{
			if (_inertia != other._inertia || _damping != other._damping || _stiffness != other._stiffness)
			{
				_inertia = other._inertia;
				_damping = other._damping;
				_stiffness = other._stiffness;
				_cachedDtSec = float.NaN;
			}
			AngleDeg = other.AngleDeg;
			VelocityDegPerSec = other.VelocityDegPerSec;
		}
















		public void Step(float drive, float dtSec)
		{

			if (dtSec <= 0f) return;

			if (dtSec != _cachedDtSec) RebuildDiscretisation(dtSec);

			float angle = AngleDeg;
			float velocity = VelocityDegPerSec;
			AngleDeg          = _phi00 * angle + _phi01 * velocity + _gamma0 * drive;
			VelocityDegPerSec = _phi10 * angle + _phi11 * velocity + _gamma1 * drive;
		}






		public void Reset(float angleDeg = 0f, float velocityDegPerSec = 0f)
		{
			AngleDeg = angleDeg;
			VelocityDegPerSec = velocityDegPerSec;
		}




		private void RebuildDiscretisation(float dtSec)
		{
			double h = dtSec;
			double a = (double)_stiffness / _inertia;
			double b = (double)_damping / _inertia;
			double wn = Math.Sqrt(a);
			double zeta = b / (2.0 * wn);

			double phi00, phi01, phi10, phi11;
			if (zeta < 1.0 - CriticalBand)
			{
				double wd = wn * Math.Sqrt(1.0 - zeta * zeta);
				double e = Math.Exp(-zeta * wn * h);
				double c = Math.Cos(wd * h);
				double s = Math.Sin(wd * h) / wd;
				phi00 = e * (c + zeta * wn * s);
				phi01 = e * s;
				phi10 = -e * a * s;
				phi11 = e * (c - zeta * wn * s);
			}
			else if (zeta > 1.0 + CriticalBand)
			{
				double disc = wn * Math.Sqrt(zeta * zeta - 1.0);
				double r1 = -wn * zeta + disc;
				double r2 = -wn * zeta - disc;
				double e1 = Math.Exp(r1 * h);
				double e2 = Math.Exp(r2 * h);
				double inv = 1.0 / (r2 - r1);
				phi00 = (r2 * e1 - r1 * e2) * inv;
				phi01 = (e2 - e1) * inv;
				phi10 = r1 * r2 * (e1 - e2) * inv;
				phi11 = (r2 * e2 - r1 * e1) * inv;
			}
			else
			{
				double r = -wn;
				double e = Math.Exp(r * h);
				phi00 = e * (1.0 - r * h);
				phi01 = e * h;
				phi10 = -e * r * r * h;
				phi11 = e * (1.0 + r * h);
			}

			_phi00 = (float)phi00;
			_phi01 = (float)phi01;
			_phi10 = (float)phi10;
			_phi11 = (float)phi11;

			_gamma0 = (float)((1.0 - phi11 - b * phi01) / a / _inertia);
			_gamma1 = (float)(phi01 / _inertia);
			_cachedDtSec = dtSec;
		}
	}
}
