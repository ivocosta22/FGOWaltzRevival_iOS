using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Athena.Asset.Loader
{
	internal static class WebRequestQueue
	{
		private static int s_MaxRequest;

		internal static Queue<WebRequestQueueOperation> s_QueuedOperations;

		internal static List<UnityWebRequestAsyncOperation> s_ActiveRequests;

		public static WebRequestQueueOperation QueueRequest(UnityWebRequest request)
		{
			return null;
		}

		private static void OnWebAsyncOpComplete(AsyncOperation operation)
		{
		}
	}
}
