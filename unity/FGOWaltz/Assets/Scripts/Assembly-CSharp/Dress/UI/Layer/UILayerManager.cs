using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dress.UI.Layer
{
	public class UILayerManager : MonoBehaviour
	{
		private struct DisposeOverlayUILayer : IDisposable
		{
			private readonly UILayerManager manager;

			private readonly UILayerController layer;

			public DisposeOverlayUILayer(UILayerManager manager, UILayerController layer)
			{
				this.manager = null;
				this.layer = null;
			}

			public void Dispose()
			{
			}
		}

		private List<UILayerController> layers;

		private List<UILayerController> overlayLayers;

		private bool isDirty;

		public static UILayerManager Instance { get; private set; }

		public static void Initialize()
		{
		}

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		public void Add(UILayerController layer)
		{
		}

		public void Remove(UILayerController layer)
		{
		}

		public IDisposable Overlay(UILayerController layer)
		{
			return null;
		}

		public void UnsetOverlay(UILayerController layer)
		{
		}

		private void Invalidate()
		{
		}

		private void UpdateSortingOrders()
		{
		}
	}
}
