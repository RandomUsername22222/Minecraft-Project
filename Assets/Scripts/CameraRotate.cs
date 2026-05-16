using UnityEngine;

public class CameraRotate : MonoBehaviour
{
    public float Sensitivity;
    public float CameraOffset;
    Vector2 Rotate;
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        float MouseX = Input.GetAxisRaw("Mouse X") * Sensitivity * Time.deltaTime;
        float MouseY = Input.GetAxisRaw("Mouse Y") * Sensitivity * Time.deltaTime;
        Rotate += new Vector2(-MouseY, MouseX);
        Rotate.x = Mathf.Clamp(Rotate.x, -90, 90);
        Camera.main.transform.rotation = Quaternion.Euler(Rotate);
        Camera.main.transform.position = transform.position + CameraOffset * Vector3.up;
    }
}
