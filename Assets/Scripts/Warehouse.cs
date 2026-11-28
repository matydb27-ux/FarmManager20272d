using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The old wooden warehouse. Stores harvested apples and grows a visible pile
/// just inside its doorway.
/// </summary>
public class Warehouse : MonoBehaviour
{
    public int StoredApples { get; private set; }

    GameObject appleTemplate;
    readonly List<GameObject> pile = new List<GameObject>();

    public void Init(GameObject appleTemplate)
    {
        this.appleTemplate = appleTemplate;
    }

    /// <summary>World point just in front of the door (left side, facing the soil).</summary>
    public Vector3 GetFrontPoint()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float halfW = sr != null ? sr.bounds.extents.x : 4.6f;
        return transform.position + Vector3.left * (halfW + 0.5f);
    }

    public void AddApple()
    {
        StoredApples++;
        if (appleTemplate == null)
            return;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float halfW = sr != null ? sr.bounds.extents.x : 4.6f;
        Vector3 p = transform.position + Vector3.left * (halfW - 0.9f);
        p += new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.9f, 0.9f), 0f);

        GameObject a = Instantiate(appleTemplate, p, Quaternion.identity, transform);
        a.SetActive(true);
        pile.Add(a);
    }
}
