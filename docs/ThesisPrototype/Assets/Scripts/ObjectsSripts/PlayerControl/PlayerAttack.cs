using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Meele")]
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float scareRadius = 10f;
    [SerializeField] private LayerMask attackableLayer;
    [SerializeField] private int currentItemDamage;
    [SerializeField] private float hitHungerConsumption = 10f;

    [Header("Ranged Mechanics")]
    [SerializeField] private float maxChargeTime = 2f;
    [SerializeField] private float baseLaunchForce = 10f;
    [SerializeField] private float aimZoomFOV = 50f;
    private float defaultFOV = 60f; 
    private bool isCharging = false;
    private float currentChargeTime = 0f;
    private Coroutine chargeCoroutine;

    [Header("Item Swing")]
    [SerializeField] private float swingSpeed = 15f;
    [SerializeField] private Vector3 swingRotation = new Vector3(60f, -20f, 10f);
    private bool isSwinging = false;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitTreeClip;
    [SerializeField] private AudioClip swingClip;
    [SerializeField] private AudioClip consumeClip;

    [SerializeField] private Item.ItemType equippedItemType;
    public ToolDurability currentTool;

    public bool canAttack = true;
    private Camera mainCamera;
    private PlayerAttribute attribute;

    private void Awake()
    {
        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            defaultFOV = mainCamera.fieldOfView;
        }
    }
    private void Start()
    {
        attribute = GetComponent<PlayerAttribute>();
    }
    private void OnEnable()
    {
        GameEvents.UITurnUpdated += HandleAttackState;
    }

    private void OnDisable()
    {
        GameEvents.UITurnUpdated -= HandleAttackState;
    }

    private void Update()
    {
        if (!canAttack)
        {
            return;
        }

        if (equippedItemType == Item.ItemType.Building)
        {
            BuildingSystem.Instance.UpdateGhostPosition(mainCamera.transform.position, mainCamera.transform.forward);
        }
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!canAttack || isSwinging)
        {
            return;
        }
        if (context.performed)
        {
            StartleNearbyFish();
            PerformAttack();
        }
    }

    void PerformAttack()
    {
        if(isSwinging)
        {
            return;
        }
        if (UIStateChecker.IsAnyUIActive())
        {
            return;
        }
        Debug.Log("Attacking with " + equippedItemType);

        if (equippedItemType == Item.ItemType.Building)
        {
            if (BuildingSystem.Instance.TryBuild())
            {
                InventoryUI.Instance.ConsumeSelectedItem(1);

                Item heldItem = InventoryUI.Instance.GetSelectedItem();
                if (heldItem == null || heldItem.getBuildingData == null)
                {
                    BuildingSystem.Instance.HideGhost();
                }
                return;
            }
        }

        if (equippedItemType == Item.ItemType.Consumable)
        {
            Item heldItem = InventoryUI.Instance.GetSelectedItem();
            PlayerAttribute attribute = GetComponent<PlayerAttribute>();

            if (attribute.health.CurrentValue < attribute.health.MaxValue || attribute.hunger.CurrentValue < 90f)
            {
                if (heldItem != null)
                {
                    if (consumeClip != null && audioSource != null)
                    {
                        PlaySound(consumeClip);
                    }

                    if (attribute != null)
                    {
                        attribute.RestoreHealth(heldItem.getHealAmount);
                        attribute.RestoreHunger(heldItem.getHungerAmount);

                        InventoryUI.Instance.ConsumeSelectedItem(1);

                        Debug.Log("Consumed " + heldItem.getItemName + " - Restored " + heldItem.getHealAmount + " health and " + heldItem.getHungerAmount + " hunger.");

                        return;
                    }
                }
            }
            else
            {
                WaterfallAnnouncer.Instance?.Announce($"Health is full and you're not hungry.");
                Debug.Log("Cannot consume " + heldItem.getItemName + " - Already at full health and hunger.");
                return;
            }
        }
        if (InventoryUI.Instance != null && InventoryUI.Instance.HoldPoint != null && InventoryUI.Instance.HoldPoint.childCount > 0)
        {
            Transform spawnedTool = InventoryUI.Instance.HoldPoint.GetChild(0);
            StartCoroutine(ItemSwingRoutine(spawnedTool));
        }
    }

    private IEnumerator ItemSwingRoutine(Transform toolTransform)
    {
        isSwinging = true;

        if (swingClip != null && audioSource != null)
        {
            PlaySound(swingClip);
        }

        if (toolTransform == null || InventoryUI.Instance == null || InventoryUI.Instance.HoldPoint == null)
        {
            isSwinging = false;
            yield break;
        }

        Vector3 originalPosition = toolTransform.localPosition;
        Quaternion originalRotation = toolTransform.localRotation;

        Vector3 windupPos = originalPosition + new Vector3(-0.35f, 0.2f, 0.15f);
        Quaternion windupRot = originalRotation * Quaternion.Euler(-30f, -45f, 25f);

        Vector3 strikePos = originalPosition + new Vector3(0.45f, -0.25f, -0.15f);
        Quaternion strikeRot = originalRotation * Quaternion.Euler(60f, 65f, -50f) * Quaternion.Euler(swingRotation);

        Vector3 overshootPos = strikePos + new Vector3(0.08f, -0.05f, -0.05f);

        float elapsed = 0f;

        float windupDuration = 0.08f;
        while (elapsed < windupDuration)
        {
            if (toolTransform == null || InventoryUI.Instance.HoldPoint.childCount == 0) { isSwinging = false; yield break; }
            Transform currentToolMesh = InventoryUI.Instance.HoldPoint.GetChild(0);

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / windupDuration);
            float curve = progress * progress;

            currentToolMesh.localPosition = Vector3.Lerp(originalPosition, windupPos, curve);
            currentToolMesh.localRotation = Quaternion.Slerp(originalRotation, windupRot, curve);
            yield return null;
        }

        elapsed = 0f;
        float strikeDuration = 0.12f;
        while (elapsed < strikeDuration)
        {
            if (toolTransform == null || InventoryUI.Instance.HoldPoint.childCount == 0) { isSwinging = false; yield break; }
            Transform currentToolMesh = InventoryUI.Instance.HoldPoint.GetChild(0);

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / strikeDuration);
            float violentCurve = 1f - Mathf.Pow(1f - progress, 3f);

            currentToolMesh.localPosition = Vector3.Lerp(windupPos, strikePos, violentCurve);
            currentToolMesh.localRotation = Quaternion.Slerp(windupRot, strikeRot, violentCurve);
            yield return null;
        }

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, attackRange, attackableLayer))
        {
            HarvestableTree tree = hit.collider.GetComponentInParent<HarvestableTree>();
            if (tree != null)
            {
                if (equippedItemType == Item.ItemType.Axe)
                {
                    if (tree.CanBeHarvested())
                    {
                        if (hitTreeClip != null && audioSource != null)
                        {
                            PlaySound(hitTreeClip);
                        }

                        tree.GetHit();
                        if (currentTool != null) currentTool.UseTool(1);
                        if (attribute != null) attribute.ConsumeHunger(hitHungerConsumption);
                    }
                    else
                    {
                        WaterfallAnnouncer.Instance?.Announce($"Tree is not ready to harvest.");
                        Debug.Log("Tree is not ready to harvest.");
                    }
                }
                else
                {
                    WaterfallAnnouncer.Instance?.Announce($"You need to equip an Itak to attack the tree!");
                    Debug.Log("You need to equip an axe to attack the tree!");
                }
            }

            if (hit.transform.TryGetComponent(out BoarBehaviour boarattacked))
            {
                boarattacked.TakeDamage(currentItemDamage);
                if (currentTool != null) currentTool.UseTool(1);
                if (attribute != null) attribute.ConsumeHunger(hitHungerConsumption);
            }

            if (hit.transform.TryGetComponent(out FishAi fish))
            {
                fish.HarvestFish();
                if (currentTool != null) currentTool.UseTool(1);
            }

            if (hit.transform.TryGetComponent(out Crop crop))
            {
                crop.Harvest();
            }

            if (hit.transform.TryGetComponent(out FarmPlot plot))
            {
                Item heldItem = InventoryUI.Instance.GetSelectedItem();
                if (heldItem != null && equippedItemType == Item.ItemType.Plantable)
                {
                    if (plot.Plant(heldItem.getItemID))
                    {
                        InventoryUI.Instance.ConsumeSelectedItem(1);
                        WaterfallAnnouncer.Instance?.Announce($"Seed Planted.");
                    }
                }
            }

            if (hit.transform.TryGetComponent(out HarvestableTreeSaps treeSaps))
            {
                if (equippedItemType == Item.ItemType.Container)
                {
                    if (hitTreeClip != null && audioSource != null)
                    {
                        PlaySound(hitTreeClip);
                    }
                    if (treeSaps.isReadyToHarvest)
                    {
                        InventoryUI.Instance.ConsumeSelectedItem(1);
                        treeSaps.Harvest();
                    }
                    else
                    {
                        WaterfallAnnouncer.Instance?.Announce($"Tree is not ready to harvest sap.");
                    }
                }
                else
                {
                    WaterfallAnnouncer.Instance?.Announce($"You need to equip a container to harvest sap.");
                }
            }

            if (hit.transform.TryGetComponent(out HarvestableHoney honey))
            {
                if (equippedItemType == Item.ItemType.Container)
                {
                    if (honey.isReadyToHarvest)
                    {
                        InventoryUI.Instance.ConsumeSelectedItem(1);
                        honey.Harvest();
                    }
                    else
                    {
                        WaterfallAnnouncer.Instance?.Announce($"Honey is not ready to harvest.");
                    }
                }
                else
                {
                    WaterfallAnnouncer.Instance?.Announce($"You need to equip a container to harvest honey.");
                }
            }

            if (hit.transform.TryGetComponent(out SquirrelBehaviour squirrel))
            {
                squirrel.Die();
            }
        }

        elapsed = 0f;
        float bounceDuration = 0.05f;
        while (elapsed < bounceDuration)
        {
            if (InventoryUI.Instance.HoldPoint.childCount == 0) { isSwinging = false; yield break; }
            Transform currentToolMesh = InventoryUI.Instance.HoldPoint.GetChild(0);

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / bounceDuration);

            currentToolMesh.localPosition = Vector3.Lerp(strikePos, overshootPos, progress);
            yield return null;
        }

        elapsed = 0f;
        float returnDuration = 0.18f;
        while (elapsed < returnDuration)
        {
            if (InventoryUI.Instance.HoldPoint.childCount == 0) { isSwinging = false; yield break; }
            Transform currentToolMesh = InventoryUI.Instance.HoldPoint.GetChild(0);

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / returnDuration);
            float smoothReturn = Mathf.SmoothStep(0f, 1f, progress);

            currentToolMesh.localPosition = Vector3.Lerp(overshootPos, originalPosition, smoothReturn);
            currentToolMesh.localRotation = Quaternion.Slerp(strikeRot, originalRotation, smoothReturn);
            yield return null;
        }

        if (InventoryUI.Instance.HoldPoint.childCount > 0)
        {
            Transform currentToolMesh = InventoryUI.Instance.HoldPoint.GetChild(0);
            currentToolMesh.localPosition = originalPosition;
            currentToolMesh.localRotation = originalRotation;
        }

        isSwinging = false;
    }


    private void StartleNearbyFish()
    {
        Vector3 impactArea = transform.position + (transform.forward * 3f);

        Collider[] nearbyEntities = Physics.OverlapSphere(impactArea, scareRadius, attackableLayer);

        foreach (Collider col in nearbyEntities)
        {
            if (col != null && col.TryGetComponent(out FishAi fish))
            {
                fish.StartledByPlayer(transform.position);
            }
        }
    }
    public void SetEquippedItemType(Item.ItemType equipped, int damage = 5)
    {
        if (isCharging)
        {
            ForceStopCharge();
        }
        equippedItemType = equipped;
        currentItemDamage = damage;

        if (equipped == Item.ItemType.None || equipped == Item.ItemType.Building)
        {
            currentTool = null;
        }

        if (equipped == Item.ItemType.Building)
        {
            Item heldItem = InventoryUI.Instance.GetSelectedItem();
            if (heldItem != null && heldItem.getBuildingData != null)
            {
                BuildingSystem.Instance.ShowGhost(heldItem.getBuildingData);
            }
        }
        else
        {
            BuildingSystem.Instance.HideGhost();
        }
    }

    public void OnUseSceondary(InputAction.CallbackContext context)
    {
        if (!canAttack)
        {
            return;
        }

        Item heldItem = InventoryUI.Instance.GetSelectedItem();

        if (heldItem == null || !heldItem.GetIsThrowable)
        {
            ForceStopCharge();
            return;
        }

        if (context.started)
        {
            Debug.Log("Attempting to charge " + heldItem.getItemName);
            if (HasRequiredAmmo(heldItem))
            {
                Debug.Log("Started charging " + heldItem.getItemName);
                isCharging = true;
                if (chargeCoroutine == null)
                {
                    chargeCoroutine = StartCoroutine(ChargeRoutine());
                }
            }
            else
            {
                Item ammoitem = ItemDatabase.Instance.GetItem(heldItem.GetItemToLaunch);
                Debug.Log("Cannot charge " + heldItem.getItemName + " - missing required ammo.");
                WaterfallAnnouncer.Instance?.Announce($"You need a {ammoitem.getItemName} to fire {heldItem.getItemName}.");
                isCharging = false;
            }
        }
        else if (context.canceled)
        {
            if (isCharging)
            {
                Debug.Log("Released " + heldItem.getItemName + " after charging for " + currentChargeTime + " seconds.");
                FireProjectile(heldItem);
                ForceStopCharge();
            }
        }
    }

    private IEnumerator ChargeRoutine()
    {
        currentChargeTime = 0f;

        Transform weaponTransform = (InventoryUI.Instance != null && InventoryUI.Instance.HoldPoint != null && InventoryUI.Instance.HoldPoint.childCount > 0)
            ? InventoryUI.Instance.HoldPoint.GetChild(0)
            : null;

        Vector3 originalLocalPos = weaponTransform != null ? weaponTransform.localPosition : Vector3.zero;

        while (isCharging)
        {
            currentChargeTime += Time.deltaTime;
            currentChargeTime = Mathf.Clamp(currentChargeTime, 0f, maxChargeTime);

            float chargeProgress = currentChargeTime / maxChargeTime;

            if (mainCamera != null)
            {
                mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, aimZoomFOV, Time.deltaTime * 10f);
            }

            if (weaponTransform != null)
            {
                Vector3 pulledBackPos = originalLocalPos + new Vector3(0f, -0.05f, -0.15f);
                weaponTransform.localPosition = Vector3.Lerp(originalLocalPos, pulledBackPos, chargeProgress);
            }

            yield return null;
        }

        yield return StartCoroutine(ResetChargeVisualsRoutine(weaponTransform, originalLocalPos));
    }

    private IEnumerator ResetChargeVisualsRoutine(Transform weaponTransform, Vector3 originalPos)
    {
        float elapsed = 0f;
        float resetDuration = 0.15f;
        float startFOV = mainCamera != null ? mainCamera.fieldOfView : defaultFOV;
        Vector3 startPos = weaponTransform != null ? weaponTransform.localPosition : Vector3.zero;

        while (elapsed < resetDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / resetDuration);

            if (mainCamera != null)
            {
                mainCamera.fieldOfView = Mathf.Lerp(startFOV, defaultFOV, t);
            }

            if (weaponTransform != null)
            {
                weaponTransform.localPosition = Vector3.Lerp(startPos, originalPos, t);
            }

            yield return null;
        }

        if (mainCamera != null) mainCamera.fieldOfView = defaultFOV;
        if (weaponTransform != null) weaponTransform.localPosition = originalPos;
    }

    private void ForceStopCharge()
    {
        isCharging = false;
        currentChargeTime = 0f;
        if (chargeCoroutine != null)
        {
            StopCoroutine(chargeCoroutine);
            chargeCoroutine = null;
        }
        if (mainCamera != null)
        {
            mainCamera.fieldOfView = defaultFOV;
        }
    }
    private void FireProjectile(Item itemData)
    {
        if (itemData.GetProjectilePrefab == null)
        {
            return;
        }

        float chargeRatio = currentChargeTime / maxChargeTime;

        float finalForce = baseLaunchForce + (chargeRatio * itemData.GetLaunchForceMultiplier);

        Vector3 spawnPos = mainCamera.transform.position + Camera.main.transform.forward;
        Quaternion spawnRot = mainCamera.transform.rotation;

        GameObject obj = Instantiate(itemData.GetProjectilePrefab, spawnPos, spawnRot);

        if (obj.TryGetComponent(out Projectile projectile))
        {
            projectile.Launch(itemData.getProjectileDamage, finalForce);
        }

        HandleAmmoConsumption(itemData);
    }

    private bool HasRequiredAmmo(Item weapon)
    {
        string ammoID = weapon.GetItemToLaunch;
        if (string.IsNullOrEmpty(ammoID))
        {
            return true;
        }
        if (ammoID == weapon.getItemID)
        {
            return InventoryUI.Instance.GetSelectedItem() != null && InventoryUI.Instance.GetSelectedItem().getItemID == ammoID;
        }
        return InventoryUI.Instance.HasItem(ammoID);
    }

    private void HandleAmmoConsumption(Item weapon)
    {
        string ammoID = weapon.GetItemToLaunch;

        if (ammoID == weapon.getItemID)
        {
            InventoryUI.Instance.ConsumeSelectedItem(1);
        }
        else if (!string.IsNullOrEmpty(ammoID))
        {
            InventoryUI.Instance.ConsumeItemByID(ammoID, 1);
        }
    }

    public void HandleAttackState(bool isUIActive)
    {
        canAttack = !isUIActive;

        if (isUIActive)
        {
            BuildingSystem.Instance.HideGhost();
            ForceStopCharge();
        }
        else
        {
            if (equippedItemType == Item.ItemType.Building)
            {
                Item heldItem = InventoryUI.Instance.GetSelectedItem();
                if (heldItem != null && heldItem.getBuildingData != null)
                {
                    BuildingSystem.Instance.ShowGhost(heldItem.getBuildingData);
                }
            }
        }
    }
    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            float sfxVolume = SettingsManager.GetSFXVolume();
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }
}
