using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Items/ItemData")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string itemId;

    public string itemName = "New Item";
    [TextArea(2, 4)] public string description;
    public Sprite icon;

    public string ItemId => string.IsNullOrWhiteSpace(itemId) ? name : itemId;
    public string DisplayName => string.IsNullOrWhiteSpace(itemName) ? name : itemName;

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(itemName))
        {
            itemName = name;
        }
    }
}
