using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractTip : MonoBehaviour
{
    [SerializeField] private GameObject interactTip;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private Image keyImage;
    [SerializeField] private Sprite leftClickImage;
    [SerializeField] private Sprite fKeyImage;
    [SerializeField] private Sprite eKeyImage;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private LayerMask attackableLayer;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        HideTip();
    }

    private void Update()
    {
        DetectTarget();
    }

    private void DetectTarget()
    {
        if (UIStateChecker.IsAnyUIActive())
        {
            HideTip();
            return;
        }
        if (mainCamera == null) return;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableLayer ))
        {
            Transform target = hit.transform;

            if (target.GetComponentInParent<BoarBehaviour>() is BoarBehaviour boarController && boarController.IsDead)
            {
                ShowTip(fKeyImage, "Harvest");
                return;
            }

            if (target.GetComponentInParent<SquirrelBehaviour>() is SquirrelBehaviour squirrelController && squirrelController.IsDead)
            {
                ShowTip(fKeyImage, "Harvest");
                return;
            }

            if (target.GetComponentInParent<DialogueTrigger>() != null || target.GetComponentInParent<NPCInteractable>() != null)
            {
                ShowTip(fKeyImage, "Talk");
                return;
            }

            if (target.GetComponentInParent<WaterTrap>() != null)
            {
                ShowTip(fKeyImage, "Harvest");
                return;
            }

            if (target.GetComponentInParent<SleepingArea>() != null)
            {
                ShowTip(fKeyImage, "Sleep");
                return;
            }

            if (target.GetComponentInParent<PickupItem>() != null)
            {
                ShowTip(eKeyImage, "Pickup");
                return;
            }
        }

        if (Physics.Raycast(ray, out RaycastHit attackHit, interactRange, attackableLayer))
        {
            Transform target = attackHit.transform;

            HarvestableTree tree = target.GetComponentInParent<HarvestableTree>();
            if (tree != null)
            {
                if (tree.CanBeHarvested())
                {
                    ShowTip(leftClickImage, "Chop");
                    return;
                }
            }
            if (target.GetComponentInParent<HarvestableTreeSaps>())
            {
                ShowTip(leftClickImage, "Harvest Sap");
                return;
            }
            if (target.GetComponentInParent<HarvestableHoney>())
            {
                ShowTip(leftClickImage, "Harvest Honey");
                return;
            }
        }

        HideTip();
    }

    private void ShowTip(Sprite keySprite, string prompt = "Interact")
    {
        if (interactTip != null && !interactTip.activeSelf)
        {
            interactTip.SetActive(true);
        }

        if (tipText != null)
        {
            tipText.text = prompt;
        }

        if (keyImage != null)
        {
            keyImage.sprite = keySprite;
        }
    }

    private void HideTip()
    {
        if (interactTip != null && interactTip.activeSelf)
        {
            interactTip.SetActive(false);
        }
    }
}
