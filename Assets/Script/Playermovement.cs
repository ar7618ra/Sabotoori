           using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Playermovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float gravity = -9.81f;
    public float attackSlowMultiplier = 0.2f;
    public float attackSlowDuration = 4.6f;

    [Header("Input System")]
    public InputActionReference moveAction;
    public InputActionReference jumpAction;
    public InputActionReference attackAction;

    [Header("References")]
    public Transform cameraTransform;
    public Animator animator;

    [Header("Debug")]
    public bool logGroundedState;
    public bool logAttackEvents;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private Vector2 moveInput;
    private bool jumpQueued;
    private bool isAttacking;
    private Coroutine attackRoutine;

    private void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.action.Enable();
        }
        if (jumpAction != null)
        {
            jumpAction.action.performed += OnJumpPerformed;
            jumpAction.action.Enable();
        }
        if (attackAction != null)
        {
            attackAction.action.performed += OnAttackPerformed;
            attackAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.action.Disable();
        }
        if (jumpAction != null)
        {
            jumpAction.action.performed -= OnJumpPerformed;
            jumpAction.action.Disable();
        }
        if (attackAction != null)
        {
            attackAction.action.performed -= OnAttackPerformed;
            attackAction.action.Disable();
        }
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        jumpQueued = true;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (logAttackEvents)
        {
            Debug.Log($"Attack input performed at {Time.time:F2}");
        }

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }
        attackRoutine = StartCoroutine(HandleAttackSlowdown());
    }

    private System.Collections.IEnumerator HandleAttackSlowdown()
    {
        isAttacking = true;
        yield return new WaitForSeconds(attackSlowDuration);
        isAttacking = false;
        attackRoutine = null;
    }

    private void Update()
    {
        moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        Vector3 inputDir = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
        Vector3 moveDir = Vector3.zero;

        if (inputDir.sqrMagnitude > 0.01f)
        {
            if (cameraTransform != null)
            {
                Vector3 camForward = cameraTransform.forward;
                Vector3 camRight = cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                moveDir = camForward * inputDir.z + camRight * inputDir.x;
            }
            else
            {
                moveDir = inputDir;
            }

            if (Mathf.Abs(inputDir.z) > 0.01f)
            {
                Vector3 forwardFacing = moveDir;
                if (cameraTransform != null)
                {
                    forwardFacing = cameraTransform.forward;
                    forwardFacing.y = 0f;
                    if (forwardFacing.sqrMagnitude < 0.001f)
                    {
                        forwardFacing = moveDir;
                    }
                }

                Quaternion targetRotation = Quaternion.LookRotation(forwardFacing.normalized);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    10f * Time.deltaTime
                );
            }
        }
        else if (cameraTransform != null)
        {
            Vector3 camForward = cameraTransform.forward;
            camForward.y = 0f;
            if (camForward.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(camForward.normalized);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    10f * Time.deltaTime
                );
            }
        }

        if (controller.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;
        }

        if (jumpQueued && controller.isGrounded)
        {
            verticalVelocity.y = Mathf.Sqrt(2f * -gravity);
            jumpQueued = false;
            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }
        else if (jumpQueued)
        {
            jumpQueued = false;
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        float currentMoveSpeed = isAttacking ? moveSpeed * attackSlowMultiplier : moveSpeed;
        Vector3 velocity = moveDir * currentMoveSpeed + verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (animator != null)
        {
            Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
            float normalizedSpeed = Mathf.Clamp01(horizontalVelocity.magnitude / moveSpeed);
            animator.SetFloat("Speed", normalizedSpeed);
            animator.SetBool("IsGrounded", controller.isGrounded);

            if (logGroundedState)
            {
                Debug.Log($"Grounded: {controller.isGrounded}, Speed: {normalizedSpeed:0.00}");
            }
        }
    }
}
