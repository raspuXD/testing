using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CameraInteractor : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float rayDistance = 5f;
    public LayerMask interactableLayer;

    [Header("UI")]
    [SerializeField] private TMP_Text interactText;

    private InteractableObject currentTarget;
    private InputAction interactAction;

    private void Start()
    {
        // Get the Interact action from InputRebindManager
        interactAction = InputRebindManager.Instance.GetAction("Interact");

        if (interactAction == null)
        {
            Debug.LogError("Interact action not found in InputRebindManager!");
            return;
        }

        // Apply any saved override from PlayerPrefs
        string saveKey = "Keybind_Interact_0";
        if (PlayerPrefs.HasKey(saveKey))
        {
            interactAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));
        }

        interactAction.Enable();
    }

    public void UpdateKeys()
    {
        interactAction = InputRebindManager.Instance.GetAction("Interact");

        if (interactAction == null)
        {
            Debug.LogError("Interact action not found in InputRebindManager!");
            return;
        }

        // Apply any saved override from PlayerPrefs
        string saveKey = "Keybind_Interact_0";
        if (PlayerPrefs.HasKey(saveKey))
        {
            interactAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));
        }

        interactAction.Enable();
    }

    private void Update()
    {
        DetectInteractable();
        HandleInteractionInput();
    }

    private void DetectInteractable()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayer))
        {
            InteractableObject interactable = hit.collider.GetComponent<InteractableObject>();
            if (interactable != null)
            {
                if (currentTarget != interactable)
                {
                    currentTarget = interactable;

                    // Get the human-readable key (takes override into account)
                    string keyDisplay = InputControlPath.ToHumanReadableString(
                        interactAction.bindings[0].effectivePath,
                        InputControlPath.HumanReadableStringOptions.OmitDevice
                    );

                    interactText.text = $"Press {keyDisplay} to {currentTarget.interactText}";
                    interactText.gameObject.SetActive(true);
                }
            }
            else
            {
                ClearCurrentTarget();
            }
        }
        else
        {
            ClearCurrentTarget();
        }
    }

    private void ClearCurrentTarget()
    {
        currentTarget = null;
        if (interactText != null)
            interactText.gameObject.SetActive(false);
    }

    private void HandleInteractionInput()
    {
        if (currentTarget == null || interactAction == null) return;

        if (interactAction.triggered)
        {
            currentTarget.Interact();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.forward * rayDistance);
    }
}
