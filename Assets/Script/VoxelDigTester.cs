using UnityEngine;
using UnityEngine.InputSystem;

public class VoxelDigTester : MonoBehaviour
{
    public Camera sourceCamera;
    public float maxDistance = 5f;
    public InputActionReference digAction;
    public bool logDigEvents;
    public float brushRadius = 0f;

    private void Reset()
    {
        if (sourceCamera == null)
        {
            sourceCamera = Camera.main;
        }
    }

    private void OnEnable()
    {
        if (digAction != null)
        {
            digAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (digAction != null)
        {
            digAction.action.Disable();
        }
    }

    private void Update()
    {
        if (sourceCamera == null) return;

        bool digPressed = false;
        if (digAction != null)
        {
            digPressed = digAction.action.WasPerformedThisFrame();
        }
        else if (Mouse.current != null)
        {
            digPressed = Mouse.current.leftButton.wasPressedThisFrame;
        }

        if (!digPressed) return;

        if (Physics.Raycast(sourceCamera.transform.position, sourceCamera.transform.forward, out RaycastHit hit, maxDistance))
        {
            VoxelChunk chunk = hit.collider.GetComponent<VoxelChunk>();
            if (chunk != null)
            {
                Vector3 targetPoint = hit.point - hit.normal * (chunk.blockSize * 0.5f + 0.001f);
                if (brushRadius > 0f)
                {
                    chunk.RemoveSphereAtPoint(targetPoint, brushRadius);
                }
                else
                {
                    chunk.RemoveVoxelAtPoint(targetPoint);
                }

                if (logDigEvents)
                {
                    Debug.Log($"Dig hit {chunk.name} @ {hit.point}, adjusted {targetPoint}, normal {hit.normal}");
                }
            }
            else if (logDigEvents)
            {
                Debug.Log($"Ray hit {hit.collider.name} but no VoxelChunk component was found.");
            }
        }
        else if (logDigEvents)
        {
            Debug.Log("Dig raycast missed.");
        }
    }
}
