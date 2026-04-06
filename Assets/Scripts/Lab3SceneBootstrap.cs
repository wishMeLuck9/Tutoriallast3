using UnityEngine;
using UnityEngine.SceneManagement;

public static class Lab3SceneBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildIfNeeded()
    {
        BuildForSceneIfNeeded(SceneManager.GetActiveScene());
    }

    public static bool BuildForSceneIfNeeded(Scene scene)
    {
        if (!scene.IsValid() || scene.name != "SampleScene")
        {
            return false;
        }

        if (GameObject.FindWithTag("Player") != null)
        {
            return false;
        }

        GameObject hierarchyRoot = new GameObject("Lab3_Hierarchy");

        GameObject environment = new GameObject("Environment");
        environment.transform.SetParent(hierarchyRoot.transform);

        GameObject gameplay = new GameObject("Gameplay");
        gameplay.transform.SetParent(hierarchyRoot.transform);

        CreateGround(environment.transform);
        CreateWalls(environment.transform);
        CreatePlayer(gameplay.transform);
        AlignMainCamera();

        return true;
    }

    private static void CreateGround(Transform parent)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.tag = "Ground";
        ground.transform.SetParent(parent);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(1.2f, 1f, 1.2f);
    }

    private static void CreateWalls(Transform parent)
    {
        CreateWall("Wall_North", new Vector3(0f, 1f, 10f), new Vector3(20f, 2f, 1f), parent);
        CreateWall("Wall_South", new Vector3(0f, 1f, -10f), new Vector3(20f, 2f, 1f), parent);
        CreateWall("Wall_East", new Vector3(10f, 1f, 0f), new Vector3(1f, 2f, 20f), parent);
        CreateWall("Wall_West", new Vector3(-10f, 1f, 0f), new Vector3(1f, 2f, 20f), parent);
    }

    private static void CreateWall(string name, Vector3 position, Vector3 scale, Transform parent)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent);
        wall.transform.position = position;
        wall.transform.localScale = scale;
    }

    private static void CreatePlayer(Transform parent)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.SetParent(parent);
        player.transform.position = new Vector3(0f, 1f, 0f);

        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 2f;
        rb.angularDamping = 2f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        player.AddComponent<PlayerController>();
    }

    private static void AlignMainCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        mainCamera.transform.position = new Vector3(0f, 12f, -14f);
        mainCamera.transform.rotation = Quaternion.Euler(32f, 0f, 0f);
    }
}
