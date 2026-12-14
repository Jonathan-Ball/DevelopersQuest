using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Desktop.UI.Screens.Overlays;
using Raylib_cs;

namespace DevelopersQuest.Desktop.UI.Screens
{
    /// <summary>
    /// Read-only inventory (v1): character info on the left, item list in the middle,
    /// details of the selected item on the right, Back at the bottom.
    /// Equipping comes later, once Core has the rules for it.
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
        private const float ColumnBottom = 930f;     // no bottom button any more, so the columns run lower

        private const float LeftX = 230f;        // character column
        private const float LeftWidth = 360f;
        private const float MiddleX = 660f;      // item list column
        private const float MiddleWidth = 560f;
        private const float RightX = 1290f;      // details column
        private const float RightWidth = 400f;

        // × close button in the panel's top-right corner (same size/inset as OverlayScreen's).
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

        public CharacterInventoryScreen(ScreenStack stack, UiTheme theme, Player player)
        {
            _stack = stack;
            _theme = theme;
            _player = player;

            _itemList = new SelectableList<InventoryItem>(
                theme,
                labelFor: entry => entry.Item.Name ?? "Unnamed item",
                colorFor: entry => theme.ForRarity(entry.Item.Rarity),
                rightTextFor: entry => entry.Quantity > 1 ? $"x{entry.Quantity}" : null)
            {
                Bounds = new Rectangle(MiddleX, ColumnTop, MiddleWidth, ColumnBottom - ColumnTop),
                RowHeight = 50f,
                FontSize = 34f
            };

            // Double-click an item = open the inspect window over this screen.
            _itemList.ItemActivated += entry => _stack.Push(new ItemInspectionOverlay(entry, _stack, _theme));

            _closeButton = new Button(CloseButtonBounds, "×", theme) { ShowHoverMarks = false };
            _closeButton.Clicked += () => _stack.Pop();
        }

        // Refresh the list whenever the screen becomes active - the inventory may have changed meanwhile.
        public override void OnEnter() => _itemList.SetItems(_player.Inventory.Items);
        public override void OnResume() => _itemList.SetItems(_player.Inventory.Items);

        public override void Update(GameTime gameTime, MouseInputSnapshot mouseInput)
        {
            _itemList.Update(gameTime, mouseInput);
            _closeButton.Update(mouseInput);
        }

        public override void Render()
        {
            _theme.DrawPanel(PanelBounds);

            // Title + gold rule
            _theme.DrawTextCentred("Inventory", CentreX, TitleY, 64f, _theme.Rubric, TextStyle.Title);
            Raylib.DrawLineEx(new(CentreX - 220f, RuleY), new(CentreX + 220f, RuleY), 2f, _theme.GoldLeaf);

            // Column headers + faint dividers
            DrawHeader("Character", LeftX);
            DrawHeader("Items", MiddleX);
            DrawHeader("Details", RightX);
            DrawDivider(MiddleX - 40f);
            DrawDivider(RightX - 40f);

            RenderCharacter();
            _itemList.Render();
            RenderDetails();

            _closeButton.Render();
        }

        // --- Columns ----------------------------------------------------------------------

        private void RenderCharacter()
        {
            float y = ColumnTop;

            _theme.DrawText(_player.Name, new(LeftX, y), 48f, _theme.Ink, TextStyle.Title);
            y += 80f;

            DrawStat("Level", _player.Level.ToString(), y); y += 50f;
            DrawStat("Health", $"{_player.CurrentHealth} / {_player.MaxHealth}", y); y += 50f;

            double carried = CarriedWeight();
            bool overloaded = carried > _player.CarryCapacity;
            DrawStat("Carrying", $"{carried:0.0} / {_player.CarryCapacity:0.0} kg", y,
                overloaded ? _theme.Rubric : _theme.Ink);
        }

        private void RenderDetails()
        {
            InventoryItem? entry = _itemList.SelectedItem;
            if (entry is null)
            {
                _theme.DrawText("Select an item", new(RightX, ColumnTop), 32f, _theme.InkFaded);
                return;
            }

            Item item = entry.Item;
            float y = ColumnTop;

            // Name in its rarity ink, then rarity + kind underneath.
            _theme.DrawTextWrapped(item.Name ?? "Unnamed item",
                new Rectangle(RightX, y, RightWidth, 110f), 44f, _theme.ForRarity(item.Rarity), TextStyle.Title);
            y += 110f;

            _theme.DrawText($"{item.Rarity} {KindOf(item)}", new(RightX, y), 30f, _theme.InkFaded);
            y += 60f;

            if (!string.IsNullOrWhiteSpace(item.Description))
                _theme.DrawTextWrapped(item.Description, new Rectangle(RightX, y, RightWidth, 220f), 32f, _theme.Ink);

            // Facts pinned to the bottom of the column.
            float factsY = ColumnBottom - 150f;
            DrawFact("Weight", $"{item.Weight:0.0} kg", factsY);
            DrawFact("Value", $"{item.Value} gold", factsY + 45f);
            if (entry.Quantity > 1)
                DrawFact("Quantity", entry.Quantity.ToString(), factsY + 90f);
        }

        // --- Small drawing helpers ------------------------------------------------------

        private void DrawHeader(string text, float x) =>
            _theme.DrawText(text, new(x, HeaderY), 30f, _theme.GoldLeaf, TextStyle.Title);

        private void DrawDivider(float x) =>
            Raylib.DrawLineEx(new(x, HeaderY), new(x, ColumnBottom), 1f, _theme.HoverBand);

        private void DrawStat(string label, string value, float y, Color? valueColor = null)
        {
            _theme.DrawText(label, new(LeftX, y), 32f, _theme.InkFaded);
            float width = _theme.MeasureText(value, 32f).X;
            _theme.DrawText(value, new(LeftX + LeftWidth - width, y), 32f, valueColor ?? _theme.Ink);
        }

        private void DrawFact(string label, string value, float y)
        {
            _theme.DrawText(label, new(RightX, y), 30f, _theme.InkFaded);
            float width = _theme.MeasureText(value, 30f).X;
            _theme.DrawText(value, new(RightX + RightWidth - width, y), 30f, _theme.Ink);
        }

        // --- Data helpers (read-only views of Core data) -----------------------------------

        private double CarriedWeight() =>
            _player.Inventory.Items.Sum(entry => entry.Item.Weight * entry.Quantity);

        // Weapon / Armor / Consumable... from the item's class name.
        private static string KindOf(Item item) => item.GetType().Name;
    }
}
