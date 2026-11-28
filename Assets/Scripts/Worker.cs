using System.Collections;
using UnityEngine;

/// <summary>
/// Simple procedural 2D farm worker: walks between points, faces its travel
/// direction, and plays a little "planting" hop.
/// </summary>
public class Worker : MonoBehaviour
{
    public float moveSpeed = 3.5f;
    float baseScale = 1f;

    void Awake()
    {
        baseScale = transform.localScale.x;
    }

    public void Face(Vector3 dir)
    {
        if (dir.sqrMagnitude > 0.0001f)
        {
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, 0f, ang), 0.2f);
        }
    }

    public IEnumerator GoTo(Vector3 target)
    {
        Vector3 start = transform.position;
        target.z = start.z;
        float dist = Vector3.Distance(start, target);
        float dur = Mathf.Max(0.25f, dist / moveSpeed);
        float t = 0f;

        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur);
            Vector3 pos = Vector3.Lerp(start, target, k);
            float pulse = 1f + Mathf.Sin(t * 6f) * 0.04f * Mathf.Sin(Mathf.PI * k);
            transform.position = pos;
            transform.localScale = Vector3.one * (baseScale * pulse);
            Face(target - start);
            yield return null;
        }

        transform.position = target;
        transform.localScale = Vector3.one * baseScale;
    }

    public IEnumerator PlantAnimation(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float pulse = 1f + Mathf.Abs(Mathf.Sin(t * 8f)) * 0.12f * (1f - 0.4f * (t / seconds));
            transform.localScale = Vector3.one * (baseScale * pulse);
            yield return null;
        }
        transform.localScale = Vector3.one * baseScale;
    }
}
