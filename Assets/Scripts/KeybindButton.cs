using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System;

[RequireComponent(typeof(Button))]
public class UIKeybindButton : MonoBehaviour
{
    [Tooltip("Action to rebind (Move, Jump, etc.)")]
    public InputActionReference actionRef;

    [Tooltip("Which composite part to rebind (Up, Down, Left, Right, etc.)")]
    public string partName;

    public TMP_Text keyText;
    public GameObject waitingUI;

    private Button button;
    private string previousKey;
    private int actualBindingIndex = -1;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(StartListening);

        FindBindingIndex();
        LoadKey();
    }

    void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(StartListening);
    }
    void FindBindingIndex()
    {
        if (actionRef == null || actionRef.action == null) return;

        var action = actionRef.action;

        // If partName is empty, assume single binding
        if (string.IsNullOrEmpty(partName))
        {
            actualBindingIndex = 0;
            return;
        }

        // Look for composite part
        for (int i = 0; i < action.bindings.Count; i++)
        {
            var b = action.bindings[i];
            if (b.isPartOfComposite && b.name.Equals(partName, StringComparison.OrdinalIgnoreCase))
            {
                actualBindingIndex = i;
                return;
            }
        }

        Debug.LogWarning($"Composite part '{partName}' not found in action '{actionRef.action.name}'");
    }

    public void StartListening()
    {
        if (actionRef == null || actionRef.action == null || actualBindingIndex < 0) return;

        previousKey = GetSavedKeyName();
        waitingUI.SetActive(true);
        if (keyText != null) keyText.text = "...";

        actionRef.action.Disable();

        actionRef.action.PerformInteractiveRebinding(actualBindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                operation.Dispose();
                actionRef.action.Enable();
                SaveRebind();
            })
            .OnCancel(operation =>
            {
                operation.Dispose();
                RestorePreviousKey();
            })
            .Start();
    }

    void RestorePreviousKey()
    {
        if (actionRef == null || actionRef.action == null || actualBindingIndex < 0) return;

        string path = "<Keyboard>/" + previousKey.ToLower();
        actionRef.action.ApplyBindingOverride(actualBindingIndex, path);
        PlayerPrefs.SetString(GetSaveKey(), path);
        PlayerPrefs.Save();

        if (keyText != null) keyText.text = previousKey.ToUpper();
        waitingUI.SetActive(false);
    }

    void SaveRebind()
    {
        if (actionRef == null || actionRef.action == null || actualBindingIndex < 0) return;

        string path = actionRef.action.bindings[actualBindingIndex].overridePath;
        PlayerPrefs.SetString(GetSaveKey(), path);
        PlayerPrefs.Save();

        if (keyText != null) keyText.text = GetSavedKeyName();
        waitingUI.SetActive(false);
    }

    string GetSavedKeyName()
    {
        string savedPath = PlayerPrefs.GetString(GetSaveKey(), "");
        if (!string.IsNullOrEmpty(savedPath))
            return savedPath.Replace("<Keyboard>/", "").ToUpper();

        if (actionRef != null && actionRef.action != null && actualBindingIndex >= 0 && actualBindingIndex < actionRef.action.bindings.Count)
        {
            string path = actionRef.action.bindings[actualBindingIndex].path;
            return path.Replace("<Keyboard>/", "").ToUpper();
        }

        return "";
    }

    void LoadKey()
    {
        if (actualBindingIndex < 0 || actionRef == null || actionRef.action == null) return;

        string savedPath = PlayerPrefs.GetString(GetSaveKey(), "");
        if (!string.IsNullOrEmpty(savedPath))
        {
            actionRef.action.ApplyBindingOverride(actualBindingIndex, savedPath);
        }

        if (keyText != null) keyText.text = GetSavedKeyName();
    }

    string GetSaveKey()
    {
        return $"{actionRef.action.name}_{partName}";
    }
}
