using System.Collections;
using UnityEngine;

/// <summary>
/// Builds the 2D farm world at runtime and drives the endless game loop:
/// plant a tree -> watch it grow and bear apples -> harvest the apples ->
/// carry them to the warehouse -> repeat.
/// </summary>
public class GameManager : MonoBehaviour
{
    public Vector3 soilPos = new Vector3(-20f, 0f, 0f);
    public Vector3 warehousePos = new Vector3(24f, 0f, 0f);
    public Vector3 workerIdlePos = new Vector3(2f, -10f, 0f);
    Vector3 plantStand = new Vector3(-20f, 2.2f, 0f);

    Worker worker;
    Warehouse warehouse;
    Tree tree;
    GameObject appleTemplate;

    Vector3 warehouseDropPoint;
    float appleScale = 0.8f;

    int treesPlanted;
    int applesInWarehouse;
    int applesCarried;
    bool autoQuitAfterCycle;

    public static int CompletedCycles { get; private set; }

    string statusText = "Starting...";
    string stageText = "";

    void Start()
    {
        autoQuitAfterCycle = System.Environment.GetEnvironmentVariable("FARMMANAGER_AUTOQUIT") == "1";
        Application.targetFrameRate = 60;
        BuildWorld();

        if (worker == null || warehouse == null || appleTemplate == null)
        {
            Debug.LogError("FarmManager2D: failed to build world.");
            return;
        }

        Debug.Log("FarmManager2D: world built, starting game loop");
        StartCoroutine(GameLoop());
    }

    void BuildWorld()
    {
        NewSprite("Soil", ArtFactory.Soil(), soilPos, 0);

        GameObject w = NewSprite("OldWoodenWarehouse", ArtFactory.Warehouse(), warehousePos, 1);
        warehouse = w.AddComponent<Warehouse>();

        GameObject wo = NewSprite("FarmWorker", ArtFactory.Worker(), workerIdlePos, 5);
        worker = wo.AddComponent<Worker>();

        appleTemplate = NewSprite("Apple", ArtFactory.Apple(), Vector3.zero, 10);
        appleTemplate.transform.localScale = Vector3.one * appleScale;
        appleTemplate.SetActive(false);

        if (warehouse != null)
            warehouse.Init(appleTemplate);
        warehouseDropPoint = warehouse.GetFrontPoint();

        ScatterDecor();
    }

    GameObject NewSprite(string name, Sprite sprite, Vector3 pos, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return go;
    }

    void ScatterDecor()
    {
        PlaceTree("Tree_Large_Healthy", -40f, -30f, 0f);
        PlaceTree("Tree_Medium_Lush", -35f, 30f, 0f);
        PlaceTree("Tree_Large_Lush", 5f, -40f, 0f);
        PlaceTree("Tree_Medium_Healthy", 45f, -25f, 0f);
        PlaceTree("Tree_Small_Lush", -45f, 15f, 0f);
        PlaceTree("Tree_Large_Healthy", 40f, 35f, 0f);
        PlaceTree("Tree_Small_Healthy", -10f, 45f, 0f);
        PlaceTree("Tree_Medium_Lush", 15f, 45f, 0f);
    }

    void PlaceTree(string model, float x, float y, float z)
    {
        GameObject go = new GameObject(model);
        go.transform.position = new Vector3(x, y, z);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ArtFactory.Tree(model);
        sr.sortingOrder = 1;
    }

    IEnumerator GameLoop()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            treesPlanted++;
            statusText = "Planting a new tree...";
            stageText = "Worker: planting a sapling";

            yield return worker.GoTo(plantStand);
            yield return worker.PlantAnimation(1.6f);

            tree = new GameObject("Tree " + treesPlanted).AddComponent<Tree>();
            tree.transform.position = soilPos;
            tree.SetStage(Tree.Stage.SmallBarren);

            statusText = "The tree is growing...";
            yield return GrowTree();

            statusText = "Harvesting apples...";
            stageText = "Worker: harvesting apples";
            yield return worker.GoTo(plantStand);
            yield return HarvestApples();

            statusText = "Taking apples to the warehouse...";
            stageText = "Worker: storing apples";
            yield return worker.GoTo(warehouseDropPoint);
            yield return StoreApples();

            applesInWarehouse += applesCarried;
            applesCarried = 0;
            CompletedCycles++;
            Debug.Log("FarmManager2D: cycle " + treesPlanted + " complete, apples in warehouse = " + applesInWarehouse);

            if (autoQuitAfterCycle)
            {
                Debug.Log("FarmManager2D: AUTOQUIT after cycle " + treesPlanted);
                Application.Quit();
                yield break;
            }

            statusText = "Apples stored! Planting the next tree...";
            yield return new WaitForSeconds(1.4f);

            if (tree != null)
                Destroy(tree.gameObject);
        }
    }

    IEnumerator GrowTree()
    {
        Tree.Stage[] seq =
        {
            Tree.Stage.SmallHealthy, Tree.Stage.SmallLush,
            Tree.Stage.MediumHealthy, Tree.Stage.MediumLush,
            Tree.Stage.LargeHealthy, Tree.Stage.LargeLush
        };

        foreach (Tree.Stage s in seq)
        {
            tree.SetStage(s);
            stageText = "Tree: " + s;

            if (s == Tree.Stage.LargeLush)
            {
                statusText = "The tree is full of apples!";
                yield return tree.SpawnApples(8, appleTemplate);
            }

            yield return new WaitForSeconds(1.1f);
        }
    }

    IEnumerator HarvestApples()
    {
        while (tree.AppleCount > 0)
        {
            GameObject apple = tree.PopApple();
            if (apple == null)
                break;

            apple.transform.SetParent(null, true);
            applesCarried++;
            stageText = "Picked apple " + applesCarried;
            Vector3 hand = worker.transform.position;
            yield return MoveApple(apple, hand, 0.35f);
            Destroy(apple);
            yield return new WaitForSeconds(0.12f);
        }

        tree.SetStage(Tree.Stage.LargeBarren);
        yield return new WaitForSeconds(0.7f);
    }

    IEnumerator StoreApples()
    {
        int count = applesCarried;
        for (int i = 0; i < count; i++)
        {
            GameObject a = Instantiate(appleTemplate);
            a.transform.position = worker.transform.position;
            a.SetActive(true);

            yield return MoveApple(a, warehouseDropPoint, 0.3f);
            Destroy(a);

            if (warehouse != null)
                warehouse.AddApple();

            yield return new WaitForSeconds(0.08f);
        }
    }

    IEnumerator MoveApple(GameObject apple, Vector3 target, float dur)
    {
        Vector3 start = apple.transform.position;
        Vector2 dir = target - start;
        Vector2 perp = new Vector2(-dir.y, dir.x);
        float t = 0f;

        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur);
            Vector3 p = Vector3.Lerp(start, target, k);
            p += (Vector3)(perp.normalized) * Mathf.Sin(k * Mathf.PI) * 0.6f;
            apple.transform.position = p;
            apple.transform.localScale = Vector3.one * (appleScale * (1f + 0.4f * Mathf.Sin(k * Mathf.PI)));
            yield return null;
        }

        apple.transform.position = target;
        apple.transform.localScale = Vector3.one * appleScale;
    }

    void OnGUI()
    {
        GUIStyle big = new GUIStyle(GUI.skin.label);
        big.fontSize = 24;
        big.normal.textColor = Color.white;

        GUIStyle small = new GUIStyle(GUI.skin.label);
        small.fontSize = 16;
        small.normal.textColor = new Color(0.95f, 0.95f, 0.55f);

        GUI.Label(new Rect(20, 20, 700, 40), "Farm Manager 2027 2D", big);
        GUI.Label(new Rect(20, 62, 800, 30), statusText, small);
        GUI.Label(new Rect(20, 92, 800, 30), stageText, small);
        GUI.Label(new Rect(20, 122, 800, 30),
            "Trees planted: " + treesPlanted + "    Apples in warehouse: " + applesInWarehouse, small);
    }
}
