using UnityEngine;

public class DogManager : MonoBehaviour
{
    public static DogManager Instance { get; private set; }

    [SerializeField] private bool isDogEnabled = false;
    public bool IsDogEnabled => isDogEnabled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void EnableDog()
    {
        isDogEnabled = true;
        Debug.Log("[DogManager] Dog has been unlocked and can now be summoned!");
    }

    public void DisableDog()
    {
        isDogEnabled = false;
        Debug.Log("[DogManager] Dog has been disabled and cannot be summoned.");
    }

    public bool GetSaveData()
    {
        return isDogEnabled;
    }

    public void LoadFromSaveData(bool savedDogState)
    {
        isDogEnabled = savedDogState;
    }
}
