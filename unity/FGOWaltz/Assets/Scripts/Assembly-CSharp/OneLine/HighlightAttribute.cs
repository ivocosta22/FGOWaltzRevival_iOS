using System;
using UnityEngine;

namespace OneLine
{
	public class HighlightAttribute : Attribute
	{
		public Color color;

		public Color Color
		{
			get
			{
				return default(Color);
			}
		}

		public HighlightAttribute()
		{
		}

		public HighlightAttribute(float red, float green, float blue, float alpha = 0.6f)
		{
		}
	}
}
