using UnityEngine;
using UnityEngine.InputSystem;

public class camera : MonoBehaviour
{
    public Vector3 CamOffset = new Vector3(0f, 1.2f, 0f);
    public float MouseSensitivity = 0.15f;

    private Transform _target;
    private float _xRotation = 0f;

    void Start()
    {
        _target = GameObject.Find("player").transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * MouseSensitivity;

        _xRotation = Mathf.Clamp(_xRotation - mouse.y, -90f, 90f);

        _target.Rotate(Vector3.up * mouse.x);

    transform.SetPositionAndRotation(
        _target.TransformPoint(CamOffset),
        _target.rotation * Quaternion.Euler(_xRotation, 0f, 0f)
    );

    }
}