// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class EyesDriver
	{
		[SerializeField] private LookShapeCapture _lookShapeCapture = new LookShapeCapture();

		internal const float DefaultEyeballBendToleranceMm = 0.05f;

		[GraticuleGulesChenille(kDobbyTerroirCartouche)] private const string kEntablatureHadronBaryonCaters = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("CHOROPLETH_MOYOGI")] private sealed class GraticuleGulesChenille : System.Attribute { public GraticuleGulesChenille(string text) { _ = text; } }

		[Tooltip("How much an eyeball may bend as its look shapes turn it and still be measured as the eyeball. An eyeball " +
		         "skinned to an eye bone is allowed more on its own.\n\n" +
		         "Lower: only an eyeball that turns as one solid piece is measured.\n" +
		         "Higher: an eyeball that bends a little as it turns still measures, but lashes or lids may be taken for it.")]
		[SerializeField, Min(0.001f)] private float _eyeballBendToleranceMm = DefaultEyeballBendToleranceMm;


		internal LookShapeCapture LookShapes => _lookShapeCapture ??= new LookShapeCapture();

		[GraticuleGulesChenille(nameof(kEntablatureHadronBaryonCaters))] private const string kDobbyTerroirCartouche = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		internal bool HasMeasuredLookShapes => _lookShapeCapture != null && !string.IsNullOrEmpty(_lookShapeCapture.Digest);


		internal float EyeballBendToleranceMm
		{
			get => _eyeballBendToleranceMm;
			set => _eyeballBendToleranceMm = Mathf.Max(0.001f, value);
		}

#if UNITY_EDITOR


		private const float LookShapeEyeBoneBendShare = 0.05f;

		private const float LookShapeMinTurnDeg = 0.5f;

		private const float LookShapeSlideMm = 0.1f;

		private const float LookShapeMovedM = 1e-5f;

		private const int LookShapeMinFaceSet = 50;

		private const float LookShapeIslandMovedShare = 0.9f;
		private const int LookShapeMinIslandVerts = 32;

		private const float LookShapePupilConeDeg = 10f;

		private const float LookShapeCentreToBoneMm = 5f;
		private const float LookShapeForwardToBoneDeg = 10f;

		private static readonly string[] s_lookRecipes =
		{
			EyesLibrary.RecipeLookIn, EyesLibrary.RecipeLookOut, EyesLibrary.RecipeLookUp, EyesLibrary.RecipeLookDown,
		};










		internal void CaptureLookShapes()
		{
			if (Application.isPlaying) return;
			_lookShapeCapture = MeasureLookShapes();

			if (_eyeStandInsMade) RemoveEyeStandIns();
		}




		internal bool LookShapeDigestMatches()
			=> !HasMeasuredLookShapes
			   || string.Equals(_lookShapeCapture.Digest, ComputeLookShapeDigest(), System.StringComparison.Ordinal);



		internal string ComputeLookShapeDigest()
		{
			RigMap map = LoadAndResolveEyesRigMap(registerWithComposer: false);
			var binds = new List<GazeBindSide>(16);
			CollectGazeBinds(map, binds);
			return LookShapeDigestFor(binds, _lookShapeCapture);
		}


		private string LookShapeDigestFor(List<GazeBindSide> binds, LookShapeCapture capture)
		{
			var sb = new StringBuilder(1024);
			sb.Append("v1;");
			if (binds.Count == 0) sb.Append("nobinds;").Append(_eyesRigMap != null ? _eyesRigMap.name : "-");
			foreach (GazeBindSide b in binds)
			{
				sb.Append(b.Recipe).Append(':').Append(b.Entry.ToString(CultureInfo.InvariantCulture)).Append(':')
					.Append(b.MappedEye.ToString(CultureInfo.InvariantCulture)).Append('=');
				foreach (ResolvedTarget t in b.Targets) AppendTargetFingerprint(sb, t);
				sb.Append(';');
			}
			AppendCarrierFingerprint(sb, capture != null ? capture.Left.Carrier : null);
			AppendCarrierFingerprint(sb, capture != null ? capture.Right.Carrier : null);

			if (_eyeballBendToleranceMm != DefaultEyeballBendToleranceMm)
				sb.Append("bend=").Append(_eyeballBendToleranceMm.ToString("R", CultureInfo.InvariantCulture)).Append(';');
			return Fnv1aHex(sb.ToString());
		}


		private struct GazeBindSide
		{
			public string Recipe;
			public int Entry;
			public int MappedEye;
			public ResolvedTarget[] Targets;
		}

		private static void CollectGazeBinds(RigMap map, List<GazeBindSide> into)
		{
			if (map == null) return;
			foreach (string recipeName in s_lookRecipes)
			{
				if (!map.TryGetRecipe(recipeName, out ResolvedRecipe recipe)) continue;
				foreach (ResolvedComponentGroup group in recipe.Components)
				{
					if (group.Name != EyesLibrary.ComponentGaze) continue;
					for (int e = 0; e < group.Binds.Length; e++)
					{
						ResolvedBind bind = group.Binds[e];
						if (bind.Mode == ShapeGroupMode.Unified)
						{
							if (bind.UnifiedTargets.Length > 0)
								into.Add(new GazeBindSide { Recipe = recipeName, Entry = e, MappedEye = -1, Targets = bind.UnifiedTargets });
							continue;
						}
						if (bind.LeftTargets.Length > 0)
							into.Add(new GazeBindSide { Recipe = recipeName, Entry = e, MappedEye = 0, Targets = bind.LeftTargets });
						if (bind.RightTargets.Length > 0)
							into.Add(new GazeBindSide { Recipe = recipeName, Entry = e, MappedEye = 1, Targets = bind.RightTargets });
					}
				}
			}
		}

		private static void AppendTargetFingerprint(StringBuilder sb, ResolvedTarget t)
		{
			if (t.Smr == null || t.Smr.sharedMesh == null)
			{
				sb.Append("none,");
				return;
			}
			Mesh mesh = t.Smr.sharedMesh;
			sb.Append(t.Smr.name).Append('/').Append(mesh.name).Append('/').Append(mesh.vertexCount.ToString(CultureInfo.InvariantCulture));
			if (t.BlendIndex < 0 || t.BlendIndex >= mesh.blendShapeCount)
			{
				sb.Append("/noshape,");
				return;
			}
			sb.Append('/').Append(mesh.GetBlendShapeName(t.BlendIndex));
			int frames = mesh.GetBlendShapeFrameCount(t.BlendIndex);
			var deltas = new Vector3[mesh.vertexCount];
			for (int f = 0; f < frames; f++)
			{
				mesh.GetBlendShapeFrameVertices(t.BlendIndex, f, deltas, null, null);
				double sum = 0;
				for (int i = 0; i < deltas.Length; i++) sum += deltas[i].magnitude;

				sb.Append('|').Append(mesh.GetBlendShapeFrameWeight(t.BlendIndex, f).ToString("F3", CultureInfo.InvariantCulture))
					.Append('@').Append((sum * 1e6).ToString("F0", CultureInfo.InvariantCulture));
			}
			sb.Append(',');
		}

		private static void AppendCarrierFingerprint(StringBuilder sb, Transform carrier)
			=> sb.Append("C:").Append(carrier != null ? carrier.name : "-").Append(';');




		private sealed class CaptureMesh
		{
			public SkinnedMeshRenderer Smr;
			public Mesh Mesh;
			public Vector3[] Rest;
			public int[] Island;
			public int[] IslandSize;
			public List<int>[] Near;
			public BoneWeight[] Weights;
			public Matrix4x4[] Bindposes;
			public Transform[] Bones;
		}


		private sealed class EyeballReading
		{
			public CaptureMesh Source;
			public int BlendIndex;
			public List<int> Verts;
			public int IslandId;
			public CapturedEyeballKind Kind;
			public bool InsideTheFace;
			public int Bone;
			public Matrix4x4 ToWorld;
			public Quaternion Rotation;
			public Vector3 Pivot;
			public Vector3 Centroid;
			public float AngleDeg;
			public float RmsMm;
			public float SizeMm;
			public bool OnEyeBone;
			public float SlideMm;
			public Vector3 SlideVector;
			public int Side;
			public CapturedLookDirection Direction;
			public GazeBindSide Bind;
		}



		internal LookShapeCapture MeasureLookShapes()
		{
			var capture = new LookShapeCapture { State = LookShapeCaptureState.Unusable };
			var notices = new List<LookShapeNotice>();


			RefreshHeadBoneFromBrain();
			RigMap map = LoadAndResolveEyesRigMap(registerWithComposer: false);
			var binds = new List<GazeBindSide>(16);
			CollectGazeBinds(map, binds);
			if (binds.Count == 0)
			{
				notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.NoGazeShapes, MeasuredEye = -1, MappedEye = -1 });
				capture.Notices = notices.ToArray();
				capture.Digest = LookShapeDigestFor(binds, capture);
				return capture;
			}

			Transform frame = CharacterFrame;
			Vector3 up = frame != null ? frame.up : Vector3.up;
			Vector3 right = frame != null ? frame.right : Vector3.right;
			Vector3 headPos = _headBone != null ? _headBone.position : (frame != null ? frame.position : transform.position);
			Vector3 lookFwd = _headBone != null ? (_headBone.rotation * HeadOpticalFwd).normalized
				: (frame != null ? frame.forward : transform.forward);
			lookFwd = Vector3.ProjectOnPlane(lookFwd, up).sqrMagnitude > 1e-8f ? lookFwd : (frame != null ? frame.forward : Vector3.forward);

			var meshes = new Dictionary<SkinnedMeshRenderer, CaptureMesh>();
			var readings = new List<EyeballReading>();
			foreach (GazeBindSide bind in binds)
			{
				EyeballReading best = null;
				bool anyFound = false;
				foreach (ResolvedTarget target in bind.Targets)
				{
					if (target.Smr == null || target.Smr.sharedMesh == null) continue;
					if (target.BlendIndex < 0 || target.BlendIndex >= target.Smr.sharedMesh.blendShapeCount) continue;
					anyFound = true;
					CaptureMesh cm = ReadCaptureMesh(meshes, target.Smr);
					foreach (EyeballReading r in ReadEyeballs(cm, target.BlendIndex))
					{
						r.Bind = bind;
						r.Side = Vector3.Dot(r.Centroid - headPos, right) < 0f ? 0 : 1;
						r.Direction = MeasuredDirection(r.Rotation, r.Kind, r.Centroid, r.SlideVector, lookFwd, up, r.Side);
						if (best == null || Outranks(r, best)) best = r;
						if (bind.MappedEye < 0) readings.Add(r);
					}
				}
				if (!anyFound)
				{
					notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.ShapeNotFound, Recipe = bind.Recipe, MappedEye = bind.MappedEye, MeasuredEye = -1 });
					continue;
				}
				if (best == null)
				{
					notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.MovesNoEyeball, Recipe = bind.Recipe, MappedEye = bind.MappedEye,
						MeasuredEye = -1, Shape = FirstShapeName(bind) });
					continue;
				}

				if (bind.MappedEye >= 0) readings.Add(best);
			}

			var shapes = new List<CapturedLookShape>();
			for (int eye = 0; eye < 2; eye++)
			{
				ref CapturedEye captured = ref capture.EyeAt(eye);
				MeasureEye(eye, readings, up, right, lookFwd, ref captured, shapes, notices);
			}

			if (capture.Left.Kind != CapturedEyeballKind.None || capture.Right.Kind != CapturedEyeballKind.None)
				capture.State = LookShapeCaptureState.Measured;
			capture.Shapes = shapes.ToArray();
			capture.Notices = notices.ToArray();
			capture.Digest = LookShapeDigestFor(binds, capture);
			return capture;
		}

		private static string FirstShapeName(GazeBindSide bind)
		{
			foreach (ResolvedTarget t in bind.Targets)
				if (t.Smr != null && t.Smr.sharedMesh != null && t.BlendIndex >= 0 && t.BlendIndex < t.Smr.sharedMesh.blendShapeCount)
					return t.Smr.sharedMesh.GetBlendShapeName(t.BlendIndex);
			return string.Empty;
		}



		private static bool Outranks(EyeballReading a, EyeballReading b)
		{
			int Rank(EyeballReading r) => r.Kind == CapturedEyeballKind.Turns ? (r.OnEyeBone ? 4 : 0) + (r.InsideTheFace ? 1 : 2) : 0;
			int ra = Rank(a), rb = Rank(b);
			if (ra != rb) return ra > rb;
			return a.Verts.Count > b.Verts.Count;
		}

		private static CaptureMesh ReadCaptureMesh(Dictionary<SkinnedMeshRenderer, CaptureMesh> cache, SkinnedMeshRenderer smr)
		{
			if (cache.TryGetValue(smr, out CaptureMesh cm)) return cm;
			Mesh mesh = smr.sharedMesh;
			Vector3[] rest = mesh.vertices;
			int[] island = LookShapeMeasure.Islands(mesh, rest);
			var size = new int[rest.Length];
			for (int i = 0; i < island.Length; i++) size[island[i]]++;
			cm = new CaptureMesh
			{
				Smr = smr,
				Mesh = mesh,
				Rest = rest,
				Island = island,
				IslandSize = size,
				Weights = mesh.boneWeights,
				Bindposes = mesh.bindposes,
				Bones = smr.bones,
			};
			cache[smr] = cm;
			return cm;
		}



		private List<EyeballReading> ReadEyeballs(CaptureMesh cm, int blendIndex)
		{
			var found = new List<EyeballReading>();
			Mesh mesh = cm.Mesh;
			int n = cm.Rest.Length;
			var delta = new Vector3[n];
			mesh.GetBlendShapeFrameVertices(blendIndex, mesh.GetBlendShapeFrameCount(blendIndex) - 1, delta, null, null);

			var movedByIsland = new Dictionary<int, List<int>>();
			int mostMoved = -1;
			float mostMovedSq = 0f;
			float movedSq = LookShapeMovedM * LookShapeMovedM * MeshUnitsPerMetreSq(cm);
			for (int i = 0; i < n; i++)
			{
				float sq = delta[i].sqrMagnitude;
				if (sq < movedSq) continue;
				if (!movedByIsland.TryGetValue(cm.Island[i], out List<int> list)) movedByIsland[cm.Island[i]] = list = new List<int>();
				list.Add(i);
				if (sq > mostMovedSq)
				{
					mostMovedSq = sq;
					mostMoved = i;
				}
			}
			if (mostMoved < 0) return found;

			foreach (KeyValuePair<int, List<int>> kv in movedByIsland)
			{
				int islandSize = cm.IslandSize[kv.Key];
				if (kv.Value.Count < LookShapeMinIslandVerts || kv.Value.Count < LookShapeIslandMovedShare * islandSize) continue;
				var all = new List<int>(islandSize);
				for (int i = 0; i < n; i++)
					if (cm.Island[i] == kv.Key) all.Add(i);
				EyeballReading r = FitReading(cm, blendIndex, all, delta, kv.Key);
				if (r != null && r.Kind == CapturedEyeballKind.None && r.AngleDeg >= LookShapeMinTurnDeg) r = TrimToRigidCore(cm, blendIndex, r, delta);
				if (r != null && r.Kind == CapturedEyeballKind.None && TurnsNearRigidOnTheEyeBone(r)) r.Kind = CapturedEyeballKind.Turns;
				if (r != null && r.Kind == CapturedEyeballKind.Turns) found.Add(r);
			}
			if (found.Count > 0) return found;


			EyeballReading grown = GrowRigidSet(cm, blendIndex, delta, mostMoved);
			if (grown != null)
			{
				found.Add(grown);
				return found;
			}


			if (movedByIsland.TryGetValue(cm.Island[mostMoved], out List<int> patch) && patch.Count >= 3)
			{
				EyeballReading slide = FitReading(cm, blendIndex, patch, delta, cm.Island[mostMoved]);
				if (slide != null && slide.Kind == CapturedEyeballKind.Slides) found.Add(slide);
			}
			return found;
		}



		private static bool TurnsNearRigidOnTheEyeBone(EyeballReading r)
			=> r.OnEyeBone && r.AngleDeg >= LookShapeMinTurnDeg && r.RmsMm <= LookShapeEyeBoneBendShare * r.SizeMm;



		private EyeballReading TrimToRigidCore(CaptureMesh cm, int blendIndex, EyeballReading whole, Vector3[] delta)
		{
			int keepAtLeast = Mathf.CeilToInt(LookShapeIslandMovedShare * whole.Verts.Count);
			int step = Mathf.Max(1, whole.Verts.Count / 100);
			var residuals = new List<KeyValuePair<float, int>>(whole.Verts.Count);
			EyeballReading r = whole;
			while (r != null && r.Kind == CapturedEyeballKind.None && r.Verts.Count - step >= keepAtLeast)
			{
				Vector3 movedCentroid = r.Centroid + r.SlideVector;
				residuals.Clear();
				foreach (int i in r.Verts)
				{
					Vector3 a = r.ToWorld.MultiplyPoint3x4(cm.Rest[i]);
					Vector3 b = r.ToWorld.MultiplyPoint3x4(cm.Rest[i] + delta[i]);
					residuals.Add(new KeyValuePair<float, int>((r.Rotation * (a - r.Centroid) + movedCentroid - b).sqrMagnitude, i));
				}
				residuals.Sort((x, y) => y.Key.CompareTo(x.Key));
				var kept = new List<int>(r.Verts.Count - step);
				for (int k = step; k < residuals.Count; k++) kept.Add(residuals[k].Value);
				r = FitReading(cm, blendIndex, kept, delta, whole.IslandId);
			}
			return r != null && r.Kind == CapturedEyeballKind.Turns ? r : whole;
		}

		private EyeballReading GrowRigidSet(CaptureMesh cm, int blendIndex, Vector3[] delta, int seed)
		{
			cm.Near ??= LookShapeMeasure.Neighbours(cm.Mesh, cm.Rest);
			float movedSq = LookShapeMovedM * LookShapeMovedM * MeshUnitsPerMetreSq(cm);
			var inSet = new HashSet<int> { seed };
			var set = new List<int> { seed };
			var frontier = new List<int> { seed };
			EyeballReading accepted = null;
			while (frontier.Count > 0)
			{
				var next = new List<int>();
				foreach (int v in frontier)
					foreach (int w in cm.Near[v])
						if (!inSet.Contains(w) && delta[w].sqrMagnitude >= movedSq)
						{
							inSet.Add(w);
							next.Add(w);
						}
				if (next.Count == 0) break;
				var trial = new List<int>(set);
				trial.AddRange(next);
				EyeballReading r = FitReading(cm, blendIndex, trial, delta, -1);
				if (r == null || r.Kind != CapturedEyeballKind.Turns) break;
				set = trial;
				frontier = next;
				accepted = r;
			}
			if (accepted == null || accepted.Verts.Count < LookShapeMinFaceSet) return null;
			accepted.InsideTheFace = true;
			return accepted;
		}


		private EyeballReading FitReading(CaptureMesh cm, int blendIndex, List<int> verts, Vector3[] delta, int islandId)
		{
			int bone = DominantBone(cm, verts);
			if (bone < 0) return null;
			Matrix4x4 toWorld = cm.Bones[bone].localToWorldMatrix * cm.Bindposes[bone];
			var p = new List<Vector3>(verts.Count);
			var q = new List<Vector3>(verts.Count);
			double slideSq = 0;
			Vector3 lo = Vector3.positiveInfinity, hi = Vector3.negativeInfinity;
			foreach (int i in verts)
			{
				Vector3 a = toWorld.MultiplyPoint3x4(cm.Rest[i]);
				Vector3 b = toWorld.MultiplyPoint3x4(cm.Rest[i] + delta[i]);
				p.Add(a);
				q.Add(b);
				slideSq += (b - a).sqrMagnitude;
				lo = Vector3.Min(lo, a);
				hi = Vector3.Max(hi, a);
			}
			Vector3 extent = hi - lo;
			Quaternion rot = LookShapeMeasure.RigidRotation(p, q, out Vector3 pc, out Vector3 qc, out float rms);
			float angle = LookShapeMeasure.AngleDeg(rot);
			float slideMm = (float)(1000.0 * System.Math.Sqrt(slideSq / verts.Count));
			var r = new EyeballReading
			{
				Source = cm,
				BlendIndex = blendIndex,
				Verts = verts,
				IslandId = islandId,
				Bone = bone,
				ToWorld = toWorld,
				Rotation = rot,
				Pivot = LookShapeMeasure.Pivot(rot, pc, qc),
				Centroid = pc,
				AngleDeg = angle,
				RmsMm = rms,

				SizeMm = 500f * Mathf.Max(extent.x, Mathf.Max(extent.y, extent.z)),
				OnEyeBone = RidesAnEyeBone(cm.Bones[bone]),
				SlideMm = slideMm,
				SlideVector = qc - pc,
			};
			if (rms <= _eyeballBendToleranceMm && angle >= LookShapeMinTurnDeg) r.Kind = CapturedEyeballKind.Turns;
			else if (angle < LookShapeMinTurnDeg && slideMm > LookShapeSlideMm) r.Kind = CapturedEyeballKind.Slides;
			else r.Kind = CapturedEyeballKind.None;
			return r;
		}


		private bool RidesAnEyeBone(Transform bone)
			=> bone != null && ((_leftEyeBone != null && bone.IsChildOf(_leftEyeBone)) || (_rightEyeBone != null && bone.IsChildOf(_rightEyeBone)));


		private static int DominantBone(CaptureMesh cm, List<int> verts)
		{
			if (cm.Weights == null || cm.Weights.Length != cm.Rest.Length || cm.Bones == null) return -1;
			var votes = new Dictionary<int, int>();
			foreach (int i in verts)
			{
				int b = cm.Weights[i].boneIndex0;
				if (b < 0 || b >= cm.Bones.Length || cm.Bones[b] == null || b >= cm.Bindposes.Length) continue;
				votes[b] = votes.TryGetValue(b, out int c) ? c + 1 : 1;
			}
			int best = -1, bestVotes = 0;
			foreach (KeyValuePair<int, int> kv in votes)
				if (kv.Value > bestVotes)
				{
					best = kv.Key;
					bestVotes = kv.Value;
				}
			return best;
		}


		private static float MeshUnitsPerMetreSq(CaptureMesh cm)
		{
			if (cm.Bones == null || cm.Bindposes == null || cm.Bones.Length == 0 || cm.Bindposes.Length == 0 || cm.Bones[0] == null) return 1f;
			Matrix4x4 m = cm.Bones[0].localToWorldMatrix * cm.Bindposes[0];
			float metresPerUnit = m.MultiplyVector(Vector3.right).magnitude;
			if (metresPerUnit < 1e-9f) return 1f;
			float unitsPerMetre = 1f / metresPerUnit;
			return unitsPerMetre * unitsPerMetre;
		}


		private static CapturedLookDirection MeasuredDirection(Quaternion rot, CapturedEyeballKind kind, Vector3 centroid, Vector3 slide,
			Vector3 lookFwd, Vector3 up, int side)
		{
			Vector3 moved = kind == CapturedEyeballKind.Slides ? (lookFwd + slide.normalized * 0.1f).normalized : rot * lookFwd;
			float yaw = Vector3.SignedAngle(Vector3.ProjectOnPlane(lookFwd, up), Vector3.ProjectOnPlane(moved, up), up);
			float pitch = (90f - Vector3.Angle(moved, up)) - (90f - Vector3.Angle(lookFwd, up));
			if (Mathf.Abs(pitch) >= Mathf.Abs(yaw)) return pitch > 0f ? CapturedLookDirection.Up : CapturedLookDirection.Down;

			bool towardRight = yaw > 0f;
			return side == 0 ? (towardRight ? CapturedLookDirection.In : CapturedLookDirection.Out)
				: (towardRight ? CapturedLookDirection.Out : CapturedLookDirection.In);
		}

		private static CapturedLookDirection RecipeDirection(string recipe)
		{
			if (recipe == EyesLibrary.RecipeLookIn) return CapturedLookDirection.In;
			if (recipe == EyesLibrary.RecipeLookOut) return CapturedLookDirection.Out;
			if (recipe == EyesLibrary.RecipeLookUp) return CapturedLookDirection.Up;
			return CapturedLookDirection.Down;
		}



		private void MeasureEye(int eye, List<EyeballReading> readings, Vector3 up, Vector3 right, Vector3 lookFwd,
			ref CapturedEye captured, List<CapturedLookShape> shapes, List<LookShapeNotice> notices)
		{
			captured = new CapturedEye { Kind = CapturedEyeballKind.None };
			var mine = new List<EyeballReading>();
			foreach (EyeballReading r in readings)
				if (r.Side == eye) mine.Add(r);
			if (mine.Count == 0) return;


			EyeballReading anchor = null;
			int anchorVotes = -1;
			foreach (EyeballReading r in mine)
			{
				int votes = 0;
				foreach (EyeballReading o in mine)
					if (o.Source == r.Source && o.IslandId == r.IslandId && o.Kind == r.Kind) votes++;
				if (votes > anchorVotes || (votes == anchorVotes && Outranks(r, anchor)))
				{
					anchor = r;
					anchorVotes = votes;
				}
			}
			mine.RemoveAll(r => r.Source != anchor.Source || r.IslandId != anchor.IslandId || r.Kind != anchor.Kind);

			Transform carrier = anchor.Source.Bones[anchor.Bone];
			captured.Kind = anchor.Kind;
			captured.Carrier = carrier;

			Vector3 eyeFwd, eyeUp, centre;
			if (anchor.Kind == CapturedEyeballKind.Turns)
			{

				Vector3 vert = Vector3.zero, horz = Vector3.zero;
				var pivots = new List<Vector3>();
				var axes = new List<Vector3>();
				foreach (EyeballReading r in mine)
				{
					r.Rotation.ToAngleAxis(out float _, out Vector3 axis);
					if (axis.sqrMagnitude < 1e-12f) continue;
					axis.Normalize();
					pivots.Add(r.Pivot);
					axes.Add(axis);
					if (r.Direction == CapturedLookDirection.In || r.Direction == CapturedLookDirection.Out)
						vert += Vector3.Dot(axis, up) < 0f ? -axis : axis;
					else
						horz += Vector3.Dot(axis, right) < 0f ? -axis : axis;
				}
				if (vert.sqrMagnitude < 1e-12f) vert = up;
				if (horz.sqrMagnitude < 1e-12f) horz = right;
				vert.Normalize();
				horz.Normalize();
				eyeFwd = Vector3.Cross(horz, vert).normalized;
				if (eyeFwd.sqrMagnitude < 1e-12f) eyeFwd = lookFwd;
				if (Vector3.Dot(eyeFwd, lookFwd) < 0f) eyeFwd = -eyeFwd;
				eyeUp = (vert - Vector3.Dot(vert, eyeFwd) * eyeFwd).normalized;
				if (!LookShapeMeasure.NearestPointToLines(pivots, axes, out centre)) centre = anchor.Pivot;
			}
			else
			{

				eyeFwd = lookFwd;
				eyeUp = (up - Vector3.Dot(up, eyeFwd) * eyeFwd).normalized;
				centre = anchor.Centroid;
				notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.PupilSlides, MeasuredEye = eye, MappedEye = eye,
					Value = anchor.SlideMm });
			}
			if (anchor.InsideTheFace)
				notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.EyeballInsideTheFace, MeasuredEye = eye, MappedEye = eye,
					Value = anchor.Verts.Count });


			var pupilVerts = new List<int>();
			Vector3 pupil = Vector3.zero;
			float cosCone = Mathf.Cos(LookShapePupilConeDeg * Mathf.Deg2Rad);
			int furthest = -1;
			float furthestAlong = float.NegativeInfinity;
			foreach (int i in anchor.Verts)
			{
				Vector3 w = anchor.ToWorld.MultiplyPoint3x4(anchor.Source.Rest[i]);
				Vector3 d = w - centre;
				float along = Vector3.Dot(d, eyeFwd);
				if (along > furthestAlong)
				{
					furthestAlong = along;
					furthest = i;
				}
				if (anchor.Kind == CapturedEyeballKind.Slides || (d.sqrMagnitude > 1e-14f && along >= cosCone * d.magnitude))
				{
					pupilVerts.Add(i);
					pupil += w;
				}
			}
			if (pupilVerts.Count < 3)
			{
				pupilVerts.Clear();
				pupilVerts.Add(furthest);
				pupil = anchor.ToWorld.MultiplyPoint3x4(anchor.Source.Rest[furthest]);
			}
			else pupil /= pupilVerts.Count;

			captured.Centre = carrier.InverseTransformPoint(centre);
			captured.Forward = carrier.InverseTransformDirection(eyeFwd).normalized;
			captured.Up = carrier.InverseTransformDirection(eyeUp).normalized;
			captured.Pupil = carrier.InverseTransformPoint(pupil);


			foreach (EyeballReading r in mine)
			{
				Mesh mesh = r.Source.Mesh;
				int frames = mesh.GetBlendShapeFrameCount(r.BlendIndex);
				var weights = new float[frames];
				var shifts = new Vector3[frames];
				var delta = new Vector3[r.Source.Rest.Length];
				for (int f = 0; f < frames; f++)
				{
					weights[f] = mesh.GetBlendShapeFrameWeight(r.BlendIndex, f);
					mesh.GetBlendShapeFrameVertices(r.BlendIndex, f, delta, null, null);
					Vector3 sum = Vector3.zero;
					foreach (int i in pupilVerts) sum += r.ToWorld.MultiplyVector(delta[i]);
					shifts[f] = carrier.InverseTransformVector(sum / pupilVerts.Count);
				}
				shapes.Add(new CapturedLookShape
				{
					Recipe = r.Bind.Recipe,
					Entry = r.Bind.Entry,
					MappedEye = r.Bind.MappedEye,
					Renderer = r.Source.Smr,
					Shape = mesh.GetBlendShapeName(r.BlendIndex),
					Eye = eye,
					Direction = r.Direction,
					FrameWeights = weights,
					PupilShift = shifts,
					ReachDeg = r.AngleDeg,
					ResidualMm = r.RmsMm,
				});

				bool otherEye = r.Bind.MappedEye >= 0 && r.Bind.MappedEye != eye;
				bool otherWay = r.Direction != RecipeDirection(r.Bind.Recipe);
				if (otherEye)
					notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.TurnsTheOtherEye, Shape = mesh.GetBlendShapeName(r.BlendIndex),
						Recipe = r.Bind.Recipe, MappedEye = r.Bind.MappedEye, MeasuredEye = eye, MeasuredDirection = r.Direction });
				if (otherWay)
					notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.TurnsAnotherWay, Shape = mesh.GetBlendShapeName(r.BlendIndex),
						Recipe = r.Bind.Recipe, MappedEye = r.Bind.MappedEye, MeasuredEye = eye, MeasuredDirection = r.Direction });
			}


			Transform eyeBone = eye == 0 ? _leftEyeBone : _rightEyeBone;
			if (eyeBone != null && anchor.Kind == CapturedEyeballKind.Turns)
			{
				float centreMm = 1000f * Vector3.Distance(centre, eyeBone.position);
				if (centreMm > LookShapeCentreToBoneMm)
					notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.CentreAwayFromBone, MeasuredEye = eye, MappedEye = eye, Value = centreMm });
				Vector3 boneFwd = eyeBone.rotation * (eye == 0 ? LeftEyeOpticalFwd : RightEyeOpticalFwd);
				float fwdDeg = Vector3.Angle(boneFwd, eyeFwd);
				if (fwdDeg > LookShapeForwardToBoneDeg)
					notices.Add(new LookShapeNotice { Kind = LookShapeNoticeKind.ForwardAwayFromBone, MeasuredEye = eye, MappedEye = eye, Value = fwdDeg });
			}
		}
#endif
	}
}
