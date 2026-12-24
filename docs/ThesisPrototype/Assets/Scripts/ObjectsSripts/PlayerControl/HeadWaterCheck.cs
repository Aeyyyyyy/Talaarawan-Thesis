using UnityEngine;

public class HeadWaterCheck : MonoBehaviour
{
    [SerializeField] private GameObject waterOverlayPanel;
    [SerializeField] private PlayerAttribute playerAttribute;

    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private float maxBreathDuration = 5f;
    [SerializeField] private float drowningDamageRate = 15f;

    private float currentBreath;
    private bool isUnderwater;

    public bool IsSubmerged => isUnderwater;

    private void Start()
    {
        currentBreath = maxBreathDuration;

        if (playerAttribute == null)
        {
            playerAttribute = GetComponentInParent<PlayerAttribute>();
        }
    }

    private void Update()
    {
        isUnderwater = Physics.CheckSphere(transform.position, checkRadius, waterLayer);

        if (waterOverlayPanel != null)
        {
            waterOverlayPanel.SetActive(isUnderwater);
        }

        if (isUnderwater)
        {
            if (currentBreath > 0f)
            {
                currentBreath -= Time.deltaTime;
                if (currentBreath < 0f) currentBreath = 0f;
            }
            else
            {
                if (playerAttribute != null)
                {
                    playerAttribute.TakeDamage(drowningDamageRate * Time.deltaTime, transform.position, false);
                }
            }
        }
        else
        {
            if (currentBreath < maxBreathDuration)
            {
                currentBreath += Time.deltaTime * 2f;
                if (currentBreath > maxBreathDuration) currentBreath = maxBreathDuration;
            }
        }
    }
}
