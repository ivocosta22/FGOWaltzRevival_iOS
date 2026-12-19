using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dress.UI.Common.SnapScroll
{
	public class SnapScrollView : ScrollRect
	{
		[SerializeField]
		private int page;

		private int maxPage;

		[SerializeField]
		private float pageSize;

		[SerializeField]
		private float scrollableDistance;

		[SerializeField]
		private TweenAnchorPosition tween;

		private Vector3 dragPos;

		private Vector3 prevDragPos;

		private float pageOffset;

		[SerializeField]
		private bool loop;

		[CompilerGenerated]
		private Action m_OnPageChanged;

		private int _page;

		public int Page
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int MaxPage
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float PageSize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float PageOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ScrollableDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public TweenAnchorPosition Tween
		{
			get
			{
				return null;
			}
		}

		public event Action OnPageChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected override void Awake()
		{
		}

		private GameObject getClone(GameObject src)
		{
			return null;
		}

		public void Init()
		{
		}

		public void InitPage(int p)
		{
		}

		private void Update()
		{
		}

		public override void OnBeginDrag(PointerEventData eventData)
		{
		}

		public override void OnDrag(PointerEventData eventData)
		{
		}

		public override void OnEndDrag(PointerEventData eventData)
		{
		}

		private float pagePosX(int page)
		{
			return 0f;
		}

		public void RefreshPage(bool isPlayAnimation = true)
		{
		}

		private void loopCheck()
		{
		}
	}
}
