using Godot;
using System.Collections.Generic;

namespace InventoryDialogueSystem;

/// <summary>
/// A single dialogue node in a conversation tree.
/// </summary>
[GlobalClass]
public partial class DialogueNode : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string Speaker { get; set; } = "";
    [Export] public Color SpeakerColor { get; set; } = Colors.White;
    [Export(PropertyHint.MultilineText)] public string Text { get; set; } = "";
    [Export] public string[] ChoiceTexts { get; set; } = System.Array.Empty<string>();
    [Export] public string[] ChoiceTargets { get; set; } = System.Array.Empty<string>();
    [Export] public string NextId { get; set; } = ""; // For linear progression (no choices)

    public bool HasChoices => ChoiceTexts.Length > 0;
}

/// <summary>
/// A full dialogue tree — a collection of DialogueNodes keyed by ID.
/// </summary>
[GlobalClass]
public partial class DialogueTree : Resource
{
    [Export] public string StartNodeId { get; set; } = "start";
    [Export] public DialogueNode[] Nodes { get; set; } = System.Array.Empty<DialogueNode>();

    private Dictionary<string, DialogueNode> _lookup;

    public DialogueNode GetNode(string id)
    {
        if (_lookup == null)
        {
            _lookup = new Dictionary<string, DialogueNode>();
            foreach (var node in Nodes)
                _lookup[node.Id] = node;
        }
        return _lookup.GetValueOrDefault(id);
    }

    public DialogueNode GetStart() => GetNode(StartNodeId);

    /// <summary>
    /// Factory: build a dialogue tree in code for the demo.
    /// </summary>
    public static DialogueTree CreateDemo()
    {
        var npcColor = new Color(0.4f, 0.75f, 0.95f);
        var playerColor = new Color(0.9f, 0.85f, 0.5f);

        var tree = new DialogueTree { StartNodeId = "start" };
        tree.Nodes = new[]
        {
            new DialogueNode
            {
                Id = "start", Speaker = "Merchant", SpeakerColor = npcColor,
                Text = "Welcome, traveler! I haven't seen your face around these parts. Looking to trade, or just passing through?",
                ChoiceTexts = new[] { "Show me what you've got.", "Just looking around.", "Who are you?" },
                ChoiceTargets = new[] { "trade", "browse", "who" }
            },
            new DialogueNode
            {
                Id = "trade", Speaker = "Merchant", SpeakerColor = npcColor,
                Text = "A customer with purpose! I've got rare materials, enchanted equipment, and a few... special items. Take your pick from the inventory below.",
                NextId = ""
            },
            new DialogueNode
            {
                Id = "browse", Speaker = "Merchant", SpeakerColor = npcColor,
                Text = "No pressure. But if anything catches your eye, don't hesitate. These goods don't stay on the shelf long.",
                ChoiceTexts = new[] { "Actually, let me see your wares.", "I'll keep that in mind." },
                ChoiceTargets = new[] { "trade", "goodbye" }
            },
            new DialogueNode
            {
                Id = "who", Speaker = "Merchant", SpeakerColor = npcColor,
                Text = "Name's Vex. Been running this shop since before the Collapse. Most merchants fled — I stayed. Somebody has to keep the supply lines open, right?",
                ChoiceTexts = new[] { "The Collapse?", "Fair enough. Show me your goods." },
                ChoiceTargets = new[] { "lore", "trade" }
            },
            new DialogueNode
            {
                Id = "lore", Speaker = "Vex", SpeakerColor = npcColor,
                Text = "You don't know? The rift that tore through the eastern highlands five years back. Changed everything. Magic surged, creatures mutated... and trade routes got real dangerous.",
                ChoiceTexts = new[] { "Sounds rough.", "What kind of creatures?" },
                ChoiceTargets = new[] { "rough", "creatures" }
            },
            new DialogueNode
            {
                Id = "rough", Speaker = "Player", SpeakerColor = playerColor,
                Text = "...",
                NextId = "rough2"
            },
            new DialogueNode
            {
                Id = "rough2", Speaker = "Vex", SpeakerColor = npcColor,
                Text = "It is what it is. But hey — that's why adventurers like you are good for business. Need supplies?",
                ChoiceTexts = new[] { "Show me.", "Not right now." },
                ChoiceTargets = new[] { "trade", "goodbye" }
            },
            new DialogueNode
            {
                Id = "creatures", Speaker = "Vex", SpeakerColor = npcColor,
                Text = "Shade wolves, crystal spiders, and worse. The highlands are crawling with them. If you're headed that way, you'll want better gear than what you've got.",
                ChoiceTexts = new[] { "Sell me something useful.", "I can handle myself." },
                ChoiceTargets = new[] { "trade", "goodbye" }
            },
            new DialogueNode
            {
                Id = "goodbye", Speaker = "Vex", SpeakerColor = npcColor,
                Text = "Safe travels, friend. You know where to find me.",
                NextId = ""
            }
        };
        return tree;
    }
}
