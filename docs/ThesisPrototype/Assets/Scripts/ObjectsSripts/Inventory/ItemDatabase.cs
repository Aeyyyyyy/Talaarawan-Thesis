using System.Collections.Generic;
using UnityEngine;

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance;

    [SerializeField] private List<Item> items;
    //create a dictionary that will contain all the items by itemID for faster lookup
    private Dictionary<string, Item> itemCheck = new Dictionary<string, Item>();

    void Awake()
    {
        //makes sure only one database exist
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        foreach (var item in items)
        {
            //check if the item is a null if it is log an error
            if (item == null)
            {
                Debug.LogError("ItemDatabase contains a NULL item reference!");
                continue;
            }
            //makes sure a specific item does not have an empty itemID if it does log an error
            if (string.IsNullOrEmpty(item.getItemID))
            {
                Debug.LogError($"Item '{item.name}' has an empty itemID!");
                continue;
            }
            //if the itemID is not in the dictionary yet it will be added to the dictionary
            if (!itemCheck.ContainsKey(item.getItemID))
            {
                itemCheck.Add(item.getItemID, item);
            }
            //if none of the above is trigger that means its likely a duplicate
            else
            {
                Debug.LogWarning($"Duplicate itemID detected: '{item.getItemID}'");
            }
        }
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[ItemDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }
    private void OnEnable()
    {
        GameEvents.OnGameInitialized += RegisterSystemReady;
    }

    private void OnDisable()
    {
        GameEvents.OnGameInitialized -= RegisterSystemReady;
    }
    //returns the item data
    public Item GetItem(string id)
    {
        if (itemCheck.TryGetValue(id, out Item item))
        {
            return item;
        }
        else
        {
            Debug.LogError($"Item with ID '{id}' not found in database.");
            return null;
        }
    }

    public CropData GetCropData(string id)
    {
        Item item = GetItem(id);
        if (item != null && item.getItemType == Item.ItemType.Plantable)
        {
            return item.getCropData;
        }

        Debug.LogError("Item not Plantable");
        return null;
    }

    private void RegisterSystemReady()
    {
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[ItemDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }
}
