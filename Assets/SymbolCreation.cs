using System.Collections;
using UnityEngine;

public class SymbolCreation : MonoBehaviour
{
    [SerializeField] KeypadManager keypadManager;
    [SerializeField] Sprite[] numberSprites;
    [SerializeField] int codeIndex = 1;
    [SerializeField] string textureProperty = "_BaseMap";

    Material runtimeMaterial;

    public void SetCodeIndex(int index)
    {
        codeIndex = index;
    }

    public void Refresh()
    {
        UpdateSprite();
    }


    void UpdateSprite()
    {
        runtimeMaterial = new Material(GetComponent<MeshRenderer>().sharedMaterial);
        GetComponent<MeshRenderer>().material = runtimeMaterial;

        var code = keypadManager.GetCorrectSequence();
        if (codeIndex < 1 || codeIndex > code.Count) return;

        int num = int.Parse(code[codeIndex - 1]) - 1;
        if (num >= 0 && num < numberSprites.Length)
            runtimeMaterial.SetTexture(textureProperty, numberSprites[num].texture);
    }
}
