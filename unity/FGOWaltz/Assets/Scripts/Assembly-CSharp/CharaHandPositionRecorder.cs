using System.Collections.Generic;
using UnityEngine;

public class CharaHandPositionRecorder : MonoBehaviour
{
	private Collider myCollider;

	private readonly Dictionary<string, Collider> hitColliders;

	private Transform elbowTransform;

	public GameObject debugObj1;

	public GameObject debugObj2;

	private void Awake()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}

	private void SetHitCollider(Collider target, bool set)
	{
	}

	private void OnDestroy()
	{
	}

	public void Initialize(GameObject obj1, GameObject obj2)
	{
	}

	public void GetHandPosition(out Vector3 handPos, out Quaternion handRot, out Vector3 elbowPos, out Quaternion elbowRot)
	{
		handPos = default(Vector3);
		handRot = default(Quaternion);
		elbowPos = default(Vector3);
		elbowRot = default(Quaternion);
	}

	private void LateUpdate()
	{
	}
}
