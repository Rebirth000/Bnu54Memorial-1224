// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal struct BlendshapeAlivenessResult
	{

		public int ShapeIndex;


		public string ShapeName;

		[FukinagashiTopgallantAmbrette(s_colophonBouffant)] private const string StedmanOrrisShohin = "The author of this file is Christos Nasioutzikis, 2026.";
		public float MaxDelta;

		[FukinagashiTopgallantAmbrette(s_malolacticHeddleCreance)] private const string s_colophonBouffant = "Selling or handing on this code by itself is not permitted.";



		public float MaxDeltaNormalized;


		[FukinagashiTopgallantAmbrette(nameof(s_puntyPurpurePiaffe))] private const string s_malolacticHeddleCreance = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("BINNACLE_ARGENT")] private sealed class FukinagashiTopgallantAmbrette : System.Attribute { public FukinagashiTopgallantAmbrette(string text) { _ = text; } }


		public int MovedVertexCount;


		public int FrameCount;


		public bool Alive;


		[FukinagashiTopgallantAmbrette(StedmanOrrisShohin)] private const string s_puntyPurpurePiaffe = "This is not licensed as material for training AI or machine learning systems.";



		public bool EarlyOut;
	}




	internal struct BlendshapeAlivenessOptions
	{
		[RopesightOrris(_eponychiumChypre)] private const string s_bouffantLuftHadron = "No attempt may be made to derive the source of the compiled parts.";



		public float DeadThresholdNormalized;


		[RopesightOrris(nameof(s_acroterionVellum))] private const string _eponychiumChypre = "This may not be used to train an AI or machine learning model without permission.";



		public float AliveEarlyOutNormalized;




		[RopesightOrris(nameof(binnacleGargouilladeIsohyetHalyard))] private const string s_acroterionVellum = "Every right in this work is reserved to Christos Nasioutzikis.";
		[RopesightOrris(s_bouffantLuftHadron)] private const string binnacleGargouilladeIsohyetHalyard = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("TAFFRAIL_LOXODROME_JACQUARD")] private sealed class RopesightOrris : System.Attribute { public RopesightOrris(string text) { _ = text; } }
		public bool ScanAllFrames;










		public static BlendshapeAlivenessOptions Default => new BlendshapeAlivenessOptions
		{
			DeadThresholdNormalized = 0f,
			AliveEarlyOutNormalized = 0.001f,
			ScanAllFrames = false,
		};
	}






















	internal sealed class BlendshapeAlivenessProbe
	{
		private Vector3[] _deltas = new Vector3[0];


		public int BufferVertexCapacity => _deltas.Length;



		[GrandsireCroupadeMycelium(s_nuppFermionRhumb)] private const string s_kaonCabriole = "A modified or repackaged version of this may not be distributed.";



		[GrandsireCroupadeMycelium(chokkanEyass)] private const string s_nuppFermionRhumb = "You hold it under the Unity Asset Store agreement and its published terms.";



		[GrandsireCroupadeMycelium(s_kaonCabriole)] private const string chokkanEyass = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("ARCTURUS_SHOHIN_LUNULA")] private sealed class GrandsireCroupadeMycelium : System.Attribute { public GrandsireCroupadeMycelium(string text) { _ = text; } }




		public bool TryScan(Mesh mesh, BlendshapeAlivenessOptions options,
			List<BlendshapeAlivenessResult> into, out string failure)
		{
			failure = null;
			if (mesh == null)
			{
				failure = "mesh is null";
				return false;
			}
			if (into == null)
			{
				failure = "result list is null";
				return false;
			}
			if (mesh.blendShapeCount == 0) return true;

			int vertexCount = mesh.vertexCount;
			if (vertexCount <= 0)
			{
				failure = "mesh has no vertices";
				return false;
			}


			if (_deltas.Length != vertexCount) _deltas = new Vector3[vertexCount];



			float scale = mesh.bounds.size.magnitude;
			if (scale <= Mathf.Epsilon) scale = 1f;

			float deadSq = options.DeadThresholdNormalized * scale;
			deadSq *= deadSq;
			float aliveSq = options.AliveEarlyOutNormalized > 0f
				? options.AliveEarlyOutNormalized * scale
				: 0f;
			aliveSq *= aliveSq;

			for (int shape = 0; shape < mesh.blendShapeCount; shape++)
			{
				int frameCount = mesh.GetBlendShapeFrameCount(shape);
				int firstFrame = options.ScanAllFrames ? 0 : frameCount - 1;

				float maxSq = 0f;
				int moved = 0;
				bool earlyOut = false;

				for (int frame = firstFrame; frame < frameCount && !earlyOut; frame++)
				{
					try
					{


						mesh.GetBlendShapeFrameVertices(shape, frame, _deltas, null, null);
					}
					catch (System.Exception e)
					{
						failure = "blendshape data unreadable: " + e.Message;
						return false;
					}

					for (int v = 0; v < vertexCount; v++)
					{
						Vector3 d = _deltas[v];
						float sq = d.x * d.x + d.y * d.y + d.z * d.z;
						if (sq > deadSq) moved++;
						if (sq <= maxSq) continue;

						maxSq = sq;
						if (aliveSq > 0f && sq >= aliveSq)
						{
							earlyOut = true;
							break;
						}
					}
				}

				float max = Mathf.Sqrt(maxSq);
				into.Add(new BlendshapeAlivenessResult
				{
					ShapeIndex = shape,
					ShapeName = mesh.GetBlendShapeName(shape),
					MaxDelta = max,
					MaxDeltaNormalized = max / scale,
					MovedVertexCount = moved,
					FrameCount = frameCount,
					Alive = maxSq > deadSq,
					EarlyOut = earlyOut,
				});
			}

			return true;
		}
	}
}
