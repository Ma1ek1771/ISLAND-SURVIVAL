using UnityEngine;

public class OceanGenerator : MonoBehaviour
{
    [Header("Ocean Settings")]
    public float oceanSize = 1000f;
    public float oceanHeight = -2f;
    public Color oceanColor = new Color(0.02f, 0.35f, 0.55f);

    private void Start()
    {
        CreateOcean();
    }

    private void CreateOcean()
    {
        GameObject ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ocean.name = "Island Ocean";

        ocean.transform.SetParent(transform);
        ocean.transform.position = new Vector3(0, oceanHeight, 0);
        ocean.transform.localScale = Vector3.one * (oceanSize / 10f);

        Renderer oceanRenderer = ocean.GetComponent<Renderer>();

        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Lit")
        );

        material.color = oceanColor;
        material.SetFloat("_Smoothness", 0.85f);

        oceanRenderer.sharedMaterial = material;

        Destroy(ocean.GetComponent<Collider>());
    }
}
