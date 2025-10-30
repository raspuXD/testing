using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float crouchSpeed = 2f;
    public float gravity = -9.81f;

    [Header("Footsteps")]
    public float walkStepDistance = 2f;
    public float runStepDistance = 1.2f;
    public float crouchStepDistance = 3f;
    public float footstepMinRange = 1f;
    public float footstepMaxRange = 15f;
    private float distanceMovedSinceLastStep = 0f;
    private Vector3 lastPosition;

    [Header("Footstep Alert Radius")]
    public float walkSoundRadius = 15f;
    public float runSoundRadius = 25f;
    public float crouchSoundRadius = 10f;

    [Header("Crouch Visual")]
    public Transform bodyTransform;
    public Vector3 crouchedScale = new Vector3(1f, 0.6f, 1f);
    public Vector3 normalScale = new Vector3(1f, 1f, 1f);
    public float crouchLerpSpeed = 10f;

    [Header("Crouch Collider")]
    public float normalHeight = 2f;
    public float crouchHeight = 1.2f;
    public float heightLerpSpeed = 10f;

    private CharacterController controller;

    private InputAction moveAction;
    private InputAction runAction;
    private InputAction crouchAction;

    private Vector2 moveInput;
    [HideInInspector] public bool isRunning;
    [HideInInspector] public bool isCrouching;
    private Vector3 velocity;

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        moveAction = InputRebindManager.Instance.GetAction("Move");
        runAction = InputRebindManager.Instance.GetAction("Sprint");
        crouchAction = InputRebindManager.Instance.GetAction("Crouch");

        ApplyBindingOverride(moveAction, "Keybind_Move_0");
        ApplyBindingOverride(runAction, "Keybind_Sprint_0");
        ApplyBindingOverride(crouchAction, "Keybind_Crouch_0");

        moveAction.Enable();
        runAction.Enable();
        crouchAction.Enable();

        lastPosition = transform.position;
    }

    public void UpdateKeys()
    {
        moveAction = InputRebindManager.Instance.GetAction("Move");
        runAction = InputRebindManager.Instance.GetAction("Sprint");
        crouchAction = InputRebindManager.Instance.GetAction("Crouch");

        ApplyBindingOverride(moveAction, "Keybind_Move_0");
        ApplyBindingOverride(runAction, "Keybind_Sprint_0");
        ApplyBindingOverride(crouchAction, "Keybind_Crouch_0");

        moveAction.Enable();
        runAction.Enable();
        crouchAction.Enable();
    }

    private void ApplyBindingOverride(InputAction action, string saveKey)
    {
        if (action == null) return;
        if (PlayerPrefs.HasKey(saveKey))
            action.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));
    }

    private void Update()
    {
        if (moveAction != null)
            moveInput = moveAction.ReadValue<Vector2>();

        isRunning = runAction != null && runAction.ReadValue<float>() > 0.5f;
        isCrouching = crouchAction != null && crouchAction.ReadValue<float>() > 0.5f;

        float currentSpeed = isCrouching ? crouchSpeed : (isRunning ? runSpeed : walkSpeed);

        // Visual crouch
        Vector3 targetScale = isCrouching ? crouchedScale : normalScale;
        bodyTransform.localScale = Vector3.Lerp(bodyTransform.localScale, targetScale, crouchLerpSpeed * Time.deltaTime);

        // Collider height
        float previousHeight = controller.height;
        float targetHeight = isCrouching ? crouchHeight : normalHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, heightLerpSpeed * Time.deltaTime);
        float heightDelta = controller.height - previousHeight;
        transform.position += new Vector3(0, heightDelta / 2f, 0);

        // Movement
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Footsteps
        HandleFootsteps(currentSpeed);
    }

    private void HandleFootsteps(float currentSpeed)
    {
        Vector3 horizontalMove = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 lastHorizontal = new Vector3(lastPosition.x, 0, lastPosition.z);

        float distance = Vector3.Distance(horizontalMove, lastHorizontal);
        distanceMovedSinceLastStep += distance;

        float stepDistance = isCrouching ? crouchStepDistance : (isRunning ? runStepDistance : walkStepDistance);

        if (distanceMovedSinceLastStep >= stepDistance && controller.isGrounded && moveInput.magnitude > 0.1f)
        {
            // --- 3D FOOTSTEP SOUND ---
            AudioManager.Instance.PlaySFX3D("Footstep", gameObject, footstepMinRange, footstepMaxRange);

            // --- SOUND EMISSION FOR ENEMIES ---
            float alertRadius = isCrouching ? crouchSoundRadius : (isRunning ? runSoundRadius : walkSoundRadius);
            SoundEmitter.MakeSound(transform.position, alertRadius);

            distanceMovedSinceLastStep = 0f;
        }

        lastPosition = transform.position;
    }
}
