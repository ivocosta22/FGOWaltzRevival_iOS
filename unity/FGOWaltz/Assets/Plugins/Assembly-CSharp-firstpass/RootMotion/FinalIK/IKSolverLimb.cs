using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverLimb : IKSolverTrigonometric
	{
		[Serializable]
		public enum BendModifier
		{
			Animation = 0,
			Target = 1,
			Parent = 2,
			Arm = 3,
			Goal = 4
		}

		[Serializable]
		[StructLayout((LayoutKind)0, Size = 28)]
		public struct AxisDirection
		{
			public Vector3 direction;

			public Vector3 axis;

			public float dot;

			public AxisDirection(Vector3 direction, Vector3 axis)
			{
				this.direction = default(Vector3);
				this.axis = default(Vector3);
				dot = 0f;
			}
		}

		public AvatarIKGoal goal;

		public BendModifier bendModifier;

		public float maintainRotationWeight;

		public float bendModifierWeight;

		public Transform bendGoal;

		private bool maintainBendFor1Frame;

		private bool maintainRotationFor1Frame;

		private Quaternion defaultRootRotation;

		private Quaternion parentDefaultRotation;

		private Quaternion bone3RotationBeforeSolve;

		private Quaternion maintainRotation;

		private Quaternion bone3DefaultRotation;

		private Vector3 _bendNormal;

		private Vector3 animationNormal;

		private AxisDirection[] axisDirectionsLeft;

		private AxisDirection[] axisDirectionsRight;

		private AxisDirection[] axisDirections
		{
			get
			{
				return null;
			}
		}

		public void MaintainRotation()
		{
		}

		public void MaintainBend()
		{
		}

		protected override void OnInitiateVirtual()
		{
		}

		protected override void OnUpdateVirtual()
		{
		}

		protected override void OnPostSolveVirtual()
		{
		}

		public IKSolverLimb()
		{
		}

		public IKSolverLimb(AvatarIKGoal goal)
		{
		}

		private void StoreAxisDirections(ref AxisDirection[] axisDirections)
		{
		}

		private Vector3 GetModifiedBendNormal()
		{
			return default(Vector3);
		}
	}
}
