using Godot;

namespace InventoryDialogueSystem;

/// <summary>
/// Main demo controller. Sets up sample inventory items, initializes UI,
/// and manages the dialogue + inventory interaction flow.
/// </summary>
public partial class DemoController : Node
{
    private Inventory _inventory;
    private InventoryUI _inventoryUI;
    private DialogueUI _dialogueUI;
    private Label _hintLabel;

    // Item rarity colors
    private static readonly Color Common = new(0.55f, 0.58f, 0.65f);
    private static readonly Color Uncommon = new(0.3f, 0.75f, 0.4f);
    private static readonly Color Rare = new(0.3f, 0.5f, 0.95f);
    private static readonly Color Epic = new(0.65f, 0.35f, 0.9f);
    private static readonly Color Legendary = new(0.95f, 0.65f, 0.15f);

    public override void _Ready()
    {
        // --- Inventory ---
        _inventory = new Inventory();
        _inventory.SlotCount = 20;
        AddChild(_inventory);

        PopulateDemoItems();

        _inventoryUI = new InventoryUI();
        _inventoryUI.Position = new Vector2(40, 40);
        AddChild(_inventoryUI);
        _inventoryUI.Initialize(_inventory);

        // --- Dialogue ---
        _dialogueUI = new DialogueUI();
        AddChild(_dialogueUI);
        _dialogueUI.DialogueEnded += OnDialogueEnded;

        // Auto-start the demo dialogue
        var tree = DialogueTree.CreateDemo();
        _dialogueUI.StartDialogue(tree);

        // --- Hint Label ---
        _hintLabel = new Label();
        _hintLabel.Text = "[I] Toggle Inventory  |  [Space] Advance Dialogue  |  Drag items to rearrange";
        _hintLabel.Position = new Vector2(40, 690);
        _hintLabel.AddThemeFontSizeOverride("font_size", 12);
        _hintLabel.AddThemeColorOverride("font_color", new Color(0.4f, 0.42f, 0.55f));
        AddChild(_hintLabel);
    }

    public override void _Process(double delta)
    {
        // Toggle inventory visibility
        if (Input.IsActionJustPressed("toggle_inventory"))
            _inventoryUI.Visible = !_inventoryUI.Visible;
    }

    private void PopulateDemoItems()
    {
        _inventory.AddItem(ItemData.Create("iron_sword", "Iron Sword", "A sturdy blade forged in the old quarter. Reliable but unexceptional.", Uncommon, "Equipment"), 1);
        _inventory.AddItem(ItemData.Create("health_potion", "Health Potion", "Restores 50 HP. Tastes like cinnamon and regret.", Common, "Consumable", 5), 3);
        _inventory.AddItem(ItemData.Create("mana_crystal", "Mana Crystal", "Condensed magical energy. Hums with a faint blue glow.", Rare, "Material", 10), 7);
        _inventory.AddItem(ItemData.Create("shadow_cloak", "Shadow Cloak", "Woven from shade wolf fur. Grants +20% stealth in darkness.", Epic, "Equipment"), 1);
        _inventory.AddItem(ItemData.Create("phoenix_feather", "Phoenix Feather", "Exceedingly rare. Said to revive the holder from death... once.", Legendary, "Quest"), 1);
        _inventory.AddItem(ItemData.Create("iron_ore", "Iron Ore", "Raw iron. Can be smelted into ingots at any forge.", Common, "Material", 20), 12);
        _inventory.AddItem(ItemData.Create("crystal_shard", "Crystal Shard", "A fragment of the rift crystals. Pulses with unstable energy.", Rare, "Material", 10), 4);
        _inventory.AddItem(ItemData.Create("travelers_ration", "Traveler's Ration", "Keeps you fed for a day. Dry, but functional.", Common, "Consumable", 10), 5);
    }

    private void OnDialogueEnded()
    {
        GD.Print("Dialogue ended — inventory now interactive.");
    }
}
