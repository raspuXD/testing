using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputRebindManager : MonoBehaviour
{
    public static InputRebindManager Instance { get; private set; }

    public InputActionAsset actions;
    public string savePrefix = "Keybind_";

    // Key = "ActionName_BindingIndex", Value = human-readable string
    private Dictionary<string, string> rebindingDisplay = new Dictionary<string, string>();
    public event Action<string, int> OnBindingChanged; // passes actionName and bindingIndex

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAllBindings();
    }

    void SaveBinding(InputAction action)
    {
        for (int i = 0; i < action.bindings.Count; i++)
        {
            string key = savePrefix + action.name + "_" + i;
            PlayerPrefs.SetString(key, action.bindings[i].overridePath);
        }
        PlayerPrefs.Save();
    }

    public InputAction GetAction(string actionName)
    {
        if (actions == null) return null;
        return actions.FindAction(actionName);
    }

    // Get display for specific binding index
    public string GetBindingDisplay(string actionName, int bindingIndex = 0)
    {
        string key = actionName + "_" + bindingIndex;
        return rebindingDisplay.TryGetValue(key, out var display) ? display : "";
    }

    void UpdateDisplayName(InputAction action, int bindingIndex)
    {
        if (bindingIndex < action.bindings.Count)
        {
            string key = action.name + "_" + bindingIndex;
            rebindingDisplay[key] = InputControlPath.ToHumanReadableString(
                action.bindings[bindingIndex].effectivePath,
                InputControlPath.HumanReadableStringOptions.OmitDevice
            );

            OnBindingChanged?.Invoke(action.name, bindingIndex);
        }
    }

    // Starts rebinding a specific action's binding index
    public void StartRebind(string actionName, int bindingIndex = 0, Action callback = null)
    {
        var action = GetAction(actionName);
        if (action == null) { Debug.LogWarning("Action not found: " + actionName); callback?.Invoke(); return; }

        action.Disable();

        action.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                operation.Dispose();
                action.Enable();
                SaveBinding(action);
                UpdateDisplayName(action, bindingIndex);
                callback?.Invoke();
            })
            .Start();
    }

    void LoadAllBindings()
    {
        if (actions == null) return;

        foreach (var map in actions.actionMaps)
        {
            foreach (var action in map.actions)
            {
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    string key = savePrefix + action.name + "_" + i;
                    if (PlayerPrefs.HasKey(key))
                    {
                        action.ApplyBindingOverride(i, PlayerPrefs.GetString(key));
                    }
                    UpdateDisplayName(action, i);
                }
                action.Enable();
            }
        }
    }
}
