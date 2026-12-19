using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerWindData : PhysicsManagerAccess
	{
		public enum WindType
		{
			None = 0,
			Direction = 1
		}

		[StructLayout((LayoutKind)0, Size = 32)]
		public struct WindData
		{
			public WindType windType;

			public uint flag;

			public int transformIndex;

			public float main;

			public float turbulence;

			public float3 direction;

			public bool IsFlag(uint flag)
			{
				return false;
			}

			public void SetFlag(uint flag, bool sw)
			{
			}

			public void SetEnable(bool sw)
			{
			}

			public bool IsActive()
			{
				return false;
			}
		}

		[BurstCompile]
		private struct UpdateWindJob : IJobParallelFor
		{
			public float dtime;

			public float elapsedTime;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			public NativeArray<WindData> windData;

			public void Execute(int index)
			{
			}
		}

		public const uint Flag_Enable = 1u;

		public FixedNativeList<WindData> windDataList;

		private List<int> directionalWindList;

		public int DirectionalWindId
		{
			get
			{
				return 0;
			}
		}

		public override void Create()
		{
		}

		public override void Dispose()
		{
		}

		public int CreateWind(WindType windType, float main, float turbulence)
		{
			return 0;
		}

		public void RemoveWind(int windId)
		{
		}

		public void SetEnable(int windId, bool sw, Transform target)
		{
		}

		public bool IsActive(int windId)
		{
			return false;
		}

		public void SetFlag(int windId, uint flag, bool sw)
		{
		}

		public void SetParameter(int windId, float main, float turbulence)
		{
		}

		public void UpdateWind()
		{
		}
	}
}
