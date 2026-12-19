using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public static class DataHashExtensions
	{
		public const int NullHash = 397610387;

		public const int NumberHash = 932781045;

		public static int GetDataHash(this object data)
		{
			return 0;
		}

		public static int GetDataHash(this IDataHash data)
		{
			return 0;
		}

		public static int GetDataHash<T>(this T[] data)
		{
			return 0;
		}

		public static int GetDataHash<T>(this List<T> data)
		{
			return 0;
		}

		public static int GetDataCountHash<T>(this T[] data)
		{
			return 0;
		}

		public static int GetDataCountHash<T>(this List<T> data)
		{
			return 0;
		}

		public static ulong GetVectorDataHash(Vector3 v)
		{
			return 0uL;
		}
	}
}
