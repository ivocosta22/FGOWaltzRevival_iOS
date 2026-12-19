using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class Utility
	{
		public static uint PackPair(int v0, int v1)
		{
			return 0u;
		}

		public static void UnpackPair(uint pack, out int v0, out int v1)
		{
			v0 = default(int);
			v1 = default(int);
		}

		public static ulong PackTriple(int v0, int v1, int v2)
		{
			return 0uL;
		}

		public static void UnpackTriple(ulong pack, out int v0, out int v1, out int v2)
		{
			v0 = default(int);
			v1 = default(int);
			v2 = default(int);
		}

		public static ulong PackQuater(int v0, int v1, int v2, int v3)
		{
			return 0uL;
		}

		public static void UnpackQuater(ulong pack, out int v0, out int v1, out int v2, out int v3)
		{
			v0 = default(int);
			v1 = default(int);
			v2 = default(int);
			v3 = default(int);
		}

		public static uint Pack16(int hi, int low)
		{
			return 0u;
		}

		public static int Unpack16Hi(uint pack)
		{
			return 0;
		}

		public static int Unpack16Low(uint pack)
		{
			return 0;
		}

		public static ulong Pack32(int hi, int low)
		{
			return 0uL;
		}

		public static int Unpack32Hi(ulong pack)
		{
			return 0;
		}

		public static int Unpack32Low(ulong pack)
		{
			return 0;
		}

		public static void CalcFinalDataWorldPositionNormalTangent(FinalData final, out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector4> wtanList)
		{
			wposList = null;
			wnorList = null;
			wtanList = null;
		}

		public static void CalcFinalDataChildWorldPositionNormalTangent(FinalData final, int meshIndex, List<Vector3> sposList, List<Vector3> snorList, List<Vector4> stanList, out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector4> wtanList)
		{
			wposList = null;
			wnorList = null;
			wtanList = null;
		}

		public static void CalcLocalPositionNormalTangent(Transform root, List<Vector3> wposList, List<Vector3> wnorList, List<Vector4> wtanList)
		{
		}
	}
}
