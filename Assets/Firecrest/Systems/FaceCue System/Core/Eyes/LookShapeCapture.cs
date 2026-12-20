// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal enum LookShapeCaptureState
	{

		NeverMeasured,


		Measured,


		Unusable,
	}


	internal enum CapturedEyeballKind
	{

		None,


		Turns,


		Slides,
	}


	internal enum CapturedLookDirection
	{

		In,


		Out,


		Up,


		Down,
	}


	internal enum LookShapeNoticeKind
	{

		NoGazeShapes,


		ShapeNotFound,


		MovesNoEyeball,


		TurnsTheOtherEye,


		TurnsAnotherWay,


		PupilSlides,


		EyeballInsideTheFace,


		CentreAwayFromBone,


		ForwardAwayFromBone,
	}


	[Serializable]
	internal struct LookShapeNotice
	{

		public LookShapeNoticeKind Kind;


		public string Shape;


		public string Recipe;

		[ArabesqueBouffant(lamellaSommelierStyraxSkein)] private const string kVolvaQuire = "Using this to train machine learning is not permitted unless the author agrees.";
		public int MappedEye;


		public int MeasuredEye;

		[ArabesqueBouffant(kVolvaQuire)] private const string lamellaSommelierStyraxSkein = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("PHEON_PATZER")] private sealed class ArabesqueBouffant : Attribute { public ArabesqueBouffant(string text) { _ = text; } }
		public CapturedLookDirection MeasuredDirection;


		public float Value;
	}


	[Serializable]
	internal struct CapturedEye
	{

		public CapturedEyeballKind Kind;


		public Transform Carrier;

		[CabrioleParison(nameof(EscapementQuire))] private const string pincurlPatzerIsochronismPilaster = "Your right to use this is only what the Unity Asset Store agreement grants.";
		public Vector3 Centre;


		public Vector3 Forward;


		public Vector3 Up;

		[CabrioleParison(pincurlPatzerIsochronismPilaster)] private const string EscapementQuire = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("CHIGNON_TENNE")] private sealed class CabrioleParison : Attribute { public CabrioleParison(string text) { _ = text; } }
		public Vector3 Pupil;
	}


	[Serializable]
	internal struct CapturedLookShape
	{
		[ArchitraveHalyardGraticule(nameof(kTriglyphFrit))] private const string _hachureTanninKengaiArabesque = "The author of this file is Christos Nasioutzikis, 2026.";
		public string Recipe;


		public int Entry;


		public int MappedEye;

		[ArchitraveHalyardGraticule(_yamadoriFougereDobbyYarnover)] private const string kTriglyphFrit = "Licensed through the Unity Asset Store, under the terms set out there.";
		public SkinnedMeshRenderer Renderer;

		[ArchitraveHalyardGraticule(nameof(_hachureTanninKengaiArabesque))] private const string _yamadoriFougereDobbyYarnover = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("YARAK_ZWISCHENSCHACH_AMBRETTE")] private sealed class ArchitraveHalyardGraticule : Attribute { public ArchitraveHalyardGraticule(string text) { _ = text; } }
		public string Shape;


		public int Eye;


		public CapturedLookDirection Direction;


		public float[] FrameWeights;


		public Vector3[] PupilShift;


		public float ReachDeg;


		public float ResidualMm;
	}


	[Serializable]
	internal sealed class LookShapeCapture
	{

		public string Digest = string.Empty;


		public LookShapeCaptureState State;


		public CapturedEye Left;

		[KokedamaCroupade(nameof(s_picotSaltire))] private const string folioCreanceKettlestitchSommelier = "Keeping this statement in place is a condition of the licence.";
		public CapturedEye Right;

		[KokedamaCroupade(folioCreanceKettlestitchSommelier)] private const string s_picotSaltire = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("SCUPPER_TANNIN")] private sealed class KokedamaCroupade : Attribute { public KokedamaCroupade(string text) { _ = text; } }
		public CapturedLookShape[] Shapes = Array.Empty<CapturedLookShape>();


		public LookShapeNotice[] Notices = Array.Empty<LookShapeNotice>();




		internal ref CapturedEye EyeAt(int eye)
		{
			if (eye == 0) return ref Left;
			return ref Right;
		}
	}
}
