using System;

namespace OneLine
{
	public class WeightAttribute : Attribute
	{
		private float weight;

		public float Weight
		{
			get
			{
				return 0f;
			}
		}

		public WeightAttribute(float weight)
		{
		}
	}
}
