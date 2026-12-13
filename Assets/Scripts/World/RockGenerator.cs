
using UnityEngine;

public class RockGenerator : MonoBehaviour
{
    public int rockCount = 65;
    public float islandRadius = 85f;
    public int seed = 1772;

    private void Start()
    {
        Random.InitState(seed);
        GenerateRocks();
    }

    private void GenerateRocks()
    {
        for (int i = 0; i < rockCount; i++)
        {
            Vector2 point = Random.insideUnitCircle * islandRadius;

            if (point.magnitude < 15f)
                continue;

            CreateRock(new Vector3(point.x, 0, point.y));
        }
    }

    private void CreateRock(Vector3 position)
    {
        GameObject rock = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        rock.name = "Stone Resource";
        rock.transform.SetParent(transform);
        rock.transform.position = position + Vector3.up * 0.6f;

        rock.transform.localScale = new Vector3(
            Random.Range(1f, 2f),
            Random.Range(0.7f, 1.3f),
            Random.Range(0.8f, 1.5f)
        );

        rock.transform.rotation = Random.rotation;

        Renderer renderer = rock.GetComponent<Renderer>();

        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Lit")
        );

        material.color = new Color(0.38f, 0.39f, 0.42f);
        renderer.sharedMaterial = material;
    }
}
