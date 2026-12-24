using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Linq;
using System.Collections;
public class MainMenuActions : MonoBehaviour
{
    [SerializeField] private string worldSceneName = "World";
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private GameObject nameInputPanel;
    [SerializeField] private GameObject genderSelectionPanel;
    [SerializeField] private SettingsManager settingsManager;
    [SerializeField] private GameObject loadMenuPanel;
    [SerializeField] private GameObject nameErrorText;
    [SerializeField] private GameObject loadingErrorText;

    public void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        nameInputPanel.SetActive(false);
        genderSelectionPanel.SetActive(false);
        loadMenuPanel.SetActive(false);
        loadingErrorText.SetActive(false);
        if (settingsManager != null)
        {
            settingsManager.CloseSetting();
        }
        if (GameSessionData.loadFailed)
        {
            StartCoroutine(LoadFailedSequence());
        }
    }
    public void OnNewGame()
    {
        genderSelectionPanel.SetActive(true);
        nameInputPanel.SetActive(false);
    }

    public void OnLoadGame()
    {
        loadMenuPanel.SetActive(true);
    }

    public void OnExitGame()
    {
        Application.Quit();
    }

    public void OnOptionsOpen()
    {
        if (settingsManager != null)
        {
            settingsManager.OpenSetting();
        }
    }

    public void OnGenderSelect(string gender)
    {
        GameSessionData.gender = gender;
    }
    public void GenderSelectMale()
    {
        OnGenderSelect("Male");
        genderSelectionPanel.SetActive(false);
        nameInputPanel.SetActive(true);
        nameErrorText.SetActive(false);
    }
    public void GenderSelectFemale()
    {
        OnGenderSelect("Female");
        genderSelectionPanel.SetActive(false);
        nameInputPanel.SetActive(true);
        nameErrorText.SetActive(false);
    }
    public void OnGenderSelectOpen()
    {
        genderSelectionPanel.SetActive(true);
    }
    public void ChooseNameAction()
    {
        string playerName = nameInputField.text;

        if (playerName.Length > 14)
        {
            nameErrorText.SetActive(true);
            return;
        }

        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "Alex";
        }

        nameErrorText.SetActive(false);

        GameSessionData.isNewGame = true;
        GameSessionData.name = playerName;

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(worldSceneName);
        }
        else
        {
            SceneManager.LoadScene(worldSceneName);
        }
    }

    public void OnNameCancel()
    {
        nameInputPanel.SetActive(false);
    }

    public void CloseLoadPanel()
    {
        loadMenuPanel.SetActive(false);
    }

    private IEnumerator LoadFailedSequence()
    {
        loadingErrorText.SetActive(true);

        yield return new WaitForSeconds(3f);

        loadingErrorText.SetActive(false);

        GameSessionData.loadFailed = false;
    }
}
