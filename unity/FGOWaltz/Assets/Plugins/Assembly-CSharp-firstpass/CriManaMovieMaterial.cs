using CriMana;
using UnityEngine;

public class CriManaMovieMaterial : CriMonoBehaviour
{
	public enum MaxFrameDrop
	{
		Disabled = 0,
		One = 1,
		Two = 2,
		Three = 3,
		Four = 4,
		Five = 5,
		Six = 6,
		Seven = 7,
		Eight = 8,
		Nine = 9,
		Ten = 10,
		Infinite = -1
	}

	public enum RenderMode
	{
		Always = 0,
		OnVisibility = 1,
		Never = 2
	}

	public bool playOnStart;

	public RenderMode renderMode;

	[SerializeField]
	private Material _material;

	[SerializeField]
	private string _moviePath;

	[SerializeField]
	private bool _loop;

	[SerializeField]
	private MaxFrameDrop _maxFrameDrop;

	[SerializeField]
	private bool _additiveMode;

	[SerializeField]
	private bool _advancedAudio;

	[SerializeField]
	private bool _ambisonics;

	[SerializeField]
	private bool _applyTargetAlpha;

	private bool materialOwn;

	private bool isMonoBehaviourStartCalled;

	private GameObject ambisonicSource;

	private bool unpauseOnApplicationUnpause;

	private CriManaMoviePlayerHolder playerHolder;

	public string moviePath
	{
		get
		{
			return null;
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

	public MaxFrameDrop maxFrameDrop
	{
		get
		{
			return MaxFrameDrop.Disabled;
		}
		set
		{
		}
	}

	public bool advancedAudio
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ambisonics
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool additiveMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool applyTargetAlpha
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool isMaterialAvailable { get; private set; }

	public Player player { get; private set; }

	public Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected bool HaveRendererOwner { get; private set; }

	public void Play()
	{
	}

	public void Stop()
	{
	}

	public void Pause(bool sw)
	{
	}

	protected virtual void OnMaterialAvailableChanged()
	{
	}

	protected virtual void OnMaterialUpdated()
	{
	}

	public void PlayerManualInitialize()
	{
	}

	public void PlayerManualFinalize()
	{
	}

	public void PlayerManualSetup()
	{
	}

	public void PlayerManualUpdate()
	{
	}

	protected override void Awake()
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected override void OnDestroy()
	{
	}

	protected virtual void Start()
	{
	}

	public override void CriInternalUpdate()
	{
	}

	public virtual void RenderMovie()
	{
	}

	public override void CriInternalLateUpdate()
	{
	}

	protected virtual void OnWillRenderObject()
	{
	}

	private void OnApplicationPause(bool appPause)
	{
	}

	private void ProcessApplicationPause(bool appPause)
	{
	}

	protected virtual void OnDrawGizmos()
	{
	}

	private void CreateMaterial()
	{
	}
}
