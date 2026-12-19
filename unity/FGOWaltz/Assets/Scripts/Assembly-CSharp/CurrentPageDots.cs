using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrentPageDots : MonoBehaviour
{
	private class DotParts : IDisposable
	{
		private Transform dotRoot;

		private Image on;

		private Image off;

		public DotParts(Transform original, Transform parent, bool isOn = false)
		{
		}

		public DotParts(Transform master, bool isOn = true)
		{
		}

		private void Reset(bool isOn)
		{
		}

		public void SetOn(bool isOn)
		{
		}

		public void Dispose()
		{
		}
	}

	private int maxPage;

	private int currentPage;

	private Transform dotOriginal;

	private List<DotParts> pages;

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

	public int CurrentPage
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void AddDot(int count = 1)
	{
	}

	private void RemoveDot(int count = 1)
	{
	}
}
