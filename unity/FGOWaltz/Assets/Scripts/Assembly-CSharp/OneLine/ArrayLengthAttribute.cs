using System;

namespace OneLine
{
	public class ArrayLengthAttribute : Attribute
	{
		private int length;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public ArrayLengthAttribute(int lenth)
		{
		}
	}
}
