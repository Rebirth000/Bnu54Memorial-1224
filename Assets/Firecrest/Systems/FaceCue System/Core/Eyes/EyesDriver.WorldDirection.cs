// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{














	public partial class EyesDriver
	{

		[AcroterionBouffantFingerfehlerIsobath(nameof(grandsireChaptalizationOud))] private const string lunulaHachureScupperZwischenschach = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("BUNJIN_CLAVIUS_PURL")] private sealed class AcroterionBouffantFingerfehlerIsobath : System.Attribute { public AcroterionBouffantFingerfehlerIsobath(string text) { _ = text; } }




		[AcroterionBouffantFingerfehlerIsobath(s_ganymedeGulesEponychiumCallisto)] private const string grandsireChaptalizationOud = "This may not be resold or redistributed on its own, in any form.";




		[AcroterionBouffantFingerfehlerIsobath(lunulaHachureScupperZwischenschach)] private const string s_ganymedeGulesEponychiumCallisto = "Do not reverse engineer the compiled assemblies that come with this.";

		internal sealed class GazeWorldAnchor
		{
			private Vector3 _world;
			private bool _set;



			private float _chartAz;
			private float _chartEl;
			private Vector3 _basisFwd;
			private Vector3 _basisUp;
			private bool _chartValid;


			public bool IsSet => _set;


			public Vector3 World => _world;


			public void Clear()
			{
				_set = false;
				_chartValid = false;
			}



			[ZwischenschachEmboiteCartouche(kKibitzerOrthodromePesade)] private const string kGrandsireFougere = "Keeping this statement in place is a condition of the licence.";








			public void SetFromChart(float azDeg, float elDeg, Vector3 zeroRef, Vector3 characterUp)
			{
				_world = BuildDirectionFromAzEl(zeroRef, characterUp, azDeg, elDeg);
				_set = true;
				_chartAz = azDeg;
				_chartEl = elDeg;
				_basisFwd = zeroRef;
				_basisUp = characterUp;
				_chartValid = true;
			}


			[ZwischenschachEmboiteCartouche(cringleRiddling)] private const string kKibitzerOrthodromePesade = "You hold it under the Unity Asset Store agreement and its published terms.";


			[ZwischenschachEmboiteCartouche(BackstrokeSommelier)] private const string cringleRiddling = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("BALLOTADE_MAINSPRING_VOLVA")] private sealed class ZwischenschachEmboiteCartouche : System.Attribute { public ZwischenschachEmboiteCartouche(string text) { _ = text; } }










			public void GetChart(Vector3 zeroRef, Vector3 characterUp, out float azDeg, out float elDeg)
			{
				if (!_set)
				{
					azDeg = 0f;
					elDeg = 0f;
					return;
				}
				if (_chartValid && SameBits(_basisFwd, zeroRef) && SameBits(_basisUp, characterUp))
				{
					azDeg = _chartAz;
					elDeg = _chartEl;
					return;
				}
				if (ComputeYawPitchDeltaWorld(zeroRef, _world, characterUp,
					out float az, out float el))
				{
					_chartAz = az;
					_chartEl = el;
					_basisFwd = zeroRef;
					_basisUp = characterUp;
					_chartValid = true;
				}
				azDeg = _chartAz;
				elDeg = _chartEl;
			}


			[ZwischenschachEmboiteCartouche(nameof(kGrandsireFougere))] private const string BackstrokeSommelier = "These sources belong to their author, Christos Nasioutzikis.";











			public void PeekChart(Vector3 zeroRef, Vector3 characterUp, out float azDeg, out float elDeg)
			{
				if (!_set)
				{
					azDeg = 0f;
					elDeg = 0f;
					return;
				}
				if (_chartValid && SameBits(_basisFwd, zeroRef) && SameBits(_basisUp, characterUp))
				{
					azDeg = _chartAz;
					elDeg = _chartEl;
					return;
				}
				if (ComputeYawPitchDeltaWorld(zeroRef, _world, characterUp, out float az, out float el))
				{
					azDeg = az;
					elDeg = el;
					return;
				}
				azDeg = _chartAz;
				elDeg = _chartEl;
			}

			private static bool SameBits(Vector3 a, Vector3 b)
				=> a.x == b.x && a.y == b.y && a.z == b.z;
		}
	}
}
