using UnityEngine;

namespace Dress.Core.Graphics
{
	[DisallowMultipleComponent]
	public class RenderOption : MonoBehaviour
	{
		public enum Grade
		{
			Normal = 0,
			Low = 1
		}

		public enum Type
		{
			Shadow = 0
		}

		public Type type;

		private Material mat;

		private Grade setting;

		public Grade Setting
		{
			get
			{
				return Grade.Normal;
			}
			set
			{
			}
		}

		public static RenderOption AttachComponent(GameObject gameObject)
		{
			return null;
		}
	}
}
