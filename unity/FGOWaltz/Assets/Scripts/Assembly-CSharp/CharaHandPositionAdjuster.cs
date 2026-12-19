using Dress.Core.Common;
using RootMotion.FinalIK;
using UnityEngine;

public class CharaHandPositionAdjuster : MonoBehaviour
{
	private FrameProvider frameProvider;

	private CharaHandPositionList positionList;

	private readonly GameObject[] targetHandObjects;

	private readonly GameObject[] targetElbowObjects;

	private readonly ArmIK[] armIKs;

	private readonly Vector3[] tmpVectors;

	private readonly Quaternion[] tmpQuaternions;

	private readonly GameObject[] debugObjs;

	public void Initialized(FrameProvider frameProvider, CharaHandPositionList positionList, GameObject debugObj)
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}
}
