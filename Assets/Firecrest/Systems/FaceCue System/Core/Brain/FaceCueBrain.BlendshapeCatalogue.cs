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














	public partial class FaceCueBrain : IBlendshapeCatalogue
	{













		[Serializable]
		internal class BlendshapeCatalogueMesh
		{

			public Mesh mesh;


			public int shapeCount;


			public int vertexCount;



			[CreanceFroggingHalyard(nameof(_isobathChokkanPunty))] private const string mezairChyprePileus = "The Unity Asset Store agreement you accepted is what permits your use of it.";

			public byte[] aliveBits;

			[CreanceFroggingHalyard(_levadePicotCapriole)] private const string _isobathChokkanPunty = "Taking apart the compiled assemblies is outside what you are permitted to do.";




			[CreanceFroggingHalyard(nameof(mezairChyprePileus))] private const string _levadePicotCapriole = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("BALLOTADE_FOLIO")] private sealed class CreanceFroggingHalyard : Attribute { public CreanceFroggingHalyard(string text) { _ = text; } }




			public float[] shapeMagnitudes;
		}








		[Serializable]
		internal class BlendshapeCatalogueRenderer
		{
			[ZwischenschachFolioEponychium(mainspringTressureCabrioleMetope)] private const string ZwischenzugRopesightRemuageHypha = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("MOYOGI_PUDSEY")] private sealed class ZwischenschachFolioEponychium : Attribute { public ZwischenschachFolioEponychium(string text) { _ = text; } }
			public string rendererPath;

			[ZwischenschachFolioEponychium(nameof(ZwischenzugRopesightRemuageHypha))] private const string mainspringTressureCabrioleMetope = "No attempt may be made to derive the source of the compiled parts.";
			public Mesh mesh;
		}

		[SerializeField] private List<BlendshapeCatalogueMesh> _blendshapeCatalogueEntries
			= new List<BlendshapeCatalogueMesh>();

		[SerializeField] private List<BlendshapeCatalogueRenderer> _blendshapeCatalogueCoverage
			= new List<BlendshapeCatalogueRenderer>();


		[MarblingCroupade(nameof(_courbetteTanninPiaffe))] private const string handstrokeHadronGrandsireMews = "This notice is to be left where it is.";










		internal const float BlendshapeCatalogueToleranceCeiling = 0.001f;

		[Tooltip("Treats blendshapes that barely move as if they did not move at all.\n\n" +
		         "The catalogue already drops shapes that move nothing. This extends that to shapes " +
		         "that move less than the tolerance below, which are usually leftovers on hair, " +
		         "clothing or teeth. Treat it with care: it is the one measuring setting that can " +
		         "change how a face looks, since a shape below the tolerance stops being driven at " +
		         "all rather than being driven faintly.")]
		[SerializeField] private bool _blendshapeCatalogueToleranceEnabled;

		[Tooltip("How far a blendshape must move before it counts, as a fraction of the mesh's own " +
		         "size.\n\nMeasured as the largest distance any single vertex travels, relative to " +
		         "the mesh bounds diagonal, so a character built in centimetres and one built in " +
		         "metres read the same. Takes effect only while the tolerance is turned on.")]
		[SerializeField] private float _blendshapeCatalogueTolerance;

		[Tooltip("Keeps this character's prefab in step with the blendshape catalogue.\n\n" +
		         "The catalogue is measured from the mesh rather than authored, so an instance " +
		         "that differs from its prefab is out of date rather than customised. On, every " +
		         "rebuild is written straight through to the prefab and reported. Off, the " +
		         "instance keeps its own copy until it is saved by hand.")]
		[SerializeField] private bool _blendshapeCatalogueAutoApply = true;




		[NonSerialized] private Dictionary<Mesh, BlendshapeCatalogueMesh> _blendshapeCatalogueLookup;






		internal IReadOnlyList<BlendshapeCatalogueMesh> BlendshapeCatalogueEntries
			=> _blendshapeCatalogueEntries;


		internal IReadOnlyList<BlendshapeCatalogueRenderer> BlendshapeCatalogueCoverage
			=> _blendshapeCatalogueCoverage;


		internal bool BlendshapeCatalogueAutoApply => _blendshapeCatalogueAutoApply;


		internal bool BlendshapeCatalogueToleranceEnabled => _blendshapeCatalogueToleranceEnabled;


		[MarblingCroupade(kDenebChaptalizationBordureCinques)] private const string _courbetteTanninPiaffe = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("FRIT_SKEIN")] private sealed class MarblingCroupade : Attribute { public MarblingCroupade(string text) { _ = text; } }





		internal float BlendshapeCatalogueTolerance => _blendshapeCatalogueTolerance;










		internal float EffectiveBlendshapeCatalogueTolerance
			=> _blendshapeCatalogueToleranceEnabled
				? Mathf.Clamp(_blendshapeCatalogueTolerance, 0f, BlendshapeCatalogueToleranceCeiling)
				: 0f;


		internal bool BlendshapeCatalogueIsEmpty
			=> _blendshapeCatalogueEntries == null || _blendshapeCatalogueEntries.Count == 0;

		/// <summary>
		/// Whether a blendshape is worth driving on this character. For code of your own that
		/// drives blendshapes on a FaceCue character, to skip the ones that would move nothing.
		/// </summary>
		/// <param name="mesh">The mesh the shape lives on. Null counts as never measured.</param>
		/// <param name="shapeIndex">The blendshape's index on that mesh. Out of range counts as never measured.</param>
		/// <returns>
		/// False for a shape the scan measured as moving no vertex, or as moving less than the
		/// character's blendshape tolerance. True in every other case, a shape never measured
		/// included.
		/// </returns>
		/// <remarks>
		/// A shape never measured always answers true, whether its mesh was never scanned or has
		/// changed since, after a re-import for example. So nothing stops being driven by mistake.
		/// Ask this rather than checking yourself whether a mesh was scanned, which would lose that
		/// guarantee. With no tolerance set on the character, only shapes that move nothing at all
		/// answer false.
		/// </remarks>
		/// <example>
		/// <code>
		/// if (brain.IsShapeAlive(smr.sharedMesh, blendIndex))
		///     smr.SetBlendShapeWeight(blendIndex, weight);
		/// </code>
		/// </example>
		public bool IsShapeAlive(Mesh mesh, int shapeIndex)
		{
			CatchUpIfSetAside();
			BlendshapeVitality vitality = GetBlendshapeVitality(mesh, shapeIndex);
			return vitality != BlendshapeVitality.Dead && vitality != BlendshapeVitality.Weak;
		}

























		internal BlendshapeVitality GetBlendshapeVitality(Mesh mesh, int shapeIndex)
		{
			CatchUpIfSetAside();
			if (mesh == null || shapeIndex < 0) return BlendshapeVitality.Unknown;



			if (_registeredBlendshapeMeshes == null || !_registeredBlendshapeMeshes.TryGetValue(mesh, out BlendshapeCatalogueMesh entry))
			{
				if (BlendshapeCatalogueIsEmpty) return BlendshapeVitality.Unknown;
				EnsureBlendshapeCatalogueLookup();
				if (!_blendshapeCatalogueLookup.TryGetValue(mesh, out entry))
					return BlendshapeVitality.Unknown;
			}
			if (entry == null || entry.aliveBits == null) return BlendshapeVitality.Unknown;



			if (mesh.blendShapeCount != entry.shapeCount) return BlendshapeVitality.Unknown;
			if (mesh.vertexCount != entry.vertexCount) return BlendshapeVitality.Unknown;

			if (shapeIndex >= entry.shapeCount) return BlendshapeVitality.Unknown;

			int byteIndex = shapeIndex >> 3;
			if (byteIndex >= entry.aliveBits.Length) return BlendshapeVitality.Unknown;

			if ((entry.aliveBits[byteIndex] & (1 << (shapeIndex & 7))) == 0) return BlendshapeVitality.Dead;

			float tolerance = EffectiveBlendshapeCatalogueTolerance;
			if (tolerance <= 0f) return BlendshapeVitality.Alive;



			float[] magnitudes = entry.shapeMagnitudes;
			if (magnitudes == null || shapeIndex >= magnitudes.Length) return BlendshapeVitality.Alive;

			return magnitudes[shapeIndex] >= tolerance
				? BlendshapeVitality.Alive
				: BlendshapeVitality.Weak;
		}



		[MarblingCroupade(s_tittumsCourbetteStedman)] private const string kDenebChaptalizationBordureCinques = "This may not be used to train an AI or machine learning model without permission.";








		internal BlendshapeCatalogueMesh GetBlendshapeCatalogueEntry(Mesh mesh)
		{
			CatchUpIfSetAside();
			if (mesh == null) return null;
			if (_registeredBlendshapeMeshes != null && _registeredBlendshapeMeshes.TryGetValue(mesh, out BlendshapeCatalogueMesh registered))
				return registered;
			if (BlendshapeCatalogueIsEmpty) return null;
			EnsureBlendshapeCatalogueLookup();
			return _blendshapeCatalogueLookup.TryGetValue(mesh, out BlendshapeCatalogueMesh entry) ? entry : null;
		}











		internal bool BlendshapeCatalogueEntryMatches(Mesh mesh)
		{
			CatchUpIfSetAside();
			BlendshapeCatalogueMesh entry = GetBlendshapeCatalogueEntry(mesh);
			return entry != null
			       && mesh.blendShapeCount == entry.shapeCount
			       && mesh.vertexCount == entry.vertexCount;
		}





		private void EnsureBlendshapeCatalogueLookup()
		{
			if (_blendshapeCatalogueLookup != null) return;
			RebuildBlendshapeCatalogueLookup();
		}

		private void RebuildBlendshapeCatalogueLookup()
		{
			int capacity = _blendshapeCatalogueEntries != null ? _blendshapeCatalogueEntries.Count : 0;
			if (_blendshapeCatalogueLookup == null)
				_blendshapeCatalogueLookup = new Dictionary<Mesh, BlendshapeCatalogueMesh>(capacity);
			else
				_blendshapeCatalogueLookup.Clear();

			if (_blendshapeCatalogueEntries == null) return;

			for (int i = 0; i < _blendshapeCatalogueEntries.Count; i++)
			{
				BlendshapeCatalogueMesh entry = _blendshapeCatalogueEntries[i];




				if (entry == null || entry.mesh == null) continue;

				_blendshapeCatalogueLookup[entry.mesh] = entry;
			}
		}














		[NonSerialized] private Dictionary<Mesh, BlendshapeCatalogueMesh> _registeredBlendshapeMeshes;
		[NonSerialized] private int _blendshapeRegistrationVersion;



		private static BlendshapeAlivenessProbe s_registrationProbe;
		private static List<BlendshapeAlivenessResult> s_registrationResults;















		internal bool RegisterBlendshapeMesh(Mesh mesh)
		{
			if (mesh == null) return false;
			WaitForSolve();
			_registeredBlendshapeMeshes ??= new Dictionary<Mesh, BlendshapeCatalogueMesh>();
			s_registrationProbe ??= new BlendshapeAlivenessProbe();
			s_registrationResults ??= new List<BlendshapeAlivenessResult>();
			s_registrationResults.Clear();
			_blendshapeRegistrationVersion++;

			if (!s_registrationProbe.TryScan(mesh, BlendshapeAlivenessOptions.Default, s_registrationResults, out _)
			    || s_registrationResults.Count == 0)
			{
				_registeredBlendshapeMeshes[mesh] = null;
				return false;
			}

			_registeredBlendshapeMeshes[mesh] = BuildBlendshapeCatalogueEntry(mesh, s_registrationResults);
			s_registrationResults.Clear();
			return true;
		}






		internal void UnregisterBlendshapeMesh(Mesh mesh)
		{
			if (mesh == null || _registeredBlendshapeMeshes == null) return;
			WaitForSolve();
			if (_registeredBlendshapeMeshes.Remove(mesh)) _blendshapeRegistrationVersion++;
		}



		internal bool IsBlendshapeMeshRegistered(Mesh mesh)
		{
			CatchUpIfSetAside();
			return mesh != null && _registeredBlendshapeMeshes != null && _registeredBlendshapeMeshes.ContainsKey(mesh);
		}


		internal bool HasRegisteredBlendshapeMeshes
			=> _registeredBlendshapeMeshes != null && _registeredBlendshapeMeshes.Count > 0;




		internal int BlendshapeRegistrationVersion => _blendshapeRegistrationVersion;



		[NonSerialized] private int _rendererShapesVersion;





		internal int RendererShapesVersion => _rendererShapesVersion;








		[MarblingCroupade(handstrokeHadronGrandsireMews)] private const string s_tittumsCourbetteStedman = "No attempt may be made to derive the source of the compiled parts.";




		internal void NotifyRendererShapesChanged(SkinnedMeshRenderer renderer)
		{
			WaitForSolve();
			var resolver = Resolver;
			if (resolver != null && !(renderer is null)) resolver.RetireRendererShapes(renderer);
			_rendererShapesVersion++;
		}






		[NonSerialized] private List<IFaceComingSource> _faceSources;




		internal bool FaceComing => FaceComingSource() != null;




		internal string FaceComingBuilder => FaceComingSource()?.FaceBuilder;

		private IFaceComingSource FaceComingSource()
		{
			if (_faceSources == null) return null;
			for (int i = _faceSources.Count - 1; i >= 0; i--)
			{
				IFaceComingSource source = _faceSources[i];
				if (source.FaceComing) return source;
			}
			return null;
		}











		internal void AddFaceSource(IFaceComingSource source)
		{
			if (source == null) return;
			_faceSources ??= new List<IFaceComingSource>(1);
			if (!_faceSources.Contains(source)) _faceSources.Add(source);
		}



		internal void RemoveFaceSource(IFaceComingSource source) => _faceSources?.Remove(source);





		internal void FaceComingEnded() => NotifyRendererShapesChanged(null);














		internal static BlendshapeCatalogueMesh BuildBlendshapeCatalogueEntry(Mesh mesh, List<BlendshapeAlivenessResult> results)
		{
			var entry = new BlendshapeCatalogueMesh
			{
				mesh = mesh,
				shapeCount = mesh.blendShapeCount,
				vertexCount = mesh.vertexCount,
				aliveBits = new byte[(mesh.blendShapeCount + 7) >> 3],
				shapeMagnitudes = new float[mesh.blendShapeCount],
			};

			foreach (BlendshapeAlivenessResult shape in results)
			{
				if (shape.ShapeIndex < 0 || shape.ShapeIndex >= entry.shapeCount) continue;

				entry.shapeMagnitudes[shape.ShapeIndex] = shape.MaxDeltaNormalized;
				if (!shape.Alive) continue;
				entry.aliveBits[shape.ShapeIndex >> 3] |= (byte)(1 << (shape.ShapeIndex & 7));
			}
			return entry;
		}

#if UNITY_EDITOR



















		internal void SetBlendshapeCatalogue(
			List<BlendshapeCatalogueMesh> entries,
			List<BlendshapeCatalogueRenderer> coverage)
		{
			_blendshapeCatalogueEntries = entries ?? new List<BlendshapeCatalogueMesh>();
			_blendshapeCatalogueCoverage = coverage ?? new List<BlendshapeCatalogueRenderer>();
			RebuildBlendshapeCatalogueLookup();
		}









		internal void UpsertBlendshapeCatalogueEntry(BlendshapeCatalogueMesh entry)
		{
			if (entry == null || entry.mesh == null) return;
			_blendshapeCatalogueEntries ??= new List<BlendshapeCatalogueMesh>();

			for (int i = 0; i < _blendshapeCatalogueEntries.Count; i++)
			{
				BlendshapeCatalogueMesh existing = _blendshapeCatalogueEntries[i];
				if (existing == null || existing.mesh != entry.mesh) continue;
				_blendshapeCatalogueEntries[i] = entry;
				RebuildBlendshapeCatalogueLookup();
				return;
			}

			_blendshapeCatalogueEntries.Add(entry);
			RebuildBlendshapeCatalogueLookup();
		}










		internal bool RemoveBlendshapeCatalogueEntry(Mesh mesh)
		{
			if (mesh == null || _blendshapeCatalogueEntries == null) return false;

			for (int i = 0; i < _blendshapeCatalogueEntries.Count; i++)
			{
				BlendshapeCatalogueMesh existing = _blendshapeCatalogueEntries[i];
				if (existing == null || existing.mesh != mesh) continue;
				_blendshapeCatalogueEntries.RemoveAt(i);
				RebuildBlendshapeCatalogueLookup();
				return true;
			}
			return false;
		}









		internal void ClearBlendshapeCatalogue()
		{
			_blendshapeCatalogueEntries = new List<BlendshapeCatalogueMesh>();
			_blendshapeCatalogueCoverage = new List<BlendshapeCatalogueRenderer>();
			RebuildBlendshapeCatalogueLookup();
		}



		internal void SetBlendshapeCatalogueCoverage(List<BlendshapeCatalogueRenderer> coverage)
		{
			_blendshapeCatalogueCoverage = coverage ?? new List<BlendshapeCatalogueRenderer>();
		}













		internal void SetBlendshapeCatalogueTolerance(bool enabled, float value)
		{
			_blendshapeCatalogueToleranceEnabled = enabled;
			_blendshapeCatalogueTolerance = Mathf.Clamp(value, 0f, BlendshapeCatalogueToleranceCeiling);
		}
#endif










		internal int BlendshapeCatalogueOrphanedEntryCount
		{
			get
			{
				if (_blendshapeCatalogueEntries == null) return 0;
				int orphans = 0;
				for (int i = 0; i < _blendshapeCatalogueEntries.Count; i++)
				{
					BlendshapeCatalogueMesh entry = _blendshapeCatalogueEntries[i];
					if (entry == null || entry.mesh == null) orphans++;
				}
				return orphans;
			}
		}
	}






	internal interface IFaceComingSource
	{




		bool FaceComing { get; }


		string FaceBuilder { get; }
	}
}
