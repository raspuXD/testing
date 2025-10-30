using UnityEngine;

public class KeypadButton : MonoBehaviour
{
    [SerializeField] private string symbol; // e.g. "1", "2", "A", etc.
    [SerializeField] private Sprite buttonSprite;
    [SerializeField] private SkinnedMeshRenderer sharedRenderer;
    [SerializeField] private string blendShapeName;
    [SerializeField] private KeypadManager keypadManager;
    [SerializeField] private float pressSpeed = 5f;

    private int blendShapeIndex;
    private float targetWeight = 0f;
    private float currentWeight = 0f;
    private bool isPressed = false;

    private void Awake()
    {
        blendShapeIndex = sharedRenderer.sharedMesh.GetBlendShapeIndex(blendShapeName);
        if (blendShapeIndex == -1)
            Debug.LogError($"Blend shape '{blendShapeName}' not found on {sharedRenderer.name}");
    }

    private void Update()
    {
        if (Mathf.Abs(currentWeight - targetWeight) > 0.01f)
        {
            currentWeight = Mathf.MoveTowards(currentWeight, targetWeight, Time.deltaTime * pressSpeed * 100f);
            sharedRenderer.SetBlendShapeWeight(blendShapeIndex, currentWeight);
        }
    }

    public void PressButton()
    {
        if (isPressed) return;
        isPressed = true;
        targetWeight = 100f;
        AudioManager.Instance.PlaySFX("SymbolPress");
        keypadManager.RegisterPress(this);
    }

    public void ResetButton()
    {
        isPressed = false;
        targetWeight = 0f;
    }

    public string GetSymbol() => symbol;
    public Sprite GetSprite() => buttonSprite;
}
