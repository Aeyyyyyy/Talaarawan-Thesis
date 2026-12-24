using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectWaterZone : MonoBehaviour
{
    private SafeFootTracking safeFootTracking;
    public GameObject waterEnteredScreen;

    private void Awake()
    {
        safeFootTracking = GetComponentInParent<SafeFootTracking>();
    }

    private void Start()
    {
        if (waterEnteredScreen != null)
            waterEnteredScreen.SetActive(false);
    }

    private void Update()
    {
        if (safeFootTracking == null) return;

        GameObject[] waterObjects = GameObject.FindGameObjectsWithTag("Water");

        foreach (GameObject water in waterObjects)
        {
            BoxCollider waterBox = water.GetComponent<BoxCollider>();
            if (waterBox != null)
            {
                if (waterBox.bounds.Contains(transform.position))
                {
                    float waterSurfaceY = waterBox.bounds.max.y;

                    if (transform.position.y <= waterSurfaceY)
                    {
                        TriggerWaterReset();
                        break;
                    }
                }
            }
        }
    }

    private void TriggerWaterReset()
    {
        safeFootTracking.ResetSafePosition();

        if (waterEnteredScreen != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowWaterScreen());
        }
    }

    private IEnumerator ShowWaterScreen()
    {
        waterEnteredScreen.SetActive(true);
        yield return new WaitForSeconds(2f);
        waterEnteredScreen.SetActive(false);
    }
}
