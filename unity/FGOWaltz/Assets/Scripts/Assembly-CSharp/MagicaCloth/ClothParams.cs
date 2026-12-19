using System;
using System.Collections.Generic;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	[Serializable]
	public class ClothParams
	{
		public enum AdjustMode
		{
			None = 0,
			XYMove = 1,
			XZMove = 2,
			YZMove = 3
		}

		public enum ParamType
		{
			Radius = 0,
			Mass = 1,
			Gravity = 2,
			Drag = 3,
			MaxVelocity = 4,
			WorldInfluence = 5,
			ClampDistance = 6,
			ClampPosition = 7,
			ClampRotation = 8,
			RestoreDistance = 9,
			RestoreRotation = 10,
			Spring = 11,
			AdjustRotation = 12,
			AirLine = 13,
			TriangleBend = 14,
			Volume = 15,
			ColliderCollision = 16,
			RotationInterpolation = 17,
			DistanceDisable = 18,
			ExternalForce = 19
		}

		[SerializeField]
		public BezierParam radius;

		[SerializeField]
		public BezierParam mass;

		[SerializeField]
		public bool useGravity;

		[SerializeField]
		public BezierParam gravity;

		[SerializeField]
		public bool useDirectionalDamping;

		[SerializeField]
		public Transform directionalDampingObject;

		[SerializeField]
		public BezierParam directionalDamping;

		[SerializeField]
		public bool useDrag;

		[SerializeField]
		public BezierParam drag;

		[SerializeField]
		public bool useMaxVelocity;

		[SerializeField]
		public BezierParam maxVelocity;

		[SerializeField]
		public Transform influenceTarget;

		[SerializeField]
		public BezierParam worldMoveInfluence;

		[SerializeField]
		public BezierParam worldRotationInfluence;

		[SerializeField]
		public float massInfluence;

		[SerializeField]
		public float windInfluence;

		[SerializeField]
		public float windRandomScale;

		[SerializeField]
		public bool useDistanceDisable;

		[SerializeField]
		public Transform disableReferenceObject;

		[SerializeField]
		public float disableDistance;

		[SerializeField]
		public float disableFadeDistance;

		[SerializeField]
		public bool useResetTeleport;

		[SerializeField]
		public float teleportDistance;

		[SerializeField]
		public float teleportRotation;

		[SerializeField]
		public bool useClampDistanceRatio;

		[SerializeField]
		public float clampDistanceMinRatio;

		[SerializeField]
		public float clampDistanceMaxRatio;

		[SerializeField]
		public float clampDistanceVelocityInfluence;

		[SerializeField]
		public bool useClampPositionLength;

		[SerializeField]
		public BezierParam clampPositionLength;

		[SerializeField]
		public float clampPositionRatioX;

		[SerializeField]
		public float clampPositionRatioY;

		[SerializeField]
		public float clampPositionRatioZ;

		[SerializeField]
		public float clampPositionVelocityInfluence;

		[SerializeField]
		public bool useClampRotation;

		[SerializeField]
		public BezierParam clampRotationAngle;

		[SerializeField]
		public float clampRotationVelocityInfluence;

		[SerializeField]
		public float restoreDistanceVelocityInfluence;

		[SerializeField]
		public BezierParam structDistanceStiffness;

		[SerializeField]
		public bool useBendDistance;

		[SerializeField]
		public int bendDistanceMaxCount;

		[SerializeField]
		public BezierParam bendDistanceStiffness;

		[SerializeField]
		public bool useNearDistance;

		[SerializeField]
		public int nearDistanceMaxCount;

		[SerializeField]
		public float nearDistanceMaxDepth;

		[SerializeField]
		public BezierParam nearDistanceLength;

		[SerializeField]
		public BezierParam nearDistanceStiffness;

		[SerializeField]
		public bool useRestoreRotation;

		[SerializeField]
		public BezierParam restoreRotation;

		[SerializeField]
		public float restoreRotationVelocityInfluence;

		[SerializeField]
		public bool useSpring;

		[SerializeField]
		public float springPower;

		[SerializeField]
		public float springRadius;

		[SerializeField]
		public float springScaleX;

		[SerializeField]
		public float springScaleY;

		[SerializeField]
		public float springScaleZ;

		[SerializeField]
		public float springIntensity;

		[SerializeField]
		public BezierParam springDirectionAtten;

		[SerializeField]
		public BezierParam springDistanceAtten;

		[SerializeField]
		public bool useAdjustRotation;

		[SerializeField]
		public AdjustMode adjustMode;

		[SerializeField]
		public float adjustRotationPower;

		[SerializeField]
		public bool useTriangleBend;

		[SerializeField]
		public BezierParam triangleBend;

		[SerializeField]
		public bool useVolume;

		[SerializeField]
		public float maxVolumeLength;

		[SerializeField]
		public BezierParam volumeStretchStiffness;

		[SerializeField]
		public BezierParam volumeShearStiffness;

		[SerializeField]
		public bool useCollision;

		[SerializeField]
		public float friction;

		[SerializeField]
		public bool keepInitialShape;

		[SerializeField]
		public bool useLineAvarageRotation;

		[SerializeField]
		public bool useFixedNonRotation;

		public HashSet<ParamType> changeSet;

		public bool UseGravity
		{
			get
			{
				return false;
			}
		}

		public bool UseDirectionalDamping
		{
			get
			{
				return false;
			}
		}

		public Transform DirectionalDampingObject
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool UseDrag
		{
			get
			{
				return false;
			}
		}

		public bool UseMaxVelocity
		{
			get
			{
				return false;
			}
		}

		public float MassInfluence
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float WindInfluence
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float WindRandomScale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool UseResetTeleport
		{
			get
			{
				return false;
			}
		}

		public float TeleportDistance
		{
			get
			{
				return 0f;
			}
		}

		public float TeleportRotation
		{
			get
			{
				return 0f;
			}
		}

		public bool UseDistanceDisable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Transform DisableReferenceObject
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float DisableDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float DisableFadeDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool UseClampDistanceRatio
		{
			get
			{
				return false;
			}
		}

		public float ClampDistanceMinRatio
		{
			get
			{
				return 0f;
			}
		}

		public float ClampDistanceMaxRatio
		{
			get
			{
				return 0f;
			}
		}

		public float ClampDistanceVelocityInfluence
		{
			get
			{
				return 0f;
			}
		}

		public bool UseClampPositionLength
		{
			get
			{
				return false;
			}
		}

		public Vector3 ClampPositionAxisRatio
		{
			get
			{
				return default(Vector3);
			}
		}

		public float ClampPositionVelocityInfluence
		{
			get
			{
				return 0f;
			}
		}

		public bool UseClampRotation
		{
			get
			{
				return false;
			}
		}

		public float ClampRotationVelocityInfluence
		{
			get
			{
				return 0f;
			}
		}

		public float RestoreDistanceVelocityInfluence
		{
			get
			{
				return 0f;
			}
		}

		public bool UseBendDistance
		{
			get
			{
				return false;
			}
		}

		public int BendDistanceMaxCount
		{
			get
			{
				return 0;
			}
		}

		public bool UseNearDistance
		{
			get
			{
				return false;
			}
		}

		public int NearDistanceMaxCount
		{
			get
			{
				return 0;
			}
		}

		public float NearDistanceMaxDepth
		{
			get
			{
				return 0f;
			}
		}

		public bool UseRestoreRotation
		{
			get
			{
				return false;
			}
		}

		public float RestoreRotationVelocityInfluence
		{
			get
			{
				return 0f;
			}
		}

		public bool UseSpring
		{
			get
			{
				return false;
			}
		}

		public float SpringRadius
		{
			get
			{
				return 0f;
			}
		}

		public Vector3 SpringRadiusScale
		{
			get
			{
				return default(Vector3);
			}
		}

		public float SpringIntensity
		{
			get
			{
				return 0f;
			}
		}

		public bool UseAdjustRotation
		{
			get
			{
				return false;
			}
		}

		public AdjustMode AdjustRotationMode
		{
			get
			{
				return AdjustMode.None;
			}
		}

		public Vector3 AdjustRotationVector
		{
			get
			{
				return default(Vector3);
			}
		}

		public bool UseTriangleBend
		{
			get
			{
				return false;
			}
		}

		public bool UseVolume
		{
			get
			{
				return false;
			}
		}

		public bool UseCollision
		{
			get
			{
				return false;
			}
		}

		public float Friction
		{
			get
			{
				return 0f;
			}
		}

		public bool KeepInitialShape
		{
			get
			{
				return false;
			}
		}

		public bool UseLineAvarageRotation
		{
			get
			{
				return false;
			}
		}

		public bool UseFixedNonRotation
		{
			get
			{
				return false;
			}
		}

		public void SetChangeParam(ParamType ptype)
		{
		}

		public bool ChangedParam(ParamType ptype)
		{
			return false;
		}

		public void ClearChangeParam()
		{
		}

		public void SetRadius(float sval, float eval)
		{
		}

		public float GetRadius(float depth)
		{
			return 0f;
		}

		public void SetMass(float sval, float eval, bool useEval = true, float cval = 0f, bool useCval = false)
		{
		}

		public BezierParam GetMass()
		{
			return null;
		}

		public void SetGravity(bool sw, float sval = -9.8f, float eval = -9.8f)
		{
		}

		public BezierParam GetGravity()
		{
			return null;
		}

		public void SetDirectionalDamping(bool sw, float sval = 1f, float eval = 0.1f, float curve = -0.5f, Transform target = null)
		{
		}

		public BezierParam GetDirectionalDamping()
		{
			return null;
		}

		public void SetDrag(bool sw, float sval = 0.015f, float eval = 0.015f)
		{
		}

		public BezierParam GetDrag()
		{
			return null;
		}

		public void SetMaxVelocity(bool sw, float sval = 3f, float eval = 3f)
		{
		}

		public BezierParam GetMaxVelocity()
		{
			return null;
		}

		public void SetExternalForce(float massInfluence, float windInfluence, float windRandomScale)
		{
		}

		public void SetWorldInfluence(float moveval, float rotval)
		{
		}

		public BezierParam GetWorldMoveInfluence()
		{
			return null;
		}

		public BezierParam GetWorldRotationInfluence()
		{
			return null;
		}

		public Transform GetInfluenceTarget()
		{
			return null;
		}

		public void SetInfluenceTarget(Transform t)
		{
		}

		public void SetTeleport(bool sw, float distance = 0.2f, float rotation = 45f)
		{
		}

		public void SetDistanceDisable(bool sw, float distance = 20f, float fadeDistance = 5f, Transform referenceObject = null)
		{
		}

		public void SetClampDistanceRatio(bool sw, float minval = 0.1f, float maxval = 1.05f, float influence = 0.2f)
		{
		}

		public void SetClampPositionLength(bool sw, float sval = 0.03f, float eval = 0.2f, float ratioX = 1f, float ratioY = 1f, float ratioZ = 1f, float influence = 0.2f)
		{
		}

		public BezierParam GetClampPositionLength()
		{
			return null;
		}

		public void SetClampRotationAngle(bool sw, float sval = 30f, float eval = 30f, float influence = 0.2f)
		{
		}

		public BezierParam GetClampRotationAngle()
		{
			return null;
		}

		public void SetRestoreDistance(float influence = 1f, float structStiffness = 1f)
		{
		}

		public BezierParam GetStructDistanceStiffness()
		{
			return null;
		}

		public BezierParam GetBendDistanceStiffness()
		{
			return null;
		}

		public BezierParam GetNearDistanceLength()
		{
			return null;
		}

		public BezierParam GetNearDistanceStiffness()
		{
			return null;
		}

		public void SetRestoreRotation(bool sw, float sval = 0.02f, float eval = 0.001f, float influence = 0.3f)
		{
		}

		public BezierParam GetRotationPower()
		{
			return null;
		}

		public void SetSpring(bool sw, float power = 0f, float r = 0f, float sclx = 1f, float scly = 1f, float sclz = 1f, float intensity = 1f)
		{
		}

		public void SetSpringDirectionAtten(float sval, float eval, float cval)
		{
		}

		public void SetSpringDistanceAtten(float sval, float eval, float cval)
		{
		}

		public float GetSpringPower()
		{
			return 0f;
		}

		public float GetSpringDirectionAtten(float ratio)
		{
			return 0f;
		}

		public float GetSpringDistanceAtten(float ratio)
		{
			return 0f;
		}

		public void SetAdjustRotation(bool sw, AdjustMode amode = AdjustMode.None, float power = 0f)
		{
		}

		public void SetTriangleBend(bool sw, float sval = 0.03f, float eval = 0.03f)
		{
		}

		public float GetTriangleBendPower(float depth)
		{
			return 0f;
		}

		public BezierParam GetTriangleBendStiffness()
		{
			return null;
		}

		public void SetVolume(bool sw, float maxLength = 0.05f, float stiffness = 0.5f, float shear = 0.5f)
		{
		}

		public float GetMaxVolumeLength()
		{
			return 0f;
		}

		public BezierParam GetVolumeStretchStiffness()
		{
			return null;
		}

		public BezierParam GetVolumeShearStiffness()
		{
			return null;
		}

		public void SetCollision(bool sw, float friction = 0.2f)
		{
		}
	}
}
