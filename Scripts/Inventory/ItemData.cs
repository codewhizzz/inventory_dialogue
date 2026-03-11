using Godot;

namespace InventoryDialogueSystem;

/// <summary>
/// Data class representing an inventory item.
/// Can be saved as .tres resource files for easy authoring in the editor.
/// </summary>
[GlobalClass]
public partial class ItemData : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string DisplayName { get; set; } = "Item";
    [Export] public string Description { get; set; } = "";
    [Export] public Texture2D Icon { get; set; }
    [Export] public Color RarityColor { get; set; } = new(0.6f, 0.6f, 0.6f);
    [Export] public int MaxStack { get; set; } = 1;
    [Export(PropertyHint.Enum, "Consumable,Equipment,Quest,Material")] 
    public string ItemType { get; set; } = "Material";

    /// <summary>
    /// Factory method for creating items in code (used by demo).
    /// </summary>
    public static ItemData Create(string id, string name, string desc, Color rarity, string type = "Material", int maxStack = 1)
    {
        var item = new ItemData
        {
            Id = id,
            DisplayName = name,
            Description = desc,
            RarityColor = rarity,
            ItemType = type,
            MaxStack = maxStack
        };
        return item;
    }
}
