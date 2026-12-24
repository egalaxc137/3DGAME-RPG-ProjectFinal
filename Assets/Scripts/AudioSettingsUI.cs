using UnityEngine;
using UnityEngine.Audio;

public class AudioSettingsUI : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    public void SetMusicVolume(float value)
    {
        ApplyVolume("MusicVolume", value);
    }

    public void SetSfxVolume(float value)
    {
        ApplyVolume("SfxVolume", value);
    }

    private void ApplyVolume(string parameterName, float value)
    {
        float safeValue = Mathf.Clamp(value, 0.0001f, 1f);
        mixer.SetFloat(parameterName, Mathf.Log10(safeValue) * 20f);
    }
}