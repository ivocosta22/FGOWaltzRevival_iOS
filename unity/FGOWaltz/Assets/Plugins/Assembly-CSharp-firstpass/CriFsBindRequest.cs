public class CriFsBindRequest : CriFsRequest
{
	public enum BindType
	{
		Cpk = 0,
		Directory = 1,
		File = 2
	}

	public string path { get; private set; }

	public uint bindId { get; private set; }

	public CriFsBindRequest(BindType type, CriFsBinder targetBinder, CriFsBinder srcBinder, string path)
	{
	}

	public override void Stop()
	{
	}

	public override void Update()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
