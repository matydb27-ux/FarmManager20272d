using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A growable 2D tree. Each growth stage swaps in a different 2D sprite
/// (small/medium/large x barren/healthy/lush). Apples are spawned across the
/// canopy and later harvested.
/// </summary>
public class Tree : MonoBehaviour
{
    public enum Stage
    {
        SmallBarren, SmallHealthy, SmallLush,
        MediumHealthy, MediumLush,
        LargeHealthy, LargeLush, LargeBarren
    }

    static readonly string[] SpriteKeys =
    {
        "Tree_Small_Barren", "Tree_Small_Healthy", "Tree_Small_Lush",
        "Tree_Medium_Healthy", "Tree_Medium_Lush",
        "Tree_Large_Healthy", "Tree_Large_Lush", "Tree_Large_Barren"
    };

    Stage stage = Stage.SmallBarren;
    GameObject model;
    readonly List<GameObject> apples = new List<GameObject>();

    public float CrownRadius { get; private set; }
    public int AppleCount { get { return apples.Count; } }

    public void SetStage(Stage s)
    {
        stage = s;
        if (model != null)
            Destroy(model);

        model = new GameObject(SpriteKeys[(int)s]);
        model.transform.SetParent(transform, false);
        model.transform.localPosition = Vector3.zero;

        SpriteRenderer sr = model.AddComponent<SpriteRenderer>();
        sr.sprite = ArtFactory.Tree(SpriteKeys[(int)s]);
        sr.sortingOrder = 1;

        CrownRadius = sr.bounds.extents.x;
    }

    public IEnumerator SpawnApples(int count, GameObject appleTemplate)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject a = Instantiate(appleTemplate, transform);
            a.transform.localPosition = RandomCrownPoint();
            a.SetActive(true);
            apples.Add(a);
            yield return null;
        }
    }

    Vector3 RandomCrownPoint()
    {
        float ang = Random.Range(0f, Mathf.PI * 2f);
        float r = Random.Range(CrownRadius * 0.2f, CrownRadius * 0.85f);
        return new Vector3(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, 0f);
    }

    public GameObject PopApple()
    {
        if (apples.Count == 0)
            return null;
        GameObject a = apples[apples.Count - 1];
        apples.RemoveAt(apples.Count - 1);
        return a;
    }
}
