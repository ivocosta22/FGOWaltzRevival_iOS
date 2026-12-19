using System.Collections;
using UnityEngine;

public class CriFsRequest : CriDisposable
{
	public delegate void DoneDelegate(CriFsRequest request);

	public DoneDelegate doneDelegate { get; protected set; }

	public bool isDone { get; private set; }

	public string error { get; protected set; }

	public bool isDisposed { get; protected set; }

	public override void Dispose()
	{
	}

	public virtual void Stop()
	{
	}

	public YieldInstruction WaitForDone(MonoBehaviour mb)
	{
		return null;
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual void Update()
	{
	}

	protected void Done()
	{
	}

	private IEnumerator CheckDone()
	{
		return null;
	}

	~CriFsRequest()
	{
	}
}
