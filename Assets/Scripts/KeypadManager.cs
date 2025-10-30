using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;

public class KeypadManager : MonoBehaviour
{
    [SerializeField] private List<KeypadButton> allButtons;
    [SerializeField] private UnityEvent onCorrectCode;
    [SerializeField] private UnityEvent onIncorrectCode;
    [SerializeField] private List<Image> displaySlots;
    [SerializeField] private Sprite emptySlotSprite;

    [SerializeField] List<SymbolCreation> symbolDisplays;

    public List<string> correctSequence = new();
    private List<KeypadButton> pressedButtons = new();

    public IReadOnlyList<string> GetCorrectSequence() => correctSequence;

    void Awake()
    {
        GenerateNewCode();
    }

    public void GenerateNewCode()
    {
        correctSequence.Clear();

        List<KeypadButton> temp = new(allButtons);

        for (int i = 0; i < 4; i++)
        {
            int index = Random.Range(0, temp.Count);
            correctSequence.Add(temp[index].GetSymbol());
            temp.RemoveAt(index);
        }

        foreach (var display in symbolDisplays)
            display.Refresh();
    }

    public void RegisterPress(KeypadButton button)
    {
        pressedButtons.Add(button);
        UpdateDisplay();

        if (pressedButtons.Count >= correctSequence.Count)
            CheckCode();
    }

    private void CheckCode()
    {
        bool correct = true;

        for (int i = 0; i < correctSequence.Count; i++)
        {
            if (pressedButtons[i].GetSymbol() != correctSequence[i])
            {
                correct = false;
                break;
            }
        }

        if (correct) onCorrectCode.Invoke();
        else onIncorrectCode.Invoke();

        ResetAllButtons();
    }

    private void ResetAllButtons()
    {
        foreach (var b in pressedButtons)
            b.ResetButton();

        pressedButtons.Clear();
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        for (int i = 0; i < displaySlots.Count; i++)
        {
            if (i < pressedButtons.Count)
                displaySlots[i].sprite = pressedButtons[i].GetSprite();
            else
                displaySlots[i].sprite = emptySlotSprite;
        }
    }
}
