using UnityEngine;

public class IslandGenerator : MonoBehaviour
{
    [Header("Island Settings")]
    public int resolution = 150;
    public float islandRadius = 100f;
    public float height = 18f;

    [Header("Colors")]
    public Color beachColor = new Color(0.85f, 0.72f, 0.48f);
    public Color grassColor = new Color(0.25f, 0.48f, 0.20f);

    private void Start()
    {
        GenerateIsland();
    }

    private float GetHeight(float x, float z)
    {
        float distance = new Vector2(x, z).magnitude;
        float edge = Mathf.Clamp01(1f - distance / islandRadius);

        float hills =
            Mathf.PerlinNoise(x * 0.025f + 10, z * 0.025f + 10) * 5f +
            Mathf.PerlinNoise(x * 0.06f, z * 0.06f) * 3f;

        return edge * (height + hills);
    }

    private void GenerateIsland()
    {
        GameObject island = new GameObject("Generated Island");
        island.transform.SetParent(transform);

        Mesh mesh = new Mesh();
        mesh.indexFormat =
            UnityEngine.Rendering.IndexFormat.UInt32;

        int side = resolution + 1;

        Vector3[] vertices = new Vector3[side * side];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[resolution * resolution * 6];
        Color[] colors = new Color[vertices.Length];

        for (int z = 0; z < side; z++)
        {
            for (int x = 0; x < side; x++)
            {
                float px = ((float)x / resolution * 2f - 1f)
                           * islandRadius;

                float pz = ((float)z / resolution * 2f - 1f)
                           * islandRadius;

                float distance = new Vector2(px, pz).magnitude;
                float h = distance > islandRadius
                    ? -3f
                    : GetHeight(px, pz);

                int index = z * side + x;

                vertices[index] = new Vector3(px, h, pz);
                uvs[index] = new Vector2(
                    (float)x / resolution,
                    (float)z / resolution
                );

                colors[index] = distance > islandRadius * 0.72f
                    ? beachColor
                    : grassColor;
            }
        }

        int t = 0;

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int a = z * side + x;
                int b = a + 1;
                int c = a + side;
                int d = c + 1;

                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = b;

                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.colors = colors;
        mesh.RecalculateNormals();

        MeshFilter filter = island.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;

        MeshRenderer renderer =
            island.AddComponent<MeshRenderer>();

        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Lit")
        );

        material.color = Color.white;
        renderer.sharedMaterial = material;

        MeshCollider collider =
            island.AddComponent<MeshCollider>();

        collider.sharedMesh = mesh;
    }
}
