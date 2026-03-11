# 📦 Inventory & Dialogue System — Godot 4.x (C#)

A modular inventory grid with drag-and-drop, item tooltips, and a branching dialogue system with typewriter text reveal. Designed as reusable game infrastructure for RPGs, adventure games, or any project needing UI systems.

![Godot 4.x](https://img.shields.io/badge/Godot-4.2-478CBF?logo=godotengine&logoColor=white)
![C#](https://img.shields.io/badge/C%23-.NET%206-512BD4?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green)

---

## Features

### Inventory System
- **Fixed-size grid** with configurable slot count and column layout
- **Drag-and-drop** slot swapping via click interactions
- **Auto-stacking** — items stack up to configurable max before filling new slots
- **Hover tooltips** — item name, rarity, type, and description follow the cursor
- **Rarity color coding** — visual rarity bar per slot (Common → Legendary)
- **Signal-driven architecture** — UI automatically updates when data changes
- **`ItemData` Resource class** — items defined as `.tres` files or created in code

### Dialogue System
- **Branching dialogue trees** — support for linear sequences and player choices
- **Typewriter text reveal** — configurable speed with fast-forward on input
- **Speaker names with color coding** — different colors per character
- **Choice buttons** — styled, hoverable buttons that branch the conversation
- **`DialogueTree` / `DialogueNode` Resources** — data-driven, editor-friendly
- **Signals** — `DialogueEnded` and `ChoiceMade` for game logic integration

### Demo Scene
- Pre-populated inventory with 8 items across 5 rarity tiers
- Full branching dialogue with a merchant NPC (multiple paths and lore)
- Both systems running together in a single scene

---

## Controls

| Action            | Key        |
|-------------------|------------|
| Toggle Inventory  | I or Tab   |
| Advance Dialogue  | Space      |
| Interact          | E          |
| Drag Items        | Click + Release on target slot |

---

## Project Structure

```
├── Scenes/
│   └── Main.tscn
├── Scripts/
│   ├── DemoController.cs          # Wires everything together
│   ├── Inventory/
│   │   ├── ItemData.cs            # Item resource definition
│   │   ├── Inventory.cs           # Data model with signals
│   │   └── InventoryUI.cs         # Grid renderer + tooltips + drag-drop
│   └── Dialogue/
│       ├── DialogueData.cs        # DialogueNode + DialogueTree resources
│       └── DialogueUI.cs          # Typewriter + choices UI
├── project.godot
└── InventoryDialogueSystem.csproj
```

---

## Architecture

### Inventory
Data and UI are fully decoupled:

```
ItemData (Resource)  →  Inventory (Node, data model)  →  InventoryUI (Control, renderer)
                              ↕ signals
                        Game Logic
```

### Dialogue
Conversation flow is data-driven:

```
DialogueTree (Resource)
  └── DialogueNode[]
        ├── Speaker, Text
        ├── NextId (linear)
        └── ChoiceTexts[] + ChoiceTargets[] (branching)

DialogueUI reads the tree node-by-node and emits signals on completion.
```

---

## Extending

**Add new items**: Create `ItemData.tres` resources in the editor, or use `ItemData.Create()` in code.

**Add new dialogue**: Build `DialogueTree` resources with `DialogueNode` arrays. Each node has an `Id`, and choices link to other node IDs.

**Connect to gameplay**: Listen for `Inventory.ItemAdded`, `Inventory.ItemRemoved`, `DialogueUI.DialogueEnded`, and `DialogueUI.ChoiceMade` signals.

---

## License

MIT — use freely in your projects.
