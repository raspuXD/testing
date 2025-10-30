using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    public Transform playerBody;
    public float MouseSensivity = 150f;

    [Header("Head Bob")]
    public bool enableHeadBob = true;
    public float bobFrequency = 1.8f;
    public float bobAmplitude = 0.05f;
    public float bobSmooth = 10f;
    private float bobTimer = 0f;
    private Vector3 startLocalPos;

    private InputSystem_Actions controls;
    private Vector2 lookInput;
    private float xRotation = 0f;
    private PlayerMovement playerMovement;

    void Awake()
    {
        controls = new InputSystem_Actions();
        controls.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        controls.Player.Look.canceled += ctx => lookInput = Vector2.zero;
        MouseSensivity = PlayerPrefs.GetFloat("MouseSensivity", 100);
    }

    void OnEnable() => controls.Player.Enable();
    void OnDisable() => controls.Player.Disable();

    public void UpdateSens()
    {
        MouseSensivity = PlayerPrefs.GetFloat("MouseSensivity", 100);
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        startLocalPos = transform.localPosition;
        playerMovement = playerBody.GetComponent<PlayerMovement>();
    }

    void Update()
    {
        HandleLook();
        if (enableHeadBob) HandleHeadBob();
    }

    void HandleLook()
    {
        float mouseX = lookInput.x * MouseSensivity * Time.deltaTime;
        float mouseY = lookInput.y * MouseSensivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }

    void HandleHeadBob()
    {
        Vector3 velocity = playerBody.GetComponent<CharacterController>().velocity;
        Vector3 move = new Vector3(velocity.x, 0, velocity.z);
        float speed = move.magnitude;

        if (speed > 0.1f && playerBody.GetComponent<CharacterController>().isGrounded)
        {
            bobTimer += Time.deltaTime * (playerMovement.isRunning ? bobFrequency * 1.5f : bobFrequency);
            float bobOffset = Mathf.Sin(bobTimer) * bobAmplitude;
            Vector3 targetPosition = startLocalPos + new Vector3(0, bobOffset, 0);
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, bobSmooth * Time.deltaTime);
        }
        else
        {
            bobTimer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, startLocalPos, bobSmooth * Time.deltaTime);
        }
    }
}
