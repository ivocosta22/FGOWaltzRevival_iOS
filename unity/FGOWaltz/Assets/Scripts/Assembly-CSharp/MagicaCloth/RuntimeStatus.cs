using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	public class RuntimeStatus
	{
		private bool init;

		private bool initError;

		private bool enable;

		private bool userEnable;

		private bool runtimeError;

		private bool dispose;

		private bool isActive;

		private HashSet<RuntimeStatus> parentStatusSet;

		private HashSet<RuntimeStatus> childStatusSet;

		public Action updateStatusAction;

		public Action disconnectedAction;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public bool IsInitComplete
		{
			get
			{
				return false;
			}
		}

		public bool IsInitSuccess
		{
			get
			{
				return false;
			}
		}

		public bool IsInitError
		{
			get
			{
				return false;
			}
		}

		public bool IsDispose
		{
			get
			{
				return false;
			}
		}

		public void SetInitComplete()
		{
		}

		public void SetInitError()
		{
		}

		public bool SetEnable(bool sw)
		{
			return false;
		}

		public bool SetUserEnable(bool sw)
		{
			return false;
		}

		public bool SetRuntimeError(bool sw)
		{
			return false;
		}

		public void SetDispose()
		{
		}

		public bool UpdateStatus()
		{
			return false;
		}

		public void AddParentStatus(RuntimeStatus status)
		{
		}

		public void RemoveParentStatus(RuntimeStatus status)
		{
		}

		public void AddChildStatus(RuntimeStatus status)
		{
		}

		public void RemoveChildStatus(RuntimeStatus status)
		{
		}

		private bool IsParentStatusActive()
		{
			return false;
		}
	}
}
