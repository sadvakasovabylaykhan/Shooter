using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public Toggle hardModeToggle;

    void Start()
    {
        
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
        sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 1f);

        
        hardModeToggle.isOn = PlayerPrefs.GetInt("HardMode", 0) == 1;
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void SetHardMode(bool isHard)
    {
        PlayerPrefs.SetInt("HardMode", isHard ? 1 : 0);
    }
}
