using UnityEngine;

// Sweeps back and forth between its start position and start + moveOffset.
public class MovingHazard : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(20f, 0f, 0f);
    public float speed = 4f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float length = Mathf.Max(0.01f, moveOffset.magnitude);
        float t = Mathf.PingPong(Time.time * speed / length, 1f);
        transform.position = Vector3.Lerp(startPosition, startPosition + moveOffset, t);
    }
}
