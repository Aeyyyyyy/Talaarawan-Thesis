using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle vsyncToggle;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    private Resolution[] availableResolutions;
    private List<Resolution> filteredResolutions = new List<Resolution>();

    public static bool isSettingsOpen = false;

    public void OnSettingsOpen() => OpenSetting();

    private void Update()
    {
        if (gameObject.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseSetting();
        }
    }

    private void Awake()
    {
        int savedVSync = PlayerPrefs.GetInt("VSync", 1);
        QualitySettings.vSyncCount = savedVSync;
        if (savedVSync == 1) Application.targetFrameRate = -1;
        if (vsyncToggle != null) vsyncToggle.isOn = (savedVSync == 1);

        bool isFullscreen = PlayerPrefs.GetInt("FullscreenPref", 1) == 1;
        Screen.fullScreen = isFullscreen;
        Screen.fullScreenMode = isFullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed;
        if (fullscreenToggle != null) fullscreenToggle.isOn = isFullscreen;

        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        AudioListener.volume = savedVolume;
        if (volumeSlider != null) volumeSlider.value = savedVolume;

        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = savedSFX;
        
        BackgroundMusic bgm = FindFirstObjectByType<BackgroundMusic>();
        if (bgm != null)
        {
            bgm.SetVolume(savedVolume);
        }

        InitializeResolutions();

        if (availableResolutions != null && availableResolutions.Length > 0)
        {
            int savedIndex = PlayerPrefs.GetInt("ResolutionIndex", -1);
            if (savedIndex >= 0 && savedIndex < availableResolutions.Length)
            {
                Resolution targetRes = availableResolutions[savedIndex];
                Screen.SetResolution(targetRes.width, targetRes.height, Screen.fullScreenMode, targetRes.refreshRateRatio);
            }
        }
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;

        BackgroundMusic bgm = FindFirstObjectByType<BackgroundMusic>();
        if (bgm != null)
        {
            bgm.SetVolume(volume);
        }

        PlayerPrefs.SetFloat("Volume", volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }

    public static float GetSFXVolume()
    {
        float rawVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        return rawVolume * 5f;
    }

    private void InitializeResolutions()
    {
        Resolution[] allResolutions = Screen.resolutions;
        filteredResolutions.Clear();

        int currentScreenWidth = Screen.currentResolution.width;
        int currentScreenHeight = Screen.currentResolution.height;

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < allResolutions.Length; i++)
        {
            string resolutionOption = $"{allResolutions[i].width} x {allResolutions[i].height}";

            if (!options.Contains(resolutionOption))
            {
                options.Add(resolutionOption);
                filteredResolutions.Add(allResolutions[i]);

                if (allResolutions[i].width == currentScreenWidth &&
                    allResolutions[i].height == currentScreenHeight)
                {
                    currentResolutionIndex = filteredResolutions.Count - 1;
                }
            }
        }

        if (resolutionDropdown != null)
        {
            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(options);

            int savedIndex = PlayerPrefs.GetInt("ResolutionIndex", currentResolutionIndex);
            resolutionDropdown.value = savedIndex;
            resolutionDropdown.RefreshShownValue();

            availableResolutions = filteredResolutions.ToArray();
        }
    }

    public void SetResolution(int resolutionIndex)
    {
        if (availableResolutions == null || resolutionIndex < 0 || resolutionIndex >= availableResolutions.Length) return;

        Resolution targetResolution = availableResolutions[resolutionIndex];

        Screen.SetResolution(targetResolution.width, targetResolution.height, Screen.fullScreenMode, targetResolution.refreshRateRatio);

        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        PlayerPrefs.Save();

        Debug.Log($"[DisplaySettings] Resolution changed to: {targetResolution.width}x{targetResolution.height}");
    }

    public void SetVSync(bool isEnabled)
    {
        QualitySettings.vSyncCount = isEnabled ? 1 : 0;

        if (isEnabled)
        {
            Application.targetFrameRate = -1;
        }

        PlayerPrefs.SetInt("VSync", isEnabled ? 1 : 0);
        PlayerPrefs.Save();

        Debug.Log($"VSync set to {(isEnabled ? "Enabled" : "Disabled")}");
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        Screen.fullScreenMode = isFullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed;

        PlayerPrefs.SetInt("FullscreenPref", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void OpenSetting()
    {
        gameObject.SetActive(true);
        isSettingsOpen = true;
    }

    public void CloseSetting()
    {
        gameObject.SetActive(false);
        isSettingsOpen = false;
    }
}
