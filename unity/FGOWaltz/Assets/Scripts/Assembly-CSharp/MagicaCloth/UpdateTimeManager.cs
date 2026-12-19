using System;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public class UpdateTimeManager
	{
		public enum UpdateCount
		{
			_60 = 60,
			_90_Default = 90,
			_120 = 120,
			_150 = 150,
			_180 = 180
		}

		public enum UpdateMode
		{
			UnscaledTime = 0,
			OncePerFrame = 1,
			DelayUnscaledTime = 10
		}

		[SerializeField]
		private UpdateCount updatePerSeccond;

		[SerializeField]
		private UpdateMode updateMode;

		private float timeScale;

		[SerializeField]
		private float futurePredictionRate;

		public int UpdatePerSecond
		{
			get
			{
				return 0;
			}
		}

		public float UpdateIntervalTime
		{
			get
			{
				return 0f;
			}
		}

		public float UpdatePower
		{
			get
			{
				return 0f;
			}
		}

		public float TimeScale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float DeltaTime
		{
			get
			{
				return 0f;
			}
		}

		public float AverageDeltaTime
		{
			get
			{
				return 0f;
			}
		}

		public bool IsUnscaledUpdate
		{
			get
			{
				return false;
			}
		}

		public bool IsDelay
		{
			get
			{
				return false;
			}
		}

		public float FuturePredictionRate
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public UpdateMode GetUpdateMode()
		{
			return UpdateMode.UnscaledTime;
		}

		public void SetUpdateMode(UpdateMode mode)
		{
		}

		public void SetUpdatePerSecond(UpdateCount ucount)
		{
		}
	}
}
