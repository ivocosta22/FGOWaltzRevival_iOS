using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.UI.Loading.Views
{
	public class LoadingStatusView : MonoBehaviour
	{
		[SerializeField]
		private Text statusText;

		private Subject<Unit> refreshSubject;

		private static readonly string[] LoadingText;

		private void Awake()
		{
		}

		protected void OnEnable()
		{
		}
	}
}
