using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public bool unlocked;
    public string name;
    public string ID;
    public Sprite icon;

}
