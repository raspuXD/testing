using UnityEngine;
using System.Collections.Generic;

public class SymbolManager : MonoBehaviour
{
    [SerializeField] List<SymbolCreation> symbols;
    [SerializeField] Material[] romanMaterials; // Roman1 = index 0, Roman2 = index 1, etc.
    [SerializeField] MeshRenderer[] romanMeshes; // Same order as symbols
    [SerializeField] KeypadManager keypadManager;

    void Start()
    {
        List<int> slots = new() { 0, 1, 2, 3 };

        for (int i = 0; i < slots.Count; i++)
        {
            int r = Random.Range(i, slots.Count);
            int temp = slots[i];
            slots[i] = slots[r];
            slots[r] = temp;
        }

        for (int i = 0; i < symbols.Count; i++)
        {
            symbols[i].SetCodeIndex(slots[i] + 1);
            symbols[i].Refresh();
        }

        AssignRomanNumerals(slots);
    }

    void AssignRomanNumerals(List<int> shuffledSlots)
    {
        var code = new List<string>(keypadManager.GetCorrectSequence());

        for (int i = 0; i < shuffledSlots.Count; i++)
        {
            int slotIndex = shuffledSlots[i];
            string buttonSymbol = code[slotIndex];
            int pressOrder = code.IndexOf(buttonSymbol) + 1;

            int romanIndex = Mathf.Clamp(pressOrder - 1, 0, romanMaterials.Length - 1);
            romanMeshes[i].material = romanMaterials[romanIndex];
        }
    }
}
