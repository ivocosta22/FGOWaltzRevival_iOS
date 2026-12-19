using System;
using System.Collections;
using UnityEngine;

public class CriAtomSource : CriMonoBehaviour
{
	public enum Status
	{
		Stop = 0,
		Prep = 1,
		Playing = 2,
		PlayEnd = 3,
		Error = 4
	}

	protected CriAtomEx3dSource source;

	private Vector3 lastPosition;

	private bool hasValidPosition;

	[SerializeField]
	private bool _playOnStart;

	[SerializeField]
	private string _cueName;

	[SerializeField]
	private string _cueSheet;

	[SerializeField]
	private bool _use3dPositioning;

	[SerializeField]
	private bool _loop;

	[SerializeField]
	private float _volume;

	[SerializeField]
	private float _pitch;

	[SerializeField]
	private bool _androidUseLowLatencyVoicePool;

	[SerializeField]
	private bool need_to_player_update_all;

	public CriAtomExPlayer player { get; protected set; }

	public bool playOnStart
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string cueName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string cueSheet
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool use3dPositioning
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool loop
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float volume
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float pitch
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float pan3dAngle
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float pan3dDistance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int startTime
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public long time
	{
		get
		{
			return 0L;
		}
	}

	public Status status
	{
		get
		{
			return Status.Stop;
		}
	}

	public bool attenuationDistanceSetting
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool androidUseLowLatencyVoicePool
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected void SetNeedToPlayerUpdateAll()
	{
	}

	protected virtual void InternalInitialize()
	{
	}

	protected virtual void InternalFinalize()
	{
	}

	protected override void Awake()
	{
	}

	private void OnEnable()
	{
	}

	protected override void OnDestroy()
	{
	}

	protected bool SetInitialSourcePosition()
	{
		return false;
	}

	protected virtual void SetInitialParameters()
	{
	}

	protected virtual void UpdatePosition()
	{
	}

	private void Start()
	{
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
	}

	public void OnDrawGizmos()
	{
	}

	public CriAtomExPlayback Play()
	{
		return default(CriAtomExPlayback);
	}

	public CriAtomExPlayback Play(string cueName)
	{
		return default(CriAtomExPlayback);
	}

	public CriAtomExPlayback Play(int cueId)
	{
		return default(CriAtomExPlayback);
	}

	private void PlayOnStart()
	{
	}

	private IEnumerator PlayAsync(string cueName)
	{
		return null;
	}

	public void Stop()
	{
	}

	public void Pause(bool sw)
	{
	}

	public bool IsPaused()
	{
		return false;
	}

	public void SetBusSendLevel(string busName, float level)
	{
	}

	[Obsolete]
	public void SetBusSendLevel(int busId, float level)
	{
	}

	public void SetBusSendLevelOffset(string busName, float levelOffset)
	{
	}

	[Obsolete]
	public void SetBusSendLevelOffset(int busId, float levelOffset)
	{
	}

	public void SetAisacControl(string controlName, float value)
	{
	}

	[Obsolete]
	public void SetAisac(string controlName, float value)
	{
	}

	public void SetAisacControl(uint controlId, float value)
	{
	}

	[Obsolete]
	public void SetAisac(uint controlId, float value)
	{
	}

	public void AttachToAnalyzer(CriAtomExOutputAnalyzer analyzer)
	{
	}

	public void DetachFromAnalyzer(CriAtomExOutputAnalyzer analyzer)
	{
	}
}
