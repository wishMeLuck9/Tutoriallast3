using System;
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

        bool changed = false;

        GameObject hierarchyRoot = FindOrCreateObject("Lab3_Hierarchy", null, ref changed);
        GameObject environment = FindOrCreateObject("Environment", hierarchyRoot.transform, ref changed);
        GameObject gameplay = FindOrCreateObject("Gameplay", hierarchyRoot.transform, ref changed);

        changed |= EnsureGround(environment.transform);
        changed |= EnsureWalls(environment.transform);
        changed |= EnsurePlayer(gameplay.transform);
        changed |= AlignMainCamera();

        return changed;
    }

    private static GameObject FindOrCreateObject(string objectName, Transform parent, ref bool changed)
    {
        GameObject found = GameObject.Find(objectName);
        if (found != null)
        {
            if (parent != null && found.transform.parent != parent)
            {
                found.transform.SetParent(parent);
                changed = true;
            }

            return found;
        }

        GameObject created = new GameObject(objectName);
        if (parent != null)
        {
            created.transform.SetParent(parent);
        }

        changed = true;
        return created;
    }

    private static bool EnsureGround(Transform parent)
    {
        GameObject ground = GameObject.Find("Ground");
        bool changed = false;

        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            changed = true;
        }

        if (ground.transform.parent != parent)
        {
            ground.transform.SetParent(parent);
            changed = true;
        }

        if (ground.tag != "Ground")
        {
            ground.tag = "Ground";
            changed = true;
        }

        if (ground.transform.position != Vector3.zero)
        {
            ground.transform.position = Vector3.zero;
            changed = true;
        }

        Collider groundCollider = ground.GetComponent<Collider>();
        if (groundCollider != null && groundCollider.isTrigger)
        {
            groundCollider.isTrigger = false;
            changed = true;
        }

        Vector3 targetScale = new Vector3(1.2f, 1f, 1.2f);
        if (ground.transform.localScale != targetScale)
        {
            ground.transform.localScale = targetScale;
            changed = true;
        }

        return changed;
    }

    private static bool EnsureWalls(Transform parent)
    {
        bool hasExistingBoundaries = HasBoundaryObjects();
        bool changed = false;

        if (!hasExistingBoundaries)
        {
            changed |= EnsureWall("Wall_North", new Vector3(0f, 1f, 10f), new Vector3(20f, 2f, 1f), parent);
            changed |= EnsureWall("Wall_South", new Vector3(0f, 1f, -10f), new Vector3(20f, 2f, 1f), parent);
            changed |= EnsureWall("Wall_East", new Vector3(10f, 1f, 0f), new Vector3(1f, 2f, 20f), parent);
            changed |= EnsureWall("Wall_West", new Vector3(-10f, 1f, 0f), new Vector3(1f, 2f, 20f), parent);
        }

        return changed;
    }

    private static bool EnsureWall(string name, Vector3 position, Vector3 scale, Transform parent)
    {
        GameObject wall = GameObject.Find(name);
        bool changed = false;

        if (wall == null)
        {
            wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            changed = true;
        }

        if (wall.transform.parent != parent)
        {
            wall.transform.SetParent(parent);
            changed = true;
        }

        if (wall.transform.position != position)
        {
            wall.transform.position = position;
            changed = true;
        }

        if (wall.transform.localScale != scale)
        {
            wall.transform.localScale = scale;
            changed = true;
        }

        return changed;
    }

    private static bool EnsurePlayer(Transform parent)
    {
        GameObject player = FindExistingPlayer();
        bool changed = false;

        if (player == null)
        {
            player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            changed = true;
        }

        if (player.tag != "Player")
        {
            player.tag = "Player";
            changed = true;
        }

        if (player.transform.parent != parent)
        {
            player.transform.SetParent(parent);
            changed = true;
        }

        Vector3 spawnPosition = new Vector3(0f, 1f, 0f);
        if (player.transform.position.y < 0.2f)
        {
            player.transform.position = spawnPosition;
            changed = true;
        }

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = player.AddComponent<Rigidbody>();
            changed = true;
        }

        if (Math.Abs(rb.mass - 1f) > 0.001f)
        {
            rb.mass = 1f;
            changed = true;
        }

        if (Math.Abs(rb.linearDamping - 2f) > 0.001f)
        {
            rb.linearDamping = 2f;
            changed = true;
        }

        if (Math.Abs(rb.angularDamping - 2f) > 0.001f)
        {
            rb.angularDamping = 2f;
            changed = true;
        }

        RigidbodyConstraints expectedConstraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        if (rb.constraints != expectedConstraints)
        {
            rb.constraints = expectedConstraints;
            changed = true;
        }

        if (player.GetComponent<PlayerController>() == null)
        {
            player.AddComponent<PlayerController>();
            changed = true;
        }

        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            changed |= playerController.ApplyTopDownDefaults();
        }

        return changed;
    }

    private static bool AlignMainCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return false;
        }

        bool changed = false;
        Vector3 targetPosition = new Vector3(0f, 12f, -14f);
        Quaternion targetRotation = Quaternion.Euler(32f, 0f, 0f);

        if (Vector3.Distance(mainCamera.transform.position, targetPosition) > 0.01f)
        {
            mainCamera.transform.position = targetPosition;
            changed = true;
        }

        if (Quaternion.Angle(mainCamera.transform.rotation, targetRotation) > 0.1f)
        {
            mainCamera.transform.rotation = targetRotation;
            changed = true;
        }

        return changed;
    }

    private static bool HasBoundaryObjects()
    {
        Transform[] transforms = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);
        foreach (Transform transform in transforms)
        {
            if (transform == null)
            {
                continue;
            }

            string objectName = transform.name;
            if (objectName.IndexOf("Boundary", StringComparison.OrdinalIgnoreCase) >= 0 ||
                objectName.IndexOf("Wall", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static GameObject FindExistingPlayer()
    {
        GameObject taggedPlayer = GameObject.FindWithTag("Player");
        if (taggedPlayer != null)
        {
            return taggedPlayer;
        }

        GameObject namedPlayer = GameObject.Find("Player");
        if (namedPlayer != null)
        {
            return namedPlayer;
        }

        Transform[] transforms = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);
        foreach (Transform transform in transforms)
        {
            if (transform == null)
            {
                continue;
            }

            if (transform.name.IndexOf("player", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return transform.gameObject;
            }
        }

        return null;
    }
}
