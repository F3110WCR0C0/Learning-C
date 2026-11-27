using UnityEngine;
using UnityEngine.InputSystem;

public class CameraBehavior : MonoBehaviour
{
    public Vector3 CamOffset = new Vector3(0f, 1.2f, 0f);
    public float MouseSensitivity = 0.15f;

    private Transform _target;
    private float _xRotation = 0f;

    void Start()
    {
        _target = GameObject.Find("Player").transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue();

        float mouseX = mouse.x * MouseSensitivity;
        float mouseY = mouse.y * MouseSensitivity;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        _target.Rotate(Vector3.up * mouseX);

        transform.position = _target.TransformPoint(CamOffset);
        transform.rotation = _target.rotation * Quaternion.Euler(_xRotation, 0f, 0f);
    }
}