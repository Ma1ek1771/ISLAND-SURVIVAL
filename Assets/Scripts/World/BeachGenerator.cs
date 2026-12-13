
using UnityEngine;

public class BeachGenerator : MonoBehaviour
{
    [Header("Beach Settings")]
    public int beachWidth = 100;
    public int beachLength = 100;
    public float sandHeight = 0f;

    [Header("Appearance")]
    public Material sandMaterial;

    private void Start()
    {
        GenerateBeach();
    }

    private void GenerateBeach()
    {
        GameObject beach = GameObject.CreatePrimitive(
            PrimitiveType.Plane
        );

        beach.name = "Generated Beach";
        beach.transform.position =
            new Vector3(0, sandHeight, 0);

        beach.transform.localScale = new Vector3(
            beachWidth / 10f,
            1f,
            beachLength / 10f
        );

        if (sandMaterial != null)
        {
            beach.GetComponent<Renderer>().material =
                sandMaterial;
        }
    }
}
