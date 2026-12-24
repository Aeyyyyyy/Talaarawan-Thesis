using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]

public class Item : ScriptableObject
{
    [SerializeField]private string itemID;
    [SerializeField]private string itemName;
    [SerializeField]private string itemDescription;
    [SerializeField]private Sprite itemIcon;
    [SerializeField]private int maxStackAmount;
    [SerializeField]private GameObject itemPrefab;
    [SerializeField]private bool canBreak;
    [SerializeField]private float maxDurability;
    [SerializeField]private float healAmount;
    [SerializeField]private float hungerAmount;
    public enum ItemType
    {
        None,
        Consumable,
        Axe,
        Weapon,
        Material,
        Plantable,
        Building,
        Launcher,
        Container
    }
    [SerializeField]private ItemType itemType;
    [SerializeField]private CropData cropData;
    [SerializeField]private BuildingData buildingData;
    [SerializeField]private int itemDamage;
    [SerializeField]private int projectileDamage;
    [SerializeField]private bool isThrowable;
    [SerializeField]private GameObject projectilePrefab;
    [SerializeField]private float launchForceMultiplier;
    [SerializeField]private string itemToLaunch;

    public string getItemID => itemID;
    public string getItemName => itemName;
    public string getItemDescription => itemDescription;
    public Sprite getItemIcon => itemIcon;
    public int getMaxStackAmount => maxStackAmount;
    public GameObject getItemPrefab => itemPrefab;
    public ItemType getItemType => itemType;
    public CropData getCropData => cropData;
    public BuildingData getBuildingData => buildingData;
    public bool getCanBreak => canBreak;
    public float getMaxDurability => maxDurability;
    public float getHealAmount => healAmount;
    public float getHungerAmount => hungerAmount;
    public int getItemDamage => itemDamage;
    public int getProjectileDamage => projectileDamage;
    public bool GetIsThrowable => isThrowable;
    public GameObject GetProjectilePrefab => projectilePrefab;
    public float GetLaunchForceMultiplier => launchForceMultiplier;
    public string GetItemToLaunch => itemToLaunch;
}
