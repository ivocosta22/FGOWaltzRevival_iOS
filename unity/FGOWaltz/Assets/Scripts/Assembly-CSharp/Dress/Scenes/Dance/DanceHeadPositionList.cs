using UnityEngine;

namespace Dress.Scenes.Dance
{
	[CreateAssetMenu]
	public class DanceHeadPositionList : ScriptableObject
	{
		private const int PARAM_NUM = 5;

		public int startFrame;

		public float[] positions;

		public void Get(int frame, out Vector3 pos, out int hitFrame, bool isRoot)
		{
			pos = default(Vector3);
			hitFrame = default(int);
		}
	}
}
