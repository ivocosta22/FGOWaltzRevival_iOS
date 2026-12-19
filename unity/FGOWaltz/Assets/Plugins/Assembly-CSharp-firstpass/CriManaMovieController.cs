using UnityEngine;

public class CriManaMovieController : CriManaMovieMaterial
{
	public Renderer target;

	public bool useOriginalMaterial;

	private Material originalMaterial;

	protected override void Start()
	{
	}

	public override void CriInternalUpdate()
	{
	}

	protected override void OnDestroy()
	{
	}

	protected override void OnMaterialAvailableChanged()
	{
	}
}
