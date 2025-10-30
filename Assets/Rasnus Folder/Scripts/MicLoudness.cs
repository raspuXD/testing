using UnityEngine;
using UnityEngine.UI;

public class MicLoudness : MonoBehaviour
{
    public float loudness;
    public float sensitivity = 1.0f; // You can tune this in Inspector
    public Image loudnessBar;        // Assign a UI Image set to Filled

    [Header("Debug")]
    public bool showDebugSphere = true;
    public Color debugColor = Color.yellow;

    private AudioClip micClip;
    private float currentRadius = 0f;

    void Start()
    {
        micClip = Microphone.Start(null, true, 1, 44100);
    }

    void Update()
    {
        // Get loudness (unchanged, just multiplied by sensitivity)
        loudness = GetLoudness() * sensitivity;

        // Update UI bar (optional, does not affect logic)
        if (loudnessBar != null)
            loudnessBar.fillAmount = Mathf.Clamp01(loudness);

        // Convert loudness to radius (this controls how far the enemy "hears")
        currentRadius = loudness * 30f; // Adjust *30f for bigger or smaller hearing range

        // Emit sound if radius is above a minimal value
        if (currentRadius > 0.1f)
        {
            SoundEmitter.MakeSound(transform.position, currentRadius);
        }
    }

    float GetLoudness()
    {
        float[] data = new float[256];
        int micPosition = Microphone.GetPosition(null) - 256;
        if (micPosition < 0) return 0;

        micClip.GetData(data, micPosition);

        float total = 0;
        foreach (float s in data)
            total += Mathf.Abs(s);

        return total / 256f;
    }

    // Draw debug sphere in scene view (not in game)
    void OnDrawGizmosSelected()
    {
        if (!showDebugSphere) return;
        Gizmos.color = debugColor;
        Gizmos.DrawWireSphere(transform.position, currentRadius);
    }
}
