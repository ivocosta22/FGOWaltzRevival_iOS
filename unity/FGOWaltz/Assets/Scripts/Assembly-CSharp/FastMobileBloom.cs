using UnityEngine;

[ExecuteInEditMode]
public class FastMobileBloom : MonoBehaviour
{
	public float threshold;

	public float intensity;

	public float blurSize;

	public int blurIterations;

	public Material fastBloomMaterial;

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
	}
}
