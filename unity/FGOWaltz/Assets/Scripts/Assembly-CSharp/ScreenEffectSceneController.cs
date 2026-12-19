using Dress.Core.Graphics.ScreenEffect;
using Dress.Core.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class ScreenEffectSceneController : SceneController
{
	[SerializeField]
	private Button crossFadeButton;

	[SerializeField]
	private ScreenEffectCrossFade crossFade;

	[SerializeField]
	private Button blurButton;

	[SerializeField]
	private ScreenEffectBlur blur;

	public override SceneHandle SceneHandle
	{
		get
		{
			return SceneHandle.DebugMenuTop;
		}
	}

	public override HeaderKind HeaderKind
	{
		get
		{
			return HeaderKind.None;
		}
	}

	public override FooterKind FooterKind
	{
		get
		{
			return FooterKind.None;
		}
	}

	public override int ScreenNameId
	{
		get
		{
			return 0;
		}
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
