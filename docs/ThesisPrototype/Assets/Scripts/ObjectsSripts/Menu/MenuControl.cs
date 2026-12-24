using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControl : MonoBehaviour
{
    [SerializeField] private GameObject menuUI;
    [SerializeField] private GameObject settingsUI;

    public static bool isMenuOpen = false;
    public static bool IsMenuOpen() => isMenuOpen;
    private void Awake()
    {
        if (menuUI != null)
        {
            menuUI.SetActive(false);
        }
        if (settingsUI != null)
        {
            settingsUI.SetActive(false);
        }
    }
    public void ToggleMenu()
    {
        if (menuUI == null || SettingsManager.isSettingsOpen) return;

        bool isOpening = !menuUI.activeSelf;

        if (isOpening && UIStateChecker.IsAnyUIActive()) return;

        menuUI.SetActive(isOpening);
        isMenuOpen = isOpening;

        Time.timeScale = isOpening ? 0f : 1f;
        Cursor.lockState = isOpening ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpening;
    }

    public void ResumeGame()
    {
        if (SettingsManager.isSettingsOpen)
        {
            return;
        }
        if (menuUI != null)
        {
            menuUI.SetActive(false);
            isMenuOpen = false;
        }
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenSettings()
    {
        if (settingsUI != null)
        {
            settingsUI.SetActive(true);
            InventoryUI.Instance?.SelectorStateController(false);
        }
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isMenuOpen = false;

        Debug.Log("[MenuControl] QuitGame triggered. Attempting to load Main Menu via SceneLoader.");

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene("Start");
        }
        else
        {
            Debug.LogWarning("[MenuControl] SceneLoader instance not found! Falling back to synchronous LoadScene.");
            SceneManager.LoadScene("Start", LoadSceneMode.Single);
        }
    }
}
