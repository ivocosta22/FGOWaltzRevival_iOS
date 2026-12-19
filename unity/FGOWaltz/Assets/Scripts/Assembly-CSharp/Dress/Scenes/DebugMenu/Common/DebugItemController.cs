using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.Common
{
	public class DebugItemController : MonoBehaviour
	{
		[SerializeField]
		private Toggle toggleParts;

		[SerializeField]
		private ToggleGroup radioParts;

		[SerializeField]
		private Toggle radioItem;

		[SerializeField]
		private Button buttonParts;

		private Dictionary<ValueTuple<LayoutGroup, ReactiveProperty<int>, int>, Toggle> itemDic;

		public void Initialize()
		{
		}

		public void AddToggleItemToList(LayoutGroup list, string name, ReactiveProperty<bool> prop)
		{
		}

		public void AddRadioItemToList(LayoutGroup list, string name, string[] itemName, ReactiveProperty<int> prop)
		{
		}

		public void AddButtonToList(LayoutGroup list, string name, Action<Unit> exec)
		{
		}
	}
}
