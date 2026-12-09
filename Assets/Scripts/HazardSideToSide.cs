using UnityEngine;

public class HazardSideToSide : MonoBehaviour
{
    public enum SlideAxis { Right, Forward, Up }

    [SerializeField] private SlideAxis axis = SlideAxis.Right;  // which local direction it slides along
    [SerializeField] private float distance = 5f;               // total travel distance
    [SerializeField] private float speed = 2f;
    [SerializeField] private bool centered = true;              // true = swings equally both sides of start point
    [SerializeField] private bool followLiveRotation = false;   // true = direction updates if rotation changes at runtime

    private Vector3 startPosition;
    private Vector3 cachedDirection;

    void Start()
    {
        startPosition = transform.position;
        cachedDirection = GetDirection();
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, distance);
        if (centered) offset -= distance / 2f;

        Vector3 dir = followLiveRotation ? GetDirection() : cachedDirection;
        transform.position = startPosition + dir * offset;
    }

    private Vector3 GetDirection()
    {
        switch (axis)
        {
            case SlideAxis.Forward: return transform.forward;
            case SlideAxis.Up: return transform.up;
            default: return transform.right;
        }
    }
}