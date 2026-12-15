using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Core.Extensions;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;
using DevelopersQuest.Desktop.UI.Screens.Overlays;
using Raylib_cs;

namespace DevelopersQuest.Desktop.UI.Screens
{
    /// <summary>
    /// Inventory: character sheet on the left, item list in the middle, details of the selected item on the right.
    /// Equipping from this screen comes next.
    /// </summary>
    public sealed class CharacterInventoryScreen : Screen
    {
        // --- Layout (1920x1080) -------------------------------------------------------
        private const float CentreX = UiLayer.DesignWidth / 2f;
        private static readonly Rectangle PanelBounds = new(160, 90, 1600, 900);

        private const float TitleY = 125f;
        private const float RuleY = 215f;
        private const float HeaderY = 255f;
        private const float ColumnTop = 310f;
        private const float ColumnBottom = 930f;

        private const float LeftX = 230f;        // character column
        private const float LeftWidth = 360f;
        private const float MiddleX = 660f;      // item list column
        private const float MiddleWidth = 560f;
        private const float RightX = 1290f;      // details column
        private const float RightWidth = 400f;

        // Text sizes and spacing, in one place so the whole screen stays consistent.
        private const float BodySize = 32f;
        private const float SmallSize = 28f;
        private const float RowStep = 40f;
        private const float SectionGap = 14f;

        private const float CloseButtonSize = 64f;
        private const float CloseButtonInset = 20f;
        private static readonly Rectangle CloseButtonBounds = new(
            PanelBounds.X + PanelBounds.Width - CloseButtonSize - CloseButtonInset,
            PanelBounds.Y + CloseButtonInset,
            CloseButtonSize,
            CloseButtonSize);

        // --- State ------------------------------------------------------------------------
        private readonly ScreenStack _stack;
        private readonly UiTheme _theme;
        private readonly Player _player;
        private readonly SelectableList<InventoryItem> _itemList;
        private readonly Button _closeButton;

        // CombatEngine is stateless now, so one per screen is fine. (Later: pass it in.)
        private readonly CombatEngine _combatEngine = new();
        private CalculatedCharacterStats _stats = new();

        public CharacterInventoryScreen(ScreenStack stack, UiTheme theme, Player player)
        {
            _stack = stack;
            _theme = theme;
            _player = player;

            _itemList = new SelectableList<InventoryItem>(
                theme,
                labelFor: LabelFor,
                colorFor: entry => theme.ForRarity(entry.Item.Rarity),
                rightTextFor: entry => entry.Quantity > 1 ? $"x{entry.Quantity}" : null)
            {
                Bounds = new Rectangle(MiddleX, ColumnTop, MiddleWidth, ColumnBottom - ColumnTop),
                RowHeight = 50f,
                FontSize = 36f
            };

            _itemList.ItemActivated += OnItemActivated;

            _closeButton = new Button(CloseButtonBounds, "×", theme) { ShowHoverMarks = false };
            _closeButton.Clicked += () => _stack.Pop();
        }

        // Refresh list + stats whenever the screen becomes active - inventory or gear may have changed.
        public override void OnEnter() => Refresh();
        public override void OnResume() => Refresh();

        private void Refresh()
        {
            _itemList.SetItems(_player.Inventory.Items);
            _stats = _combatEngine.CalculateStats(_player);   // once here, not every frame
        }

        public override void Update(GameTime gameTime, MouseInputSnapshot mouseInput)
        {
            _itemList.Update(gameTime, mouseInput);
            _closeButton.Update(mouseInput);
        }

        public override void Render()
        {
            _theme.DrawPanel(PanelBounds);

            _theme.DrawTextCentred("Inventory", CentreX, TitleY, 64f, _theme.Rubric, TextStyle.Title);
            Raylib.DrawLineEx(new(CentreX - 220f, RuleY), new(CentreX + 220f, RuleY), 2f, _theme.GoldLeaf);

            DrawColumnHeader("Character", LeftX, LeftWidth);
            DrawColumnHeader("Items", MiddleX, MiddleWidth);
            DrawColumnHeader("Details", RightX, RightWidth);
            DrawDivider(MiddleX - 40f);
            DrawDivider(RightX - 40f);

            RenderCharacter();
            _itemList.Render();
            RenderDetails();

            _closeButton.Render();
        }

        // --- Left: character sheet ----------------------------------------------------------

        private void RenderCharacter()
        {
            float y = ColumnTop;

            _theme.DrawText(_player.Name, new(LeftX, y), 44f, _theme.Ink, TextStyle.Title);
            y += 64f;

            DrawRow("Level", _player.Level.ToString(), LeftX, LeftWidth, y); y += RowStep;
            DrawRow("Health", $"{_player.CurrentHealth} / {_stats.CombatStats.MaxHealth:0}", LeftX, LeftWidth, y); y += RowStep;

            double carried = CarriedWeight();
            bool overloaded = carried > _player.CarryCapacity;
            DrawRow("Carrying", $"{carried:0.0} / {_player.CarryCapacity:0.0} kg", LeftX, LeftWidth, y,
                overloaded ? _theme.Rubric : _theme.Ink);
            y += RowStep + SectionGap;

            // Attributes: two columns, three rows.
            y = DrawSectionHeader("Attributes", LeftX, LeftWidth, y);
            const float cellGap = 20f;
            float cellWidth = (LeftWidth - cellGap) / 2f;
            var attributes = Enum.GetValues<AttributeType>();

            for (int i = 0; i < attributes.Length; i++)
            {
                float x = LeftX + (i % 2) * (cellWidth + cellGap);
                float rowY = y + (i / 2) * RowStep;
                DrawAttribute(attributes[i], x, cellWidth, rowY);
            }
            y += (attributes.Length + 1) / 2 * RowStep + SectionGap;

            // Combat stats (Max Health is already in the Health row above).
            y = DrawSectionHeader("Combat", LeftX, LeftWidth, y);
            var combat = _stats.CombatStats;
            DrawRow("Attack", $"{combat.AttackDamage:0}", LeftX, LeftWidth, y); y += RowStep;
            DrawRow("Magic", $"{combat.MagicDamage:0}", LeftX, LeftWidth, y); y += RowStep;
            DrawRow("Armour", $"{combat.Armor:0}", LeftX, LeftWidth, y); y += RowStep;
            DrawRow("Magic Resist", $"{combat.MagicResistance:0}", LeftX, LeftWidth, y);
        }

        /// <summary>"Str   12 (+2)": total with gear, plus what the gear added.</summary>
        private void DrawAttribute(AttributeType attribute, float x, float width, float y)
        {
            double total = _stats.Attributes.TryGetValue(attribute, out var value) ? value : _player.BaseAttributes.GetValue(attribute);
            double bonus = total - _player.BaseAttributes.GetValue(attribute);

            string label = attribute.GetDescription()[..3];
            string text = bonus != 0 ? $"{total:0} ({bonus:+0;-0})" : $"{total:0}";

            DrawRow(label, text, x, width, y);
        }

        // --- Right: item details ------------------------------------------------------------

        private void RenderDetails()
        {
            InventoryItem? entry = _itemList.SelectedItem;
            if (entry is null)
            {
                _theme.DrawText("Select an item", new(RightX, ColumnTop), BodySize, _theme.InkFaded);
                return;
            }

            Item item = entry.Item;
            float y = ColumnTop;

            // Name (up to two lines) in its rarity ink.
            _theme.DrawTextWrapped(item.Name ?? "Unnamed item",
                new Rectangle(RightX, y, RightWidth, 100f), 44f, _theme.ForRarity(item.Rarity), TextStyle.Title);
            y += 100f;

            // "Legendary Weapon", and for uniques what it's built on.
            _theme.DrawText(ItemText.Subtitle(item), new(RightX, y), SmallSize, _theme.InkFaded);
            y += 36f;

            if (ItemText.BaseName(item) is { } baseName)
            {
                _theme.DrawText($"Base: {baseName}", new(RightX, y), SmallSize, _theme.InkFaded);
                y += 36f;
            }

            // Description: flavour first, max two lines.
            y += 10f;
            if (!string.IsNullOrWhiteSpace(item.Description))
            {
                _theme.DrawTextWrapped(item.Description, new Rectangle(RightX, y, RightWidth, 76f), SmallSize, _theme.Ink);
                y += 80f;
            }

            // Small gold ornament before the numbers.
            Raylib.DrawLineEx(new(RightX, y), new(RightX + 120f, y), 2f, _theme.GoldLeaf);
            y += 18f;

            // Facts are pinned to the bottom; stats fill the space above them.
            var facts = BuildFacts(entry);
            float factsTop = ColumnBottom - facts.Count * RowStep;

            foreach (var line in ItemText.BaseStatLines(item))
            {
                if (y + RowStep > factsTop - 10f) break;
                _theme.DrawText(line, new(RightX, y), BodySize, _theme.Ink, TextStyle.Title);
                y += RowStep;
            }

            foreach (var line in ItemText.BonusLines(item))
            {
                if (y + RowStep > factsTop - 10f) break;
                _theme.DrawText(line, new(RightX, y), BodySize, _theme.Ink);
                y += RowStep;
            }

            float factY = factsTop;
            foreach (var (label, value) in facts)
            {
                DrawRow(label, value, RightX, RightWidth, factY);
                factY += RowStep;
            }
        }

        private List<(string Label, string Value)> BuildFacts(InventoryItem entry)
        {
            var facts = new List<(string, string)>();

            if (entry.Item is EquipmentItem equipment && _player.Equipment.SlotOf(equipment) is { } slot)
                facts.Add(("Equipped", ItemText.SlotName(slot)));

            facts.Add(("Weight", $"{entry.Item.Weight:0.0} kg"));
            facts.Add(("Value", $"{entry.Item.Value} gold"));

            if (entry.Quantity > 1)
                facts.Add(("Quantity", entry.Quantity.ToString()));

            return facts;
        }

        // --- List label -----------------------------------------------------------------------

        /// <summary>"Iron Helmet [Head]" when equipped; colour stays rarity-only.</summary>
        private string LabelFor(InventoryItem entry)
        {
            string name = entry.Item.Name ?? "Unnamed item";

            return entry.Item is EquipmentItem equipment && _player.Equipment.SlotOf(equipment) is { } slot
                ? $"{name} [{ItemText.SlotName(slot)}]"
                : name;
        }

        // --- Small drawing helpers ------------------------------------------------------

        /// <summary>Column header: title font in scribe's red (gold was too faint on parchment).</summary>
        private void DrawColumnHeader(string text, float x, float width)
        {
            _theme.DrawText(text, new(x, HeaderY), 30f, _theme.Rubric, TextStyle.Title);
            Raylib.DrawLineEx(new(x, HeaderY + 38f), new(x + width, HeaderY + 38f), 1f, _theme.GoldLeaf);
        }

        /// <summary>Section header inside a column. Returns the y where the section's content starts.</summary>
        private float DrawSectionHeader(string text, float x, float width, float y)
        {
            _theme.DrawText(text, new(x, y), SmallSize, _theme.Rubric, TextStyle.Title);
            Raylib.DrawLineEx(new(x, y + 34f), new(x + width, y + 34f), 1f, _theme.GoldLeaf);
            return y + 44f;
        }

        private void DrawDivider(float x) =>
            Raylib.DrawLineEx(new(x, HeaderY), new(x, ColumnBottom), 1f, _theme.HoverBand);

        /// <summary>Label on the left in faded ink, value right-aligned in normal ink.</summary>
        private void DrawRow(string label, string value, float x, float width, float y, Color? valueColor = null)
        {
            _theme.DrawText(label, new(x, y), BodySize, _theme.InkFaded);
            float valueWidth = _theme.MeasureText(value, BodySize).X;
            _theme.DrawText(value, new(x + width - valueWidth, y), BodySize, valueColor ?? _theme.Ink);
        }

        // --- Data helpers ------------------------------------------------------------------

        private double CarriedWeight() => _player.Inventory.Items.Sum(entry => entry.Item.Weight * entry.Quantity);

        private void OnItemActivated(InventoryItem entry)
        {
            if (entry.Item is not EquipmentItem equipment)
            {
                _stack.Push(new ItemInspectionOverlay(entry, _stack, _theme));
                return;
            }

            if (_player.Equipment.SlotOf(equipment) is not null)
            {
                // Already worn: take it off.
                _player.Equipment.Unequip(equipment);
            }
            else
            {
                // Not worn: equip into the best slot (one-hander: free main hand, then off-hand, else replace main hand).
                var result = _player.Equip(entry);

                if (!result.Success)
                    Console.WriteLine($"Equip failed: {result.Error}");   // TODO: show on screen
            }

            // Gear changed, so the character sheet changes too.
            // The [Slot] tags in the list update by themselves - the labels are rebuilt every frame.
            _stats = _combatEngine.CalculateStats(_player);
        }
    }
}