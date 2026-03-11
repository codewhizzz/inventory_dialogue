using Godot;
using System;

namespace InventoryDialogueSystem;

/// <summary>
/// Dialogue box UI with typewriter text reveal, speaker name/portrait,
/// and branching choice buttons.
/// </summary>
public partial class DialogueUI : Control
{
    [Signal] public delegate void DialogueEndedEventHandler();
    [Signal] public delegate void ChoiceMadeEventHandler(string choiceTarget);

    [Export] public float TypewriterSpeed { get; set; } = 40f; // chars per second
    [Export] public float FastTypewriterSpeed { get; set; } = 120f;

    private DialogueTree _tree;
    private DialogueNode _currentNode;

    private PanelContainer _panel;
    private Label _speakerLabel;
    private RichTextLabel _textLabel;
    private VBoxContainer _choicesContainer;
    private TextureRect _continueIndicator;

    private string _fullText = "";
    private float _charIndex;
    private bool _isRevealing;
    private bool _isFastForward;
    private bool _isActive;

    public override void _Ready()
    {
        BuildUI();
        Visible = false;
    }

    public void StartDialogue(DialogueTree tree)
    {
        _tree = tree;
        _isActive = true;
        Visible = true;
        ShowNode(tree.GetStart());
    }

    public void EndDialogue()
    {
        _isActive = false;
        Visible = false;
        EmitSignal(SignalName.DialogueEnded);
    }

    private void ShowNode(DialogueNode node)
    {
        if (node == null)
        {
            EndDialogue();
            return;
        }

        _currentNode = node;
        _speakerLabel.Text = node.Speaker;
        _speakerLabel.AddThemeColorOverride("font_color", node.SpeakerColor);
        _fullText = node.Text;
        _charIndex = 0;
        _isRevealing = true;
        _isFastForward = false;
        _textLabel.Text = "";

        // Hide choices until text fully revealed
        ClearChoices();

        if (_continueIndicator != null)
            _continueIndicator.Visible = false;
    }

    public override void _Process(double delta)
    {
        if (!_isActive) return;

        // Typewriter effect
        if (_isRevealing)
        {
            float speed = _isFastForward ? FastTypewriterSpeed : TypewriterSpeed;
            _charIndex += speed * (float)delta;

            int visibleChars = Mathf.Min((int)_charIndex, _fullText.Length);
            _textLabel.Text = _fullText[..visibleChars];

            if (visibleChars >= _fullText.Length)
            {
                _isRevealing = false;
                OnTextFullyRevealed();
            }
        }

        // Input handling
        if (Input.IsActionJustPressed("advance_dialogue") || Input.IsActionJustPressed("interact"))
        {
            if (_isRevealing)
            {
                // Fast-forward text
                _isFastForward = true;
            }
            else if (!_currentNode.HasChoices)
            {
                // Advance to next node
                if (string.IsNullOrEmpty(_currentNode.NextId))
                    EndDialogue();
                else
                    ShowNode(_tree.GetNode(_currentNode.NextId));
            }
        }
    }

    private void OnTextFullyRevealed()
    {
        if (_currentNode.HasChoices)
            ShowChoices();
        else if (_continueIndicator != null)
            _continueIndicator.Visible = true;
    }

    private void ShowChoices()
    {
        ClearChoices();

        for (int i = 0; i < _currentNode.ChoiceTexts.Length; i++)
        {
            int idx = i; // capture for lambda
            var btn = new Button();
            btn.Text = $"  {_currentNode.ChoiceTexts[i]}";
            btn.Alignment = HorizontalAlignment.Left;

            var btnStyle = new StyleBoxFlat
            {
                BgColor = new Color(0.1f, 0.12f, 0.18f),
                CornerRadiusBottomLeft = 6, CornerRadiusBottomRight = 6,
                CornerRadiusTopLeft = 6, CornerRadiusTopRight = 6,
                ContentMarginLeft = 12, ContentMarginRight = 12,
                ContentMarginTop = 8, ContentMarginBottom = 8,
                BorderColor = new Color(0.25f, 0.28f, 0.4f),
                BorderWidthBottom = 1, BorderWidthTop = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1
            };
            var btnHover = btnStyle.Duplicate() as StyleBoxFlat;
            btnHover.BgColor = new Color(0.16f, 0.2f, 0.3f);
            btnHover.BorderColor = new Color(0.35f, 0.5f, 0.8f);

            btn.AddThemeStyleboxOverride("normal", btnStyle);
            btn.AddThemeStyleboxOverride("hover", btnHover);
            btn.AddThemeStyleboxOverride("pressed", btnHover);
            btn.AddThemeFontSizeOverride("font_size", 13);
            btn.AddThemeColorOverride("font_color", new Color(0.75f, 0.8f, 0.9f));
            btn.AddThemeColorOverride("font_hover_color", new Color(0.9f, 0.92f, 1f));

            btn.Pressed += () => OnChoiceSelected(idx);

            _choicesContainer.AddChild(btn);
        }
    }

    private void OnChoiceSelected(int index)
    {
        if (index >= _currentNode.ChoiceTargets.Length) return;
        string target = _currentNode.ChoiceTargets[index];
        EmitSignal(SignalName.ChoiceMade, target);
        ShowNode(_tree.GetNode(target));
    }

    private void ClearChoices()
    {
        foreach (var child in _choicesContainer.GetChildren())
            child.QueueFree();
    }

    #region UI Construction

    private void BuildUI()
    {
        AnchorLeft = 0; AnchorRight = 1;
        AnchorTop = 1; AnchorBottom = 1;
        OffsetTop = -220; OffsetBottom = -16;
        OffsetLeft = 16; OffsetRight = -16;
        GrowHorizontal = GrowDirection.Both;
        GrowVertical = GrowDirection.Begin;

        _panel = new PanelContainer();
        _panel.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        var panelStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.05f, 0.06f, 0.09f, 0.92f),
            CornerRadiusBottomLeft = 12, CornerRadiusBottomRight = 12,
            CornerRadiusTopLeft = 12, CornerRadiusTopRight = 12,
            ContentMarginLeft = 24, ContentMarginRight = 24,
            ContentMarginTop = 16, ContentMarginBottom = 16,
            BorderColor = new Color(0.2f, 0.24f, 0.36f),
            BorderWidthBottom = 1, BorderWidthTop = 1,
            BorderWidthLeft = 1, BorderWidthRight = 1
        };
        _panel.AddThemeStyleboxOverride("panel", panelStyle);

        var hbox = new HBoxContainer();
        hbox.AddThemeConstantOverride("separation", 20);

        // Left: dialogue text
        var textVbox = new VBoxContainer();
        textVbox.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        textVbox.AddThemeConstantOverride("separation", 8);

        _speakerLabel = new Label();
        _speakerLabel.AddThemeFontSizeOverride("font_size", 16);
        textVbox.AddChild(_speakerLabel);

        _textLabel = new RichTextLabel();
        _textLabel.BbcodeEnabled = true;
        _textLabel.SizeFlagsVertical = SizeFlags.ExpandFill;
        _textLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _textLabel.AddThemeFontSizeOverride("normal_font_size", 14);
        _textLabel.AddThemeColorOverride("default_color", new Color(0.8f, 0.82f, 0.9f));
        textVbox.AddChild(_textLabel);

        hbox.AddChild(textVbox);

        // Right: choices
        _choicesContainer = new VBoxContainer();
        _choicesContainer.CustomMinimumSize = new Vector2(280, 0);
        _choicesContainer.AddThemeConstantOverride("separation", 6);
        _choicesContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        hbox.AddChild(_choicesContainer);

        _panel.AddChild(hbox);
        AddChild(_panel);
    }

    #endregion
}
