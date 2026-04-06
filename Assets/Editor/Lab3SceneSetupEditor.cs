#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class Lab3SceneSetupEditor
{
    private const string BackupFolderRelative = "Backups";

    static Lab3SceneSetupEditor()
    {
        EditorApplication.delayCall += AutoSetupIfNeeded;
    }

    [MenuItem("Tools/Lab 3/Setup Sample Scene Objects")]
    private static void SetupSampleSceneObjects()
    {
        SetupAndReport();
    }

    [MenuItem("Tools/Lab 3/Setup + Save Scene")]
    private static void SetupAndSaveScene()
    {
        bool created = SetupAndReport();
        if (created)
        {
            EditorSceneManager.SaveOpenScenes();
        }
    }

    [MenuItem("Tools/Lab 3/Export Backup Package")]
    private static void ExportBackupPackage()
    {
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string backupFolder = Path.Combine(projectRoot, BackupFolderRelative);
        Directory.CreateDirectory(backupFolder);

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string packagePath = Path.Combine(backupFolder, $"Tutoriallast3_Lab3_{timestamp}.unitypackage");

        AssetDatabase.ExportPackage("Assets", packagePath, ExportPackageOptions.Recurse | ExportPackageOptions.IncludeDependencies);
        Debug.Log($"Lab 3 backup exported: {packagePath}");
    }

    private static void AutoSetupIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.name != "SampleScene")
        {
            return;
        }

        if (GameObject.FindWithTag("Player") != null)
        {
            return;
        }

        SetupAndReport();
    }

    private static bool SetupAndReport()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        bool created = Lab3SceneBootstrap.BuildForSceneIfNeeded(activeScene);

        if (created)
        {
            EditorSceneManager.MarkSceneDirty(activeScene);
            Debug.Log("Lab 3 setup created: Player, Ground and boundary walls.");
            return true;
        }

        Debug.Log("Lab 3 setup skipped: scene is not SampleScene or Player already exists.");
        return false;
    }
}
#endif
