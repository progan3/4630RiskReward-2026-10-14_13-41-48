using UnityEngine;

public class HazardSpin : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;               // degrees per second
    [SerializeField] private Vector3 rotationAxis = Vector3.up;       // Y = spin like a top, Z = spin like a clock face (2D)
    [SerializeField] private Space rotationSpace = Space.Self;

    void Update()
    {
        transform.Rotate(rotationAxis.normalized * rotationSpeed * Time.deltaTime, rotationSpace);
    }
}