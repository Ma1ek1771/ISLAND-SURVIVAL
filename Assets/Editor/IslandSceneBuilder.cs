
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

public static class IslandSceneBuilder
{
    [MenuItem("Island Survival/Build Island Scene")]
    public static void BuildIslandScene()
    {
        string sceneFolder = "Assets/Scenes";
        string materialFolder = "Assets/Materials";

        Directory.CreateDirectory(sceneFolder);
        Directory.CreateDirectory(materialFolder);

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        // Создаём материалы
        Material sand = CreateMaterial(
            "Sand",
            new Color(0.82f, 0.72f, 0.48f)
        );

        Material water = CreateMaterial(
            "Ocean",
            new Color(0.05f, 0.35f, 0.65f)
        );

        // Создаём пляж
        GameObject beach = GameObject.CreatePrimitive(
            PrimitiveType.Plane
        );

        beach.name = "Beach";
        beach.transform.localScale = new Vector3(10, 1, 10);
        beach.GetComponent<Renderer>().sharedMaterial = sand;

        // Создаём океан
        GameObject ocean = GameObject.CreatePrimitive(
            PrimitiveType.Plane
        );

        ocean.name = "Ocean";
        ocean.transform.position = new Vector3(0, -1, 0);
        ocean.transform.localScale = new Vector3(100, 1, 100);
        ocean.GetComponent<Renderer>().sharedMaterial = water;

        // Создаём игрока
        GameObject player = GameObject.CreatePrimitive(
            PrimitiveType.Capsule
        );

        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 2, 0);

        CapsuleCollider oldCollider =
            player.GetComponent<CapsuleCollider>();

        Object.DestroyImmediate(oldCollider);

        player.AddComponent<CharacterController>();

        // Создаём камеру
        GameObject cameraObject = new GameObject("PlayerCamera");

        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition =
            new Vector3(0, 0.6f, 0);

        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        // Создаём освещение
        GameObject sun = new GameObject("Sun");

        Light sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.2f;

        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        // Создаём точку появления
        GameObject spawn = new GameObject("PlayerSpawn");
        spawn.transform.position = new Vector3(0, 1, 0);

        // Сохраняем сцену
        string scenePath = sceneFolder + "/Island.unity";

        EditorSceneManager.SaveScene(scene, scenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("ISLAND SURVIVAL: Island scene created!");
    }

    private static Material CreateMaterial(
        string materialName,
        Color color)
    {
        string path = "Assets/Materials/" + materialName + ".mat";

        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
                shader = Shader.Find("Standard");

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;

        return material;
    }
}
