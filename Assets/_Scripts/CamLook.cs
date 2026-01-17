using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public float mouseSensitivity = 150f;

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);
    }
}
