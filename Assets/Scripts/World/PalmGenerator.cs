using UnityEngine;

public class PalmGenerator : MonoBehaviour
{
    public int palmCount = 100;
    public float islandRadius = 85f;
    public int seed = 1771;

    private void Start()
    {
        Random.InitState(seed);
        GeneratePalms();
    }

    private void GeneratePalms()
    {
        for (int i = 0; i < palmCount; i++)
        {
            Vector2 point = Random.insideUnitCircle * islandRadius;

            float distance = point.magnitude;

            if (distance < 20f || distance > islandRadius)
                continue;

            CreatePalm(
                new Vector3(point.x, 0, point.y)
            );
        }
    }

    private void CreatePalm(Vector3 position)
    {
        GameObject palm = new GameObject("Palm");
        palm.transform.SetParent(transform);
        palm.transform.position = position;

        GameObject trunk = GameObject.CreatePrimitive(
            PrimitiveType.Cylinder
        );

        trunk.name = "Palm Trunk";
        trunk.transform.SetParent(palm.transform);
        trunk.transform.localPosition = new Vector3(0, 3, 0);
        trunk.transform.localScale = new Vector3(0.35f, 3f, 0.35f);

        SetColor(trunk, new Color(0.38f, 0.22f, 0.1f));

        for (int i = 0; i < 7; i++)
        {
            float angle = i * Mathf.PI * 2f / 7f;

            GameObject leaf = GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

            leaf.name = "Palm Leaf";
            leaf.transform.SetParent(palm.transform);

            leaf.transform.localPosition = new Vector3(
                Mathf.Cos(angle) * 1.6f,
                5.8f,
                Mathf.Sin(angle) * 1.6f
            );

            leaf.transform.localRotation = Quaternion.Euler(
                0,
                -angle * Mathf.Rad2Deg,
                -25
            );

            leaf.transform.localScale = new Vector3(0.45f, 0.12f, 2.8f);

            SetColor(leaf, new Color(0.15f, 0.45f, 0.12f));
        }
    }

    private void SetColor(GameObject obj, Color color)
    {
        Renderer renderer = obj.GetComponent<Renderer>();

        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Lit")
        );

        material.color = color;
        renderer.sharedMaterial = material;
    }
}
