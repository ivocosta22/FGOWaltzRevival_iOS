using System;
using UnityEngine;

[CreateAssetMenu]
public class CharaHandPositionList : ScriptableObject
{
	[Serializable]
	public class PositionBuffer
	{
		private const int PARAM_NUM = 7;

		public float[] buffer;

		public void Get(int startFrame, int frame, out Vector3 pos, out Quaternion rot, out int hitFrame)
		{
			pos = default(Vector3);
			rot = default(Quaternion);
			hitFrame = default(int);
		}
	}

	public enum Hand
	{
		L = 0,
		R = 1
	}

	public int startFrame;

	public PositionBuffer[] hands;

	public PositionBuffer[] elbows;

	public void Get(Hand hand, int frame, out Vector3 handPos, out Quaternion handRot, out Vector3 elbowPos, out Quaternion elbowRot, out int hitFrame)
	{
		handPos = default(Vector3);
		handRot = default(Quaternion);
		elbowPos = default(Vector3);
		elbowRot = default(Quaternion);
		hitFrame = default(int);
	}
}
