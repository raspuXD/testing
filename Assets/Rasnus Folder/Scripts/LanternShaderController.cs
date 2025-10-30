using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class LanternShaderController : MonoBehaviour
{
    [Header("Lantern Settings")]
    public float radius = 3f;
    public Material[] affectedMaterials;
    public bool lanternActive = true;
    public bool debugOn = false;

    [Header("Light Component")]
    public Light lanternLight;
    public float minLightIntensity = 0f;
    public float maxLightIntensity = 5f;

    [Header("Energy Settings")]
    public float maxEnergy = 100f;
    public float energy = 100f;
    public float drainRate = 5f;
    public float rechargeRate = 10f;
    public float rechargeDelay = 2f;
    private float rechargeTimer = 0f;

    [Header("UI")]
    public Image energyFillImage;
    public TMP_Text energyText;

    private static readonly int LanternPositionID = Shader.PropertyToID("_LanternPosition");
    private static readonly int LanternRadiusID = Shader.PropertyToID("_LanternRadius");

    private InputAction lightAction;
    private string lightKeyDisplay = "";
    private bool previousLanternActive;

    void Start()
    {
        lightAction = InputRebindManager.Instance.GetAction("Light");
        if (lightAction == null)
        {
            Debug.LogError("[LanternShaderController] Light action not found in InputRebindManager!");
            return;
        }

        string saveKey = "Keybind_Light_0";
        if (PlayerPrefs.HasKey(saveKey))
            lightAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));

        lightAction.Enable();
        lightKeyDisplay = lightAction.GetBindingDisplayString();

        previousLanternActive = lanternActive;
        debugOn = lanternActive;

        UpdateUI();
        UpdateLightIntensity();
    }

    public void UpdateKeys()
    {
        lightAction = InputRebindManager.Instance.GetAction("Light");
        if (lightAction == null)
        {
            Debug.LogError("[LanternShaderController] Light action not found in InputRebindManager!");
            return;
        }

        string saveKey = "Keybind_Light_0";
        if (PlayerPrefs.HasKey(saveKey))
            lightAction.ApplyBindingOverride(0, PlayerPrefs.GetString(saveKey));

        lightAction.Enable();
        lightKeyDisplay = lightAction.GetBindingDisplayString();
    }

    void Update()
    {
        if (lightAction != null && lightAction.triggered)
        {
            if (energy > 0)
                lanternActive = !lanternActive;
        }

        if (lanternActive)
        {
            energy -= drainRate * Time.deltaTime;
            rechargeTimer = 0f;

            if (energy <= 0)
            {
                energy = 0;
                lanternActive = false;
            }
        }
        else
        {
            rechargeTimer += Time.deltaTime;
            if (rechargeTimer > rechargeDelay)
            {
                energy += rechargeRate * Time.deltaTime;
                if (energy > maxEnergy) energy = maxEnergy;
            }
        }

        if (previousLanternActive != lanternActive)
        {
            debugOn = lanternActive;
            if (AudioManager.Instance != null)
            {
                if (lanternActive) AudioManager.Instance.PlaySFX("LanternOn");
                else AudioManager.Instance.PlaySFX("LanternOff");
            }
            previousLanternActive = lanternActive;
        }

        for (int i = 0; i < affectedMaterials.Length; i++)
        {
            if (affectedMaterials[i] == null) continue;

            if (lanternActive)
            {
                affectedMaterials[i].SetVector(LanternPositionID, transform.position);
                affectedMaterials[i].SetFloat(LanternRadiusID, radius);
            }
            else
            {
                affectedMaterials[i].SetFloat(LanternRadiusID, 0);
            }
        }

        UpdateLightIntensity();
        UpdateUI();
    }

    private void UpdateLightIntensity()
    {
        if (lanternLight == null) return;

        float energyPercent = energy / maxEnergy;
        float targetIntensity = Mathf.Lerp(minLightIntensity, maxLightIntensity, energyPercent);

        lanternLight.intensity = lanternActive ? targetIntensity : Mathf.Lerp(lanternLight.intensity, minLightIntensity, Time.deltaTime * 5f);
    }

    private void UpdateUI()
    {
        float percent = energy / maxEnergy;

        if (energyFillImage != null)
            energyFillImage.fillAmount = percent;

        if (energyText != null)
            energyText.text = $"{lightKeyDisplay}\n{Mathf.RoundToInt(percent * 100)}%";
    }
}
