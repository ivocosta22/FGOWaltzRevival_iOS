using System;
using UnityEngine.Networking;

namespace Athena.Asset.Loader
{
	internal class WebRequestQueueOperation
	{
		public UnityWebRequestAsyncOperation Result;

		public Action<UnityWebRequestAsyncOperation> OnComplete;

		internal UnityWebRequest m_WebRequest;

		public bool IsDone
		{
			get
			{
				return false;
			}
		}

		public WebRequestQueueOperation(UnityWebRequest request)
		{
		}

		internal void Complete(UnityWebRequestAsyncOperation asyncOp)
		{
		}
	}
}
