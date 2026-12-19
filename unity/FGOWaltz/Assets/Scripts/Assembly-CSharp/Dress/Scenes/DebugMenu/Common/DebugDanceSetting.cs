using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.Common
{
	public class DebugDanceSetting : MonoBehaviour
	{
		[SerializeField]
		private LayoutGroup tabGroup;

		[SerializeField]
		private LayoutGroup contentsGroup;

		[SerializeField]
		private LayoutGroup footerItem;

		[SerializeField]
		private Button tabParts;

		[SerializeField]
		private LayoutGroup listParts;

		[SerializeField]
		private DebugItemController itemController;

		private LayoutGroup currentList;

		private void Awake()
		{
		}

		private void SwitchActiveList(LayoutGroup list)
		{
		}

		private LayoutGroup AddTabWithList(string name)
		{
			return null;
		}
	}
}
