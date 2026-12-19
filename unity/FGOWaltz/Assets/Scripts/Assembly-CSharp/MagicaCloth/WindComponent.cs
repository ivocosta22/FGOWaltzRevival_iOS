using UnityEngine;

namespace MagicaCloth
{
	public abstract class WindComponent : MonoBehaviour
	{
		protected int windId;

		protected RuntimeStatus status;

		public RuntimeStatus Status
		{
			get
			{
				return null;
			}
		}

		protected virtual void Start()
		{
		}

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void Update()
		{
		}

		private void Init()
		{
		}

		protected void OnUpdateStatus()
		{
		}

		public virtual bool VerifyData()
		{
			return false;
		}

		protected virtual void OnInit()
		{
		}

		protected virtual void OnDispose()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnActive()
		{
		}

		protected virtual void OnInactive()
		{
		}

		protected void EnableWind()
		{
		}

		protected void DisableWind()
		{
		}

		protected void RemoveWind()
		{
		}

		protected abstract void CreateWind();
	}
}
