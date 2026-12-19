using UnityEngine;

namespace OneLine
{
	public class SeparatorAttribute : PropertyAttribute
	{
		public string Text { get; set; }

		public int Thickness { get; set; }

		public SeparatorAttribute()
		{
		}

		public SeparatorAttribute(string text)
		{
		}

		public SeparatorAttribute(string text, int thickness)
		{
		}
	}
}
