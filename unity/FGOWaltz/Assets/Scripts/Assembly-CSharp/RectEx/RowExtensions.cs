using System.Collections.Generic;
using UnityEngine;

namespace RectEx
{
	public static class RowExtensions
	{
		private class Cell
		{
			public float Weight { get; private set; }

			public float FixedWidth { get; private set; }

			public bool HasWidth
			{
				get
				{
					return false;
				}
			}

			public Cell(float weight, float fixedWidth)
			{
			}

			public float GetWidth(float weightUnit)
			{
				return 0f;
			}
		}

		private const float SPACE = 2f;

		public static Rect[] Row(this Rect rect, int count, float space = 2f)
		{
			return null;
		}

		public static Rect[] Row(this Rect rect, float[] weights, float space = 2f)
		{
			return null;
		}

		public static Rect[] Row(this Rect rect, float[] weights, float[] widthes, float space = 2f)
		{
			return null;
		}

		private static Rect[] RowTwoSlices(Rect rect, float space)
		{
			return null;
		}

		private static Rect[] RowThreeSlices(Rect rect, float space)
		{
			return null;
		}

		private static Rect[] RowSafe(Rect rect, float[] weights, float[] widthes, float space)
		{
			return null;
		}

		private static float GetWeightUnit(float fullWidth, IEnumerable<Cell> cells, float space)
		{
			return 0f;
		}
	}
}
