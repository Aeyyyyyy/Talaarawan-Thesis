using UnityEngine;

public class EnvironmentControl : MonoBehaviour
{
    [SerializeField] private Light sunLight;
    [SerializeField] private Light moonLight;

    [Header("Gradients")]
    [SerializeField] private Gradient skyColor;
    [SerializeField] private Gradient horizonColor;
    [SerializeField] private Gradient sunColor;
    [SerializeField] private Gradient moonColor;

    private void Update()
    {
        float t = TimeManager.Instance.currentTime;

        float sunAngle = (t * 360) - 90f;
        sunLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);
        moonLight.transform.localRotation = Quaternion.Euler(sunAngle + 180f, 170f, 0f);

        sunLight.color = sunColor.Evaluate(t);
        moonLight.color = moonColor.Evaluate(t);

        RenderSettings.skybox.SetColor("_SkyTint", skyColor.Evaluate(t));
        RenderSettings.skybox.SetColor("_GroundColor", horizonColor.Evaluate(t));

        RenderSettings.ambientLight = horizonColor.Evaluate(t);
        RenderSettings.fogColor = horizonColor.Evaluate(t);
    }
}
