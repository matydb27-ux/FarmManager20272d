using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SceneBuilder2D
{
    [MenuItem("Farm Manager 2D/Build Scene")]
    public static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        Camera cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = ArtFactory.GroundGreen;
        cam.orthographic = true;
        cam.orthographicSize = 34f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 200f;
        camGO.transform.position = new Vector3(2f, 0f, -10f);
        camGO.transform.rotation = Quaternion.identity;
        camGO.AddComponent<AudioListener>();
        camGO.AddComponent<CameraController2D>();

        GameObject gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        string dir = Path.Combine(Application.dataPath, "Scenes");
        Directory.CreateDirectory(dir);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        AssetDatabase.SaveAssets();
        Debug.Log("FarmManager2D: scene built at Assets/Scenes/Main.unity");
    }

    [MenuItem("Farm Manager 2D/Verify Sprites")]
    public static void Verify()
    {
        string[] keys =
        {
            "Soil", "Apple", "FarmWorker", "OldWoodenWarehouse",
            "Tree_Small_Barren", "Tree_Small_Healthy", "Tree_Small_Lush",
            "Tree_Medium_Healthy", "Tree_Medium_Lush",
            "Tree_Large_Healthy", "Tree_Large_Lush", "Tree_Large_Barren"
        };
        int missing = 0;
        foreach (string k in keys)
        {
            Sprite s = ArtFactory.GetSprite(k);
            if (s == null)
            {
                Debug.LogError("MISSING SPRITE " + k);
                missing++;
            }
            else
            {
                Debug.Log("OK sprite " + k + " size=" + s.rect.width + "x" + s.rect.height);
            }
        }
        Debug.Log("VERIFY_SPRITES missing=" + missing + (missing == 0 ? " -> PASS" : " -> FAIL"));
        if (missing != 0) EditorApplication.Exit(1);
    }

    [MenuItem("Farm Manager 2D/Smoke Test")]
    public static void SmokeTest()
    {
        BuildScene();
        startTime = Time.realtimeSinceStartup;

        // Disable domain reload so our editor callbacks survive entering play mode.
        oldPlayModeOptionsEnabled = EditorSettings.enterPlayModeOptionsEnabled;
        oldPlayModeOptions = EditorSettings.enterPlayModeOptions;
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;

        EditorApplication.playModeStateChanged += OnSmokePlayMode;
        EditorApplication.EnterPlaymode();
    }

    static float startTime;
    static bool oldPlayModeOptionsEnabled;
    static EnterPlayModeOptions oldPlayModeOptions;

    static void OnSmokePlayMode(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.EnteredPlayMode) return;
        EditorApplication.playModeStateChanged -= OnSmokePlayMode;
        startTime = Time.realtimeSinceStartup;
        EditorApplication.update += OnSmokeUpdate;
    }

    static void OnSmokeUpdate()
    {
        if (GameManager.CompletedCycles >= 1)
        {
            EditorApplication.update -= OnSmokeUpdate;
            Debug.Log("SMOKE_TEST PASS: completed " + GameManager.CompletedCycles + " cycle(s)");
            FinishSmoke(0);
        }
        else if (Time.realtimeSinceStartup - startTime > 120f)
        {
            EditorApplication.update -= OnSmokeUpdate;
            Debug.LogError("SMOKE_TEST FAIL: timed out after 120s");
            FinishSmoke(1);
        }
    }

    static void FinishSmoke(int code)
    {
        EditorSettings.enterPlayModeOptions = oldPlayModeOptions;
        EditorSettings.enterPlayModeOptionsEnabled = oldPlayModeOptionsEnabled;
        EditorApplication.isPlaying = false;
        EditorApplication.Exit(code);
    }
}
