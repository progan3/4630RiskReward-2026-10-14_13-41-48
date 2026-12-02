using UnityEngine;

public class CameraRig : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 1.5f, 0); // head height
    public float mouseSens = 2f, keySpeed = 90f;
    float yaw, pitch = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        float x = Input.GetAxis("Mouse X") * mouseSens;
        float y = Input.GetAxis("Mouse Y") * mouseSens;

        if (Input.GetKey(KeyCode.RightArrow)) x += keySpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.LeftArrow)) x -= keySpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.UpArrow)) y += keySpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow)) y -= keySpeed * Time.deltaTime;

        yaw += x;
        pitch = Mathf.Clamp(pitch - y, -10f, 60f);

        transform.position = player.position + offset;
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}