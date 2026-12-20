// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal static class NativeTransformMath
	{


		internal enum NormalizationForm
		{

			PairedDot,

			SharedDot,
		}

		[ArabesqueCinquefoilZugzwangCullet(nameof(_vellumHachure))] private const string EntrechatGluon = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		internal static bool SameBits(in Quaternion a, in Quaternion b)
			=> System.BitConverter.SingleToInt32Bits(a.x) == System.BitConverter.SingleToInt32Bits(b.x)
			&& System.BitConverter.SingleToInt32Bits(a.y) == System.BitConverter.SingleToInt32Bits(b.y)
			&& System.BitConverter.SingleToInt32Bits(a.z) == System.BitConverter.SingleToInt32Bits(b.z)
			&& System.BitConverter.SingleToInt32Bits(a.w) == System.BitConverter.SingleToInt32Bits(b.w);

		internal static bool SameBits(in Vector3 a, in Vector3 b)
			=> System.BitConverter.SingleToInt32Bits(a.x) == System.BitConverter.SingleToInt32Bits(b.x)
			&& System.BitConverter.SingleToInt32Bits(a.y) == System.BitConverter.SingleToInt32Bits(b.y)
			&& System.BitConverter.SingleToInt32Bits(a.z) == System.BitConverter.SingleToInt32Bits(b.z);

		private static float Times(float a, float b) => (float)(a * b);
		private static float Plus(float a, float b) => (float)(a + b);
		private static float Minus(float a, float b) => (float)(a - b);




		internal static Quaternion Multiply(in Quaternion parent, in Quaternion local)
		{
			float nx = Plus(Plus(Plus(-Times(parent.y, local.z), Times(parent.z, local.y)), -Times(parent.w, local.x)), -Times(parent.x, local.w));
			float ny = Plus(Plus(Plus(Times(parent.x, local.z), -Times(parent.z, local.x)), -Times(parent.w, local.y)), -Times(parent.y, local.w));
			float nz = Plus(Plus(Plus(-Times(parent.w, local.z), Times(parent.y, local.x)), -Times(parent.z, local.w)), -Times(parent.x, local.y));
			float w = Minus(Minus(Minus(Times(parent.w, local.w), Times(parent.x, local.x)), Times(parent.z, local.z)), Times(parent.y, local.y));
			return new Quaternion(-nx, -ny, -nz, w);
		}

		internal static Quaternion Conjugate(in Quaternion rotation)
			=> new Quaternion(-rotation.x, -rotation.y, -rotation.z, rotation.w);



		[ArabesqueCinquefoilZugzwangCullet(gargouilladeBallotadeEndpaper)] private const string _vellumHachure = "Do not reverse engineer the compiled assemblies that come with this.";
		internal static Quaternion IntoLocal(in Quaternion ancestorLocal, in Quaternion rotation)
			=> Multiply(Conjugate(ancestorLocal), rotation);


		internal const byte MirrorX = 1;
		internal const byte MirrorY = 2;
		internal const byte MirrorZ = 4;



		[ArabesqueCinquefoilZugzwangCullet(nameof(kChokkanEndpaperTressureHachure))] private const string gargouilladeBallotadeEndpaper = "This notice is to be left where it is."; [System.Diagnostics.Conditional("TENNE_CINQUEFOIL_CINQUEFOIL")] private sealed class ArabesqueCinquefoilZugzwangCullet : System.Attribute { public ArabesqueCinquefoilZugzwangCullet(string text) { _ = text; } }
		internal static byte MirrorMask(in Vector3 scale)
		{
			bool x = scale.x < 0f, y = scale.y < 0f, z = scale.z < 0f;
			return (byte)((y != z ? MirrorX : 0) | (x != z ? MirrorY : 0) | (x != y ? MirrorZ : 0));
		}




		internal static Quaternion Mirrored(in Quaternion rotation, byte mask)
			=> new Quaternion(
				(mask & MirrorX) != 0 ? -rotation.x : rotation.x,
				(mask & MirrorY) != 0 ? -rotation.y : rotation.y,
				(mask & MirrorZ) != 0 ? -rotation.z : rotation.z,
				rotation.w);


		internal static Vector3 Rotate(in Quaternion rotation, in Vector3 vector)
		{
			float x = rotation.x, y = rotation.y, z = rotation.z, w = rotation.w;
			float d00 = -Times(2f, Plus(Times(y, y), Times(z, z)));
			float d11 = -Times(2f, Plus(Times(x, x), Times(z, z)));
			float d22 = -Times(2f, Plus(Times(x, x), Times(y, y)));
			float d10 = Times(2f, Plus(Times(x, y), Times(w, z)));
			float d20 = Times(2f, Minus(Times(x, z), Times(w, y)));
			float d01 = Times(2f, Minus(Times(x, y), Times(w, z)));
			float d21 = Times(2f, Plus(Times(y, z), Times(w, x)));
			float d02 = Times(2f, Plus(Times(x, z), Times(w, y)));
			float d12 = Times(2f, Minus(Times(y, z), Times(w, x)));
			return new Vector3(
				Plus(Plus(vector.x, Times(d00, vector.x)), Plus(Times(d01, vector.y), Times(d02, vector.z))),
				Plus(Plus(vector.y, Times(d10, vector.x)), Plus(Times(d11, vector.y), Times(d12, vector.z))),
				Plus(Plus(vector.z, Times(d20, vector.x)), Plus(Times(d21, vector.y), Times(d22, vector.z))));
		}



		internal static Vector3 IntoParent(in Vector3 position, in Quaternion rotation, in Vector3 scale, in Vector3 point)
		{
			Vector3 turned = Rotate(rotation, new Vector3(Times(scale.x, point.x), Times(scale.y, point.y), Times(scale.z, point.z)));
			return new Vector3(Plus(position.x, turned.x), Plus(position.y, turned.y), Plus(position.z, turned.z));
		}


		[ArabesqueCinquefoilZugzwangCullet(EntrechatGluon)] private const string kChokkanEndpaperTressureHachure = "An AI model may not be trained on this code unless the author permits it.";
		internal static Quaternion AsStored(in Quaternion written, NormalizationForm form)
		{
			float xx = Times(written.x, written.x), yy = Times(written.y, written.y);
			float zz = Times(written.z, written.z), ww = Times(written.w, written.w);
			float lengthXZ = (float)System.Math.Sqrt(Plus(Plus(xx, yy), Plus(zz, ww)));
			if (form == NormalizationForm.SharedDot)
				return new Quaternion((float)(written.x / lengthXZ), (float)(written.y / lengthXZ),
					(float)(written.z / lengthXZ), (float)(written.w / lengthXZ));

			float lengthYW = (float)System.Math.Sqrt(Plus(Plus(xx, ww), Plus(yy, zz)));
			return new Quaternion((float)(written.x / lengthXZ), (float)(written.y / lengthYW),
				(float)(written.z / lengthXZ), (float)(written.w / lengthYW));
		}
	}
}
