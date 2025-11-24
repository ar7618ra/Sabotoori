using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCamera : MonoBehaviour
{
    [Header("References")]
    public Transform playerBody;
    public Transform headAnchor;

    [Header("Look Settings")]
    public float mouseSensitivity = 100f;
    public InputActionReference lookAction;
    public bool logLookInput;

    private float xRotation;

    private void OnEnable()
    {
        lookAction?.action.Enable();
    }

    private void OnDisable()
    {
        lookAction?.action.Disable();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Vector2 lookDelta = Vector2.zero;

        if (lookAction != null)
        {
            lookDelta = lookAction.action.ReadValue<Vector2>();
        }
        else if (Mouse.current != null)
        {
            lookDelta = Mouse.current.delta.ReadValue();
        }

        if (logLookInput)
        {
            Debug.Log($"Look delta: {lookDelta}, Body: {playerBody?.name}, Anchor: {headAnchor?.name}");
        }

        float mouseX = lookDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookDelta.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }

        if (headAnchor != null)
        {
            transform.position = headAnchor.position;
        }
    }
}
