using UnityEngine;
using UnityEngine.UI;

public class CriManaMovieControllerForUI : CriManaMovieMaterial
{
	public Graphic target;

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
