using Godot;

namespace InventoryDialogueSystem;

/// <summary>
/// Visual inventory grid. Renders slots, handles drag-and-drop between slots,
/// and shows item tooltips on hover.
/// </summary>
public partial class InventoryUI : Control
{
    [Export] public int Columns { get; set; } = 5;
    [Export] public float SlotSize { get; set; } = 64f;
    [Export] public float SlotGap { get; set; } = 6f;

    private Inventory _inventory;
    private GridContainer _grid;
    private PanelContainer _tooltip;
    private Label _tooltipName;
    private Label _tooltipDesc;
    private Label _tooltipType;
    private int _dragFromSlot = -1;

    // Colors
    private static readonly Color SlotBg = new(0.12f, 0.13f, 0.18f);
    private static readonly Color SlotBorder = new(0.22f, 0.24f, 0.32f);
    private static readonly Color SlotHover = new(0.18f, 0.2f, 0.28f);
    private static readonly Color PanelBg = new(0.08f, 0.09f, 0.12f);

    public void Initialize(Inventory inventory)
    {
        _inventory = inventory;
        _inventory.SlotChanged += OnSlotChanged;
        BuildUI();
    }

    private void BuildUI()
    {
        // Main panel
        var panel = new PanelContainer();
        var panelStyle = new StyleBoxFlat
        {
            BgColor = PanelBg,
            CornerRadiusBottomLeft = 12,
            CornerRadiusBottomRight = 12,
            CornerRadiusTopLeft = 12,
            CornerRadiusTopRight = 12,
            ContentMarginLeft = 16,
            ContentMarginRight = 16,
            ContentMarginTop = 16,
            ContentMarginBottom = 16,
            BorderColor = SlotBorder,
            BorderWidthBottom = 1,
            BorderWidthTop = 1,
            BorderWidthLeft = 1,
            BorderWidthRight = 1
        };
        panel.AddThemeStyleboxOverride("panel", panelStyle);

        var vbox = new VBoxContainer();
        vbox.AddThemeConstantOverride("separation", 12);

        // Header
        var header = new Label();
        header.Text = "INVENTORY";
        header.AddThemeFontSizeOverride("font_size", 14);
        header.AddThemeColorOverride("font_color", new Color(0.5f, 0.6f, 0.8f));
        header.HorizontalAlignment = HorizontalAlignment.Center;
        vbox.AddChild(header);

        // Grid
        _grid = new GridContainer();
        _grid.Columns = Columns;
        _grid.AddThemeConstantOverride("h_separation", (int)SlotGap);
        _grid.AddThemeConstantOverride("v_separation", (int)SlotGap);

        for (int i = 0; i < _inventory.SlotCount; i++)
        {
            var slot = CreateSlot(i);
            _grid.AddChild(slot);
        }

        vbox.AddChild(_grid);
        panel.AddChild(vbox);
        AddChild(panel);

        // Tooltip
        BuildTooltip();
    }

    private Control CreateSlot(int index)
    {
        var slot = new Panel();
        slot.CustomMinimumSize = new Vector2(SlotSize, SlotSize);
        slot.Name = $"Slot_{index}";

        var style = new StyleBoxFlat
        {
            BgColor = SlotBg,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            BorderColor = SlotBorder,
            BorderWidthBottom = 1,
            BorderWidthTop = 1,
            BorderWidthLeft = 1,
            BorderWidthRight = 1
        };
        slot.AddThemeStyleboxOverride("panel", style);

        // Item icon placeholder (ColorRect since we don't have real textures)
        var icon = new ColorRect();
        icon.Name = "Icon";
        icon.Size = new Vector2(40, 40);
        icon.Position = new Vector2(12, 8);
        icon.Color = Colors.Transparent;
        slot.AddChild(icon);

        // Quantity label
        var qtyLabel = new Label();
        qtyLabel.Name = "Quantity";
        qtyLabel.Position = new Vector2(SlotSize - 20, SlotSize - 20);
        qtyLabel.AddThemeFontSizeOverride("font_size", 11);
        qtyLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.8f, 0.9f));
        qtyLabel.Visible = false;
        slot.AddChild(qtyLabel);

        // Item name label (small, inside slot)
        var nameLabel = new Label();
        nameLabel.Name = "ItemName";
        nameLabel.Position = new Vector2(4, 48);
        nameLabel.Size = new Vector2(SlotSize - 8, 14);
        nameLabel.AddThemeFontSizeOverride("font_size", 9);
        nameLabel.AddThemeColorOverride("font_color", new Color(0.6f, 0.65f, 0.75f));
        nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
        nameLabel.ClipText = true;
        slot.AddChild(nameLabel);

        // Rarity bar
        var rarityBar = new ColorRect();
        rarityBar.Name = "RarityBar";
        rarityBar.Position = new Vector2(0, 0);
        rarityBar.Size = new Vector2(SlotSize, 2);
        rarityBar.Color = Colors.Transparent;
        slot.AddChild(rarityBar);

        // Mouse interaction
        slot.MouseEntered += () => OnSlotHoverEnter(index, slot);
        slot.MouseExited += () => OnSlotHoverExit(index, slot);
        slot.GuiInput += (ev) => OnSlotInput(ev, index);

        RefreshSlot(index);
        return slot;
    }

    private void RefreshSlot(int index)
    {
        if (_grid == null || index >= _grid.GetChildCount()) return;
        var slotPanel = _grid.GetChild<Panel>(index);
        var icon = slotPanel.GetNode<ColorRect>("Icon");
        var qty = slotPanel.GetNode<Label>("Quantity");
        var nameLabel = slotPanel.GetNode<Label>("ItemName");
        var rarityBar = slotPanel.GetNode<ColorRect>("RarityBar");

        var slotData = _inventory.GetSlot(index);

        if (slotData != null)
        {
            icon.Color = slotData.Item.RarityColor.Lerp(Colors.White, 0.2f);
            nameLabel.Text = slotData.Item.DisplayName;
            rarityBar.Color = slotData.Item.RarityColor;

            if (slotData.Quantity > 1)
            {
                qty.Text = slotData.Quantity.ToString();
                qty.Visible = true;
            }
            else
            {
                qty.Visible = false;
            }
        }
        else
        {
            icon.Color = Colors.Transparent;
            nameLabel.Text = "";
            qty.Visible = false;
            rarityBar.Color = Colors.Transparent;
        }
    }

    private void OnSlotChanged(int index) => RefreshSlot(index);

    #region Hover & Tooltip

    private void OnSlotHoverEnter(int index, Panel slot)
    {
        var style = (slot.GetThemeStylebox("panel") as StyleBoxFlat).Duplicate() as StyleBoxFlat;
        style.BgColor = SlotHover;
        slot.AddThemeStyleboxOverride("panel", style);

        var slotData = _inventory.GetSlot(index);
        if (slotData != null)
            ShowTooltip(slotData);
    }

    private void OnSlotHoverExit(int index, Panel slot)
    {
        var style = (slot.GetThemeStylebox("panel") as StyleBoxFlat).Duplicate() as StyleBoxFlat;
        style.BgColor = SlotBg;
        slot.AddThemeStyleboxOverride("panel", style);
        HideTooltip();
    }

    private void BuildTooltip()
    {
        _tooltip = new PanelContainer();
        _tooltip.Visible = false;
        _tooltip.ZIndex = 100;

        var style = new StyleBoxFlat
        {
            BgColor = new Color(0.06f, 0.06f, 0.1f, 0.95f),
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8,
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            ContentMarginLeft = 12,
            ContentMarginRight = 12,
            ContentMarginTop = 8,
            ContentMarginBottom = 8,
            BorderColor = new Color(0.3f, 0.35f, 0.5f),
            BorderWidthBottom = 1, BorderWidthTop = 1,
            BorderWidthLeft = 1, BorderWidthRight = 1
        };
        _tooltip.AddThemeStyleboxOverride("panel", style);

        var vbox = new VBoxContainer();
        vbox.AddThemeConstantOverride("separation", 4);

        _tooltipName = new Label();
        _tooltipName.AddThemeFontSizeOverride("font_size", 14);
        vbox.AddChild(_tooltipName);

        _tooltipType = new Label();
        _tooltipType.AddThemeFontSizeOverride("font_size", 10);
        _tooltipType.AddThemeColorOverride("font_color", new Color(0.5f, 0.55f, 0.7f));
        vbox.AddChild(_tooltipType);

        vbox.AddChild(new HSeparator());

        _tooltipDesc = new Label();
        _tooltipDesc.AddThemeFontSizeOverride("font_size", 12);
        _tooltipDesc.AddThemeColorOverride("font_color", new Color(0.65f, 0.65f, 0.75f));
        _tooltipDesc.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _tooltipDesc.CustomMinimumSize = new Vector2(200, 0);
        vbox.AddChild(_tooltipDesc);

        _tooltip.AddChild(vbox);
        AddChild(_tooltip);
    }

    private void ShowTooltip(Inventory.SlotData data)
    {
        _tooltipName.Text = data.Item.DisplayName;
        _tooltipName.AddThemeColorOverride("font_color", data.Item.RarityColor.Lerp(Colors.White, 0.4f));
        _tooltipType.Text = data.Item.ItemType.ToUpper();
        _tooltipDesc.Text = data.Item.Description;
        _tooltip.Visible = true;
    }

    private void HideTooltip() => _tooltip.Visible = false;

    public override void _Process(double delta)
    {
        if (_tooltip.Visible)
            _tooltip.GlobalPosition = GetGlobalMousePosition() + new Vector2(16, 16);
    }

    #endregion

    #region Drag & Drop

    private void OnSlotInput(InputEvent ev, int index)
    {
        if (ev is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            if (mb.Pressed)
            {
                if (_inventory.GetSlot(index) != null)
                    _dragFromSlot = index;
            }
            else if (_dragFromSlot >= 0 && _dragFromSlot != index)
            {
                _inventory.SwapSlots(_dragFromSlot, index);
                _dragFromSlot = -1;
            }
            else
            {
                _dragFromSlot = -1;
            }
        }
    }

    #endregion
}
