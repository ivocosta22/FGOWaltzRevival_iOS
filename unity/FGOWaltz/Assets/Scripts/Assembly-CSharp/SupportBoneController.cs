using UnityEngine;

[ExecuteInEditMode]
internal class SupportBoneController : MonoBehaviour
{
	[SerializeField]
	private Transform effectiveBone;

	[SerializeField]
	private Vector3 scale;

	[SerializeField]
	private AnimationCurve curve;

	[SerializeField]
	private Vector3 originalPosition;

	[SerializeField]
	private Vector3 originalEffectiveRotation;

	private Quaternion originalEffectiveQuaternion;

	private Vector3 tmp;

	private void Awake()
	{
	}

	private void LateUpdate()
	{
	}
}
