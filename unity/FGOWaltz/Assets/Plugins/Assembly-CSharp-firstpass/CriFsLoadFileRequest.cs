public class CriFsLoadFileRequest : CriFsRequest
{
	private enum Phase
	{
		Stop = 0,
		Bind = 1,
		Load = 2,
		Done = 3,
		Error = 4
	}

	private Phase phase;

	private CriFsBinder refBinder;

	private CriFsBinder newBinder;

	private uint bindId;

	private CriFsLoader loader;

	private int readUnitSize;

	private long fileSize;

	public string path { get; private set; }

	public byte[] bytes { get; private set; }

	public CriFsLoadFileRequest(CriFsBinder srcBinder, string path, DoneDelegate doneDelegate, int readUnitSize)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Stop()
	{
	}

	public override void Update()
	{
	}

	private void UpdateBinder()
	{
	}

	private void UpdateLoader()
	{
	}

	private void OnError()
	{
	}
}
