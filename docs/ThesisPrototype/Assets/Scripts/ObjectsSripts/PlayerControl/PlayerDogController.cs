using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDogController : MonoBehaviour
{
    [SerializeField] private DogBehaviour dogBehaviour;

    private void Start()
    {
        dogBehaviour.SetDogActiveState(false);
    }

    public void CommandDog(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Dog command input received.");

            if (DogManager.Instance == null || !DogManager.Instance.IsDogEnabled) return;

            if (dogBehaviour != null)
            {
                if (dogBehaviour.IsInactive)
                {
                    dogBehaviour.enabled = true;
                    dogBehaviour.SummonDog();
                    dogBehaviour.StartWandering();
                }
                else
                {
                    dogBehaviour.StartTracking();
                }
            }
        }
    }
}
