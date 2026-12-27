using UnityEngine;

namespace Bnu.GuideAI
{
    // The guide's Brow_Lateral shapes move the inner ends only ~3 mm at full
    // weight. Add small, local corrections in bind space, once per instance.
    internal sealed class GuideBrowDetail
    {
        readonly SkinnedMeshRenderer face;
        readonly Mesh original, runtime;
        readonly int first;

        internal GuideBrowDetail(SkinnedMeshRenderer face)
        {
            this.face = face;
            original = face.sharedMesh;
            // The falloff below is calibrated to the CC5 guide, in metres (Z up).
            // Keep standard brow motion for a different rig or an unreadable mesh.
            if (!original.isReadable || original.vertexCount != 8890) return;
            var points = original.vertices;
            if ((points[1200] - new Vector3(-.017073f, -.067519f, 1.694505f)).sqrMagnitude > 1e-6f ||
                (points[1770] - new Vector3(.020348f, -.066849f, 1.694233f)).sqrMagnitude > 1e-6f) return;

            first = original.blendShapeCount;
            runtime = Object.Instantiate(original);
            runtime.hideFlags = HideFlags.DontSave;
            runtime.name = original.name;
            try
            {
                BuildShapes(points);
                SetMesh(runtime);
            }
            catch (System.Exception error)
            {
                Debug.LogWarning($"导游眉心局部形变不可用，保留基础眉部动画。{error.Message}", face);
                Object.Destroy(runtime);
                runtime = null;
            }
        }

        static float Ramp(float a, float b, float v) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, v));

        void BuildShapes(Vector3[] points)
        {
            var triangles = original.triangles;
            var normals = original.normals;
            var tangents = original.tangents;
            int count = points.Length;
            var delta = new Vector3[count];
            var dn = new Vector3[count];
            var dt = new Vector3[count];
            var before = new Vector3[count];
            var after = new Vector3[count];
            float center = (points[1200].x + points[1770].x) * .5f;
            string[] names = { "Guide_Gather_L", "Guide_Gather_R", "Guide_Press_L", "Guide_Press_R" };
            for (int channel = 0; channel < names.Length; channel++)
            {
                bool left = channel % 2 == 0;
                for (int i = 0; i < count; i++)
                {
                    delta[i] = dn[i] = dt[i] = before[i] = after[i] = Vector3.zero;
                    Vector3 p = points[i];
                    float x = p.x - center, distance = Mathf.Abs(x);
                    if ((x < 0) != left || distance >= .042f || p.z <= 1.673f || p.z >= 1.727f) continue;
                    float mask = Ramp(1.673f, 1.690f, p.z) * (1 - Ramp(1.696f, 1.727f, p.z)) *
                                 Ramp(.040f, .061f, -p.y) * (1 - Ramp(.020f, .042f, distance));
                    if (channel < 2)
                        delta[i].x = -.00184f * Mathf.Sign(x) * Ramp(.0001f, .015f, distance) * mask;
                    else
                        delta[i].z = -.00102f * mask * (.44f + .56f * Ramp(.001f, .012f, distance));
                }

                // Rotate the authored normals/tangents by the change in local
                // surface direction. Leave UV seams and the rest of the face intact.
                for (int k = 0; k < triangles.Length; k += 3)
                {
                    int a = triangles[k], b = triangles[k + 1], c = triangles[k + 2];
                    Vector3 ab = points[b] - points[a], ac = points[c] - points[a];
                    Vector3 n = Vector3.Cross(ab, ac);
                    Vector3 m = Vector3.Cross(ab + (delta[b] - delta[a]), ac + (delta[c] - delta[a]));
                    before[a] += n; before[b] += n; before[c] += n;
                    after[a] += m; after[b] += m; after[c] += m;
                }
                for (int i = 0; i < count; i++)
                {
                    if ((after[i] - before[i]).sqrMagnitude < 1e-19f ||
                        before[i].sqrMagnitude < 1e-15f || after[i].sqrMagnitude < 1e-15f) continue;
                    var rotation = Quaternion.FromToRotation(before[i] * 100000f, after[i] * 100000f);
                    dn[i] = rotation * normals[i] - normals[i];
                    if (tangents.Length != count) continue;
                    Vector3 tangent = tangents[i];
                    dt[i] = rotation * tangent - tangent;
                }
                runtime.AddBlendShapeFrame(names[channel], 100f, delta, dn, dt);
            }
        }

        void SetMesh(Mesh mesh)
        {
            var weights = new float[first];
            for (int i = 0; i < first; i++) weights[i] = face.GetBlendShapeWeight(i);
            face.sharedMesh = mesh;
            for (int i = 0; i < first; i++) face.SetBlendShapeWeight(i, weights[i]);
        }

        internal void Apply(Vector4 weights)
        {
            if (!runtime || !face || face.sharedMesh != runtime) return;
            for (int i = 0; i < 4; i++) face.SetBlendShapeWeight(first + i, weights[i] * 100f);
        }

        internal void Dispose()
        {
            if (!runtime) return;
            if (face && face.sharedMesh == runtime) SetMesh(original);
            Object.Destroy(runtime);
        }
    }
}
