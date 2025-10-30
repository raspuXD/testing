using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class TeleportScript : MonoBehaviour
{
    [Tooltip("If empty, will try to use the GameObject this script is attached to.")]
    public Transform player;

    [Header("World teleport settings")]
    [Range(1, 3)]
    public int currentWorld = 1;
    public float forwardTeleport = 500f;
    public float returnTeleport = 300f;

    [Header("Cooldown settings")]
    public float teleportCooldown = 5f;
    private float cooldownTimer = 0f;

    [Header("UI")]
    public Image cooldownImage;
    public TMP_Text cooldownText;

    private Rigidbody playerRigidbody;
    private CharacterController playerController;
    private InputAction teleportAction;
    private string teleportKeyDisplay = "";

    private void Start()
    {
        if (player == null)
        {
            player = transform;
            Debug.Log("[TeleportScript] No player assigned; using this.transform.");
        }

        if (player != null)
        {
            playerRigidbody = player.GetComponent<Rigidbody>();
            playerController = player.GetComponent<CharacterController>();
        }

        teleportAction = InputRebindManager.Instance.GetAction("Teleport");
        if (teleportAction == null)
        {
            Debug.LogError("[TeleportScript] Teleport action not found in InputRebindManager!");
            return;
        }

        string saveKey = "Keybind_Teleport_0";
        if (PlayerPrefs.HasKey(saveKey))
            teleportAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));

        teleportAction.Enable();

        teleportKeyDisplay = teleportAction.GetBindingDisplayString();

        if (cooldownImage != null)
            cooldownImage.fillAmount = 1f;

        if (cooldownText != null)
            cooldownText.text = teleportKeyDisplay;
    }

    public void UpdateKeys()
    {
        teleportAction = InputRebindManager.Instance.GetAction("Teleport");
        if (teleportAction == null)
        {
            Debug.LogError("[TeleportScript] Teleport action not found in InputRebindManager!");
            return;
        }

        string saveKey = "Keybind_Teleport_0";
        if (PlayerPrefs.HasKey(saveKey))
            teleportAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));

        teleportAction.Enable();
        teleportKeyDisplay = teleportAction.GetBindingDisplayString();
    }

    private void Update()
    {
        if (cooldownTimer > 0)
            cooldownTimer -= Time.deltaTime;

        float normalized = Mathf.Clamp01(1f - (cooldownTimer / teleportCooldown));
        float uiFill = Mathf.Clamp(normalized * 0.63f, 0f, 0.63f);

        if (cooldownImage != null)
            cooldownImage.fillAmount = uiFill;

        if (cooldownText != null)
        {
            if (cooldownTimer <= 0)
                cooldownText.text = teleportKeyDisplay;
            else
                cooldownText.text = Mathf.CeilToInt(cooldownTimer).ToString();
        }

        if (teleportAction != null && teleportAction.triggered && cooldownTimer <= 0)
        {
            Teleport();
            cooldownTimer = teleportCooldown;
        }
    }

    public void Teleport()
    {
        if (player == null)
        {
            Debug.LogWarning("[TeleportScript] Teleport called but player Transform is null.");
            return;
        }

        Vector3 target = player.position;

        switch (currentWorld)
        {
            case 1:
                target.x += forwardTeleport;
                currentWorld = 2;
                break;
            case 2:
                target.x += forwardTeleport;
                currentWorld = 3;
                break;
            case 3:
                target.x -= returnTeleport;
                currentWorld = 1;
                break;
            default:
                Debug.LogWarning("[TeleportScript] currentWorld out of range. Resetting to 1.");
                currentWorld = 1;
                break;
        }

        AudioManager.Instance.PlaySFX("Teleport");

        if (playerController != null)
        {
            playerController.enabled = false;
            player.position = target;
            playerController.enabled = true;
            return;
        }

        if (playerRigidbody != null && !playerRigidbody.isKinematic)
        {
            playerRigidbody.position = target;
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
            return;
        }

        player.position = target;
    }
}
