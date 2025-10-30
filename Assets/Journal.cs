using UnityEngine;
using UnityEngine.InputSystem;

public class Journal : MonoBehaviour
{
    public GameObject journalUI;

    private InputAction journalAction;
    private bool isOpen;

    void Start()
    {
        if (journalUI != null)
            isOpen = journalUI.activeSelf;
        else
            isOpen = false;

        ApplyState();

        journalAction = InputRebindManager.Instance.GetAction("Journal");
        if (journalAction == null)
        {
            Debug.LogError("[Journal] Journal action not found in InputRebindManager!");
            return;
        }

        string saveKey = "Keybind_Journal_0";
        if (PlayerPrefs.HasKey(saveKey))
            journalAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));

        journalAction.Enable();
    }

    public void UpdateKeys()
    {
        journalAction = InputRebindManager.Instance.GetAction("Journal");
        if (journalAction == null)
        {
            Debug.LogError("[Journal] Journal action not found in InputRebindManager!");
            return;
        }

        string saveKey = "Keybind_Journal_0";
        if (PlayerPrefs.HasKey(saveKey))
            journalAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));

        journalAction.Enable();
    }

    void Update()
    {
        if (journalAction != null && journalAction.triggered)
            ToggleJournal();
    }

    public void ToggleJournal()
    {
        isOpen = !isOpen;
        if(isOpen)
        {
            AudioManager.Instance.PlaySFX("OpenJournal");
        }
        else
        {
            AudioManager.Instance.PlaySFX("CloseJournal");
        }

        ApplyState();
    }

    private void ApplyState()
    {
        if (journalUI != null)
            journalUI.SetActive(isOpen);

        Time.timeScale = isOpen ? 0f : 1f;

        Cursor.visible = isOpen;
        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
