
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> heldItems = new List<Item>();
    [SerializeField] private List<Item> allItems = new List<Item>();
    [SerializeField] private List<GameObject> inventorySlots = new List<GameObject>();

    public void AddItem(Item item)
    {
        if (heldItems.Count+1 > inventorySlots.Count)
        {
            Debug.Log("Inventory is full!");
            return;
        }
        if (item.isTrash)
        {
            heldItems.Add(item);
            for (int i = 0; i < inventorySlots.Count; i++)
            {
                if (inventorySlots[i].GetComponent<SpriteRenderer>().sprite == null)
                {
                    inventorySlots[i].GetComponent<SpriteRenderer>().sprite = item.icon;
                    break;
                }
            }
        }

        bool alreadyUnlocked = false;
        foreach (Item unlockedItem in heldItems)
        {
            if (unlockedItem == item)
            {
                alreadyUnlocked = true;
                break;
            }
        }
        if (!alreadyUnlocked)
        {
            heldItems.Add(item);
            for (int i = 0; i < inventorySlots.Count; i++)
            {
                if (inventorySlots[i].GetComponent<SpriteRenderer>().sprite == null)
                {
                    inventorySlots[i].GetComponent<SpriteRenderer>().sprite = item.icon;
                    break;
                }
            }

        }
    }

    public void RemoveItem(Item item)
    {
        if (heldItems.Contains(item))
        {
            bool itsThere = false;
            foreach (Item unlockedItem in heldItems)
            {
                if (unlockedItem == item)
                {
                    itsThere = true;
                    break;
                }
            }
            if (itsThere)
            {
                foreach (GameObject itemObject in inventorySlots)
                {
                    itemObject.GetComponent<SpriteRenderer>().sprite = null;
                }

                heldItems.Remove(item);

                for (int i = 0; i < heldItems.Count; i++)
                {
                    if (inventorySlots[i].GetComponent<SpriteRenderer>().sprite == null)
                    {
                        inventorySlots[i].GetComponent<SpriteRenderer>().sprite = heldItems[i].icon;
                    }
                }
            }
        }
    }

    public void AddRandom()
    {
        int randomIndex = Random.Range(0, allItems.Count);
        AddItem(allItems[randomIndex]);
    }

    public void RemoveRandom()
    {
            int randomIndex = Random.Range(0, heldItems.Count);
            RemoveItem(heldItems[randomIndex]);
    }
}
