// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// A script of your own moving one blendshape while FaceCue animates the face.
// Instead of setting the weight on the renderer, which FaceCue would write
// over, it hands the weight to the Resolver with PushBlendshape, and FaceCue
// combines it with its own animation on that shape.
//
// A push counts for one frame, so it pushes on every Update. When Pushing is
// turned off it fades the weight out first, then stops pushing.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Blendshapes
{
	/// <summary>
	/// Minimal example of moving one blendshape from a script through
	/// <see cref="FaceCueResolver.PushBlendshape(SkinnedMeshRenderer, int, float, BlendshapePushMode, int)"/>.
	/// </summary>
	[AddComponentMenu("FaceCue/Integrations/Simple Blendshape Pusher (Example)")]
	public class SimpleBlendshapePusher : MonoBehaviour
	{
		[Tooltip("The character's Resolver. Found on this object or a parent when left empty.")]
		public FaceCueResolver resolver;

		[Tooltip("The renderer the blendshape is on, usually the face.")]
		public SkinnedMeshRenderer face;

		[Tooltip("The blendshape to move, by its name on the renderer's mesh.")]
		public string shapeName = "";

		[Tooltip("How far to move the shape, where 100 is the shape in full.")]
		[Range(0f, 100f)] public float weight = 60f;

		[Tooltip("How the weight combines with FaceCue's own animation on the shape.\n\n" +
		         "Blend: the two make room for each other.\n" +
		         "Add: the weight is added on top of FaceCue's.\n" +
		         "Take Over: the weight is the shape's value, in place of FaceCue's.")]
		public BlendshapePushMode mode = BlendshapePushMode.Blend;

		[Tooltip("How long the weight takes to fade in and out, in seconds.")]
		[Min(0f)] public float fadeSeconds = 0.3f;

		[Tooltip("On pushes the shape. Off fades it out, then stops pushing.")]
		public bool pushing;

		/// <summary>The weight pushed this frame, rising and falling with the fade. Zero while nothing is pushed.</summary>
		public float PushedWeight { get; private set; }

		// any number of your own: it tells this script's pushes apart from FaceCue's and from other scripts'
		private const int SourceId = 0x50555348;

		private int _shapeIndex = -1;
		private string _lookedUp;

		private void Start()
		{
			if (resolver == null) resolver = GetComponentInParent<FaceCueResolver>();
		}

		private void Update()
		{
			if (resolver == null || face == null) return;

			// look the shape up once, and again only when its name changes
			if (shapeName != _lookedUp)
			{
				_shapeIndex = face.sharedMesh.GetBlendShapeIndex(shapeName);
				_lookedUp = shapeName;
			}
			if (_shapeIndex < 0) return;

			// fade toward the weight while pushing and toward nothing when not, so the fade takes the same time at any frame rate
			float target = pushing ? weight : 0f;
			float speed = fadeSeconds > 0f ? 100f / fadeSeconds : 100000f;
			PushedWeight = Mathf.MoveTowards(PushedWeight, target, speed * Time.deltaTime);

			// nothing left to show: stop pushing, and FaceCue's own animation has the shape again
			if (PushedWeight > 0f) resolver.PushBlendshape(face, _shapeIndex, PushedWeight, mode, SourceId);
		}
	}
}
