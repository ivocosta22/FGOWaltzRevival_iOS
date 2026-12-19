namespace OneLine
{
	public class WidthAttribute : WeightAttribute
	{
		private float width;

		public float Width
		{
			get
			{
				return 0f;
			}
		}

		public WidthAttribute(float width)
			: base(0f)
		{
		}
	}
}
