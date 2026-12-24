using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    [Header("UI References")]
    [SerializeField] private GameObject loadingScreenCanvas;
    [SerializeField] private Slider progressBar;
    private bool isLoading = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (loadingScreenCanvas != null)
            loadingScreenCanvas.SetActive(false);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        if (isLoading)
            yield break;

        isLoading = true;

        if (loadingScreenCanvas != null)
            loadingScreenCanvas.SetActive(true);

        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBar != null)
                progressBar.value = progress;

            if (operation.progress >= 0.9f)
            {
                yield return StartCoroutine(WaitForGameSystemsInitialization(sceneName));

                operation.allowSceneActivation = true;
            }
            yield return null;
        }

        if (loadingScreenCanvas != null)
            loadingScreenCanvas.SetActive(false);

        isLoading = false;
    }

    private IEnumerator WaitForGameSystemsInitialization(string sceneName)
    {
        UnityEngine.SceneManagement.Scene loadedScene = SceneManager.GetSceneByName(sceneName);
        GameInitializer initializer = null;

        if (loadedScene.IsValid())
        {
            foreach (GameObject rootObj in loadedScene.GetRootGameObjects())
            {
                initializer = rootObj.GetComponentInChildren<GameInitializer>(true);
                if (initializer != null) break;
            }
        }

        if (initializer == null)
        {
            Debug.Log($"[SceneLoader] No GameInitializer found in scene '{sceneName}'. Skipping initialization gate.");
            yield break;
        }

        Debug.Log($"[SceneLoader] Found GameInitializer in '{sceneName}'. Waiting for systems to report ready...");

        float timeoutTimer = 0f;
        const float maxWaitTime = 10f;

        while (!initializer.IsFullyInitialized)
        {
            timeoutTimer += Time.unscaledDeltaTime;
            if (timeoutTimer >= maxWaitTime)
            {
                Debug.LogError("[SceneLoader] Initialization timed out! Forcing scene activation.");
                break;
            }
            yield return null;
        }

        Debug.Log("[SceneLoader] All systems ready. Activating scene.");
        yield return new WaitForSeconds(0.2f);
    }

    private void OnApplicationQuit()
    {
    #if !UNITY_EDITOR
        System.Diagnostics.Process.GetCurrentProcess().Kill();
    #endif
    }
}
