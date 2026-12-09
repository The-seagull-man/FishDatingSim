
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> unlockedItems = new List<Item>();
    [SerializeField] GameObject itemSprite;

    public void AddItem(Item item)
    {
        bool alreadyUnlocked = false;
        foreach (Item unlockedItem in unlockedItems)
        {
            if (unlockedItem == item)
            {
                alreadyUnlocked = true;
                break;
            }
        }
        if (!alreadyUnlocked)
        {
            unlockedItems.Add(item);
            GameObject pluey = Instantiate(itemSprite, transform.position, Quaternion.identity);
            pluey.GetComponent<SpriteRenderer>().sprite = item.icon;
            transform.position = new Vector3(transform.position.x, transform.position.y - 1f, transform.position.z);
        }
    }
}
