using UnityEngine;

/// <summary>
/// Basic 2D camera controls for the farm scene.
///   WASD / arrows          - pan the view
///   Right / middle mouse drag - pan the view
///   Mouse wheel            - zoom in / out
///   Q / E                  - zoom out / in
/// </summary>
public class CameraController2D : MonoBehaviour
{
    public float panSpeed = 20f;
    public float zoomSpeed = 18f;
    public float minSize = 5f;
    public float maxSize = 120f;

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        Vector3 move = Vector3.zero;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        if (Mathf.Abs(h) > 0.0001f || Mathf.Abs(v) > 0.0001f)
            move += new Vector3(h, v, 0f);

        if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
            move += new Vector3(-Input.GetAxis("Mouse X"), -Input.GetAxis("Mouse Y"), 0f);

        if (move.sqrMagnitude > 0.0001f)
            transform.position += move * panSpeed * Time.deltaTime;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (!Mathf.Approximately(scroll, 0f))
            SetSize(cam.orthographicSize - scroll * zoomSpeed);

        if (Input.GetKey(KeyCode.Q)) SetSize(cam.orthographicSize + zoomSpeed * Time.deltaTime);
        if (Input.GetKey(KeyCode.E)) SetSize(cam.orthographicSize - zoomSpeed * Time.deltaTime);
    }

    void SetSize(float size)
    {
        cam.orthographicSize = Mathf.Clamp(size, minSize, maxSize);
    }
}
