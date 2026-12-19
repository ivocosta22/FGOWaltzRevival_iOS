using UnityEngine;

namespace OneLine
{
	public class ExpandableAttribute : PropertyAttribute
	{
		public bool ReadOnly { get; private set; }

		public ExpandableAttribute(bool readOnly = false)
		{
		}
	}
}
