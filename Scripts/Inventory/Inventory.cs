using Godot;
using System.Collections.Generic;

namespace InventoryDialogueSystem;

/// <summary>
/// Core inventory data model. Manages a fixed-size grid of item slots.
/// Emits signals on changes so the UI stays decoupled from data.
/// </summary>
public partial class Inventory : Node
{
    [Signal] public delegate void SlotChangedEventHandler(int slotIndex);
    [Signal] public delegate void ItemAddedEventHandler(string itemId, int slotIndex);
    [Signal] public delegate void ItemRemovedEventHandler(string itemId, int slotIndex);

    [Export] public int SlotCount { get; set; } = 20;

    public record SlotData(ItemData Item, int Quantity);

    private readonly Dictionary<int, SlotData> _slots = new();

    public SlotData GetSlot(int index) => _slots.GetValueOrDefault(index);

    /// <summary>
    /// Adds an item to the inventory. Tries to stack first, then finds empty slot.
    /// Returns true if the item was added successfully.
    /// </summary>
    public bool AddItem(ItemData item, int quantity = 1)
    {
        // Try stacking on existing slot
        foreach (var (idx, slot) in _slots)
        {
            if (slot.Item.Id == item.Id && slot.Quantity < item.MaxStack)
            {
                int canAdd = Mathf.Min(quantity, item.MaxStack - slot.Quantity);
                _slots[idx] = slot with { Quantity = slot.Quantity + canAdd };
                EmitSignal(SignalName.SlotChanged, idx);
                EmitSignal(SignalName.ItemAdded, item.Id, idx);
                quantity -= canAdd;
                if (quantity <= 0) return true;
            }
        }

        // Find empty slot
        for (int i = 0; i < SlotCount; i++)
        {
            if (!_slots.ContainsKey(i))
            {
                int canAdd = Mathf.Min(quantity, item.MaxStack);
                _slots[i] = new SlotData(item, canAdd);
                EmitSignal(SignalName.SlotChanged, i);
                EmitSignal(SignalName.ItemAdded, item.Id, i);
                quantity -= canAdd;
                if (quantity <= 0) return true;
            }
        }

        return quantity <= 0; // false if inventory full
    }

    /// <summary>
    /// Removes an item from a specific slot. Returns the removed item data.
    /// </summary>
    public ItemData RemoveItem(int slotIndex, int quantity = 1)
    {
        if (!_slots.TryGetValue(slotIndex, out var slot)) return null;

        var item = slot.Item;
        int newQty = slot.Quantity - quantity;

        if (newQty <= 0)
            _slots.Remove(slotIndex);
        else
            _slots[slotIndex] = slot with { Quantity = newQty };

        EmitSignal(SignalName.SlotChanged, slotIndex);
        EmitSignal(SignalName.ItemRemoved, item.Id, slotIndex);
        return item;
    }

    /// <summary>
    /// Swaps items between two slots (used for drag-and-drop).
    /// </summary>
    public void SwapSlots(int fromIndex, int toIndex)
    {
        var fromSlot = _slots.GetValueOrDefault(fromIndex);
        var toSlot = _slots.GetValueOrDefault(toIndex);

        if (fromSlot != null) _slots[toIndex] = fromSlot;
        else _slots.Remove(toIndex);

        if (toSlot != null) _slots[fromIndex] = toSlot;
        else _slots.Remove(fromIndex);

        EmitSignal(SignalName.SlotChanged, fromIndex);
        EmitSignal(SignalName.SlotChanged, toIndex);
    }

    /// <summary>
    /// Clears the entire inventory.
    /// </summary>
    public void Clear()
    {
        var indices = new List<int>(_slots.Keys);
        _slots.Clear();
        foreach (int idx in indices)
            EmitSignal(SignalName.SlotChanged, idx);
    }
}
