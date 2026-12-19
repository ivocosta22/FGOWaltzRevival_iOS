using UnityEngine;

public class AutoIdle : MonoBehaviour
{
	[SerializeField]
	private AutoIdleSetting setting;

	[SerializeField]
	private Animator animator;

	private AutoIdleSetting.AutoIdleData data;

	private float start;

	private float fadeStart;

	private float fadeTime;

	private bool isDirect;

	public string noAnimation;

	private void Update()
	{
	}

	public void SetLabelDirect(int labelHash, bool direct = true)
	{
	}

	private void LateUpdate()
	{
	}

	public void SetIdleSetting(AutoIdleSetting settingData, Animator idleAnimator)
	{
	}

	public void Fadeout(int frame)
	{
	}

	public bool IsEndFadeout()
	{
		return false;
	}
}
