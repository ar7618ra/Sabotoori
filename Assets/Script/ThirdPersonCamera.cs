using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target & Positioning")]
    public Transform target;
    public float distance = 4f;
    public float height = 2f;
    public Transform firstPersonAnchor;
    public Vector3 firstPersonOffset = new Vector3(0f, 1.6f, 0f);
    public float minDistance = 2f;
    public float maxDistance = 8f;
    public float zoomSpeed = 4f;

    [Header("Rotation Limits")]
    public float minPitch = -30f;
    public float maxPitch = 60f;

    [Header("Input System")]
    public InputActionReference lookAction;
    public InputActionReference zoomAction;
    public InputActionReference viewToggleAction;
    public float lookSensitivity = 120f;

    private float yaw;
    private float pitch;
    private bool useFirstPerson;

    private void OnEnable()
    {
        if (lookAction != null)
        {
            lookAction.action.Enable();
        }
        if (zoomAction != null)
        {
            zoomAction.action.Enable();
        }
        if (viewToggleAction != null)
        {
            viewToggleAction.action.performed += OnViewToggle;
            viewToggleAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (lookAction != null)
        {
            lookAction.action.Disable();
        }
        if (zoomAction != null)
        {
            zoomAction.action.Disable();
        }
        if (viewToggleAction != null)
        {
            viewToggleAction.action.performed -= OnViewToggle;
            viewToggleAction.action.Disable();
        }
    }

    private void Start()
    {
        if (target != null)
        {
            Vector3 offset = transform.position - target.position;
            Vector3 flatOffset = new Vector3(offset.x, 0f, offset.z);
            if (flatOffset.sqrMagnitude > 0.001f)
            {
                yaw = Mathf.Atan2(flatOffset.x, flatOffset.z) * Mathf.Rad2Deg;
            }
            pitch = Mathf.Asin(offset.normalized.y) * Mathf.Rad2Deg;
        }
    }

    private void LateUpdate()
    {
        if (target == null || lookAction == null)
        {
            return;
        }

        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        yaw += lookInput.x * lookSensitivity * Time.deltaTime;
        pitch -= lookInput.y * lookSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        float zoomInput = 0f;
        if (zoomAction != null)
        {
            zoomInput = zoomAction.action.ReadValue<float>();
        }
        else if (Mouse.current != null)
        {
            zoomInput = Mouse.current.scroll.ReadValue().y;
        }

        if (Mathf.Abs(zoomInput) > Mathf.Epsilon)
        {
            distance = Mathf.Clamp(
                distance - zoomInput * zoomSpeed * Time.deltaTime,
                minDistance,
                maxDistance
            );
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (useFirstPerson)
        {
            Vector3 anchorPosition = firstPersonAnchor != null
                ? firstPersonAnchor.position
                : target.position + firstPersonOffset;

            Vector3 desiredPosition = anchorPosition + firstPersonOffset;
            transform.position = desiredPosition;
            transform.rotation = rotation;
        }
        else
        {
            Vector3 offset = rotation * new Vector3(0f, 0f, -distance);
            Vector3 desiredPosition = target.position + Vector3.up * height + offset;
            transform.position = desiredPosition;
            transform.LookAt(target.position + Vector3.up * height);
        }
    }

    private void OnViewToggle(InputAction.CallbackContext context)
    {
        useFirstPerson = !useFirstPerson;
    }
}
