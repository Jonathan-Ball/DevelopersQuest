using System.Numerics;
using DevelopersQuest.Desktop.UI.Screens;
using Raylib_cs;

namespace DevelopersQuest.Desktop.UI
{
    /// <summary>
    /// A clickable list of rows. Generic: T can be anything (inventory items, characters, save games...).
    /// The owner says how to show a T by passing small functions for its label, colour and right-hand text.
    /// Selection works like Button: it changes on release, on the same row the press started on.
    /// </summary>
    public sealed class SelectableList<T>
    {
        private readonly UiTheme _theme;
        private readonly Func<T, string> _labelFor;
        private readonly Func<T, Color> _colorFor;
        private readonly Func<T, string?>? _rightTextFor;

        /// <summary>Two clicks on the same row within this time count as a double-click.</summary>
        private const float DoubleClickSeconds = 0.35f;

        private IReadOnlyList<T> _items = [];
        private int _hoveredIndex = -1;
        private int _pressedIndex = -1;

        // Remembers the previous click, to detect a second one on the same row soon after.
        private int _lastClickIndex = -1;
        private float _lastClickTime;

        public Rectangle Bounds { get; set; }
        public float RowHeight { get; set; } = 52f;
        public float FontSize { get; set; } = 36f;

        public int SelectedIndex { get; private set; } = -1;

        /// <summary>The selected item, or default (null for classes) if nothing is selected.</summary>
        public T? SelectedItem =>
            SelectedIndex >= 0 && SelectedIndex < _items.Count ? _items[SelectedIndex] : default;

        /// <summary>Raised when the user selects a different row.</summary>
        public event Action<T>? SelectionChanged;

        /// <summary>Raised when the user double-clicks a row ("open"/"use" this item).</summary>
        public event Action<T>? ItemActivated;

        public SelectableList(
            UiTheme theme,
            Func<T, string> labelFor,
            Func<T, Color> colorFor,
            Func<T, string?>? rightTextFor = null)
        {
            _theme = theme;
            _labelFor = labelFor;
            _colorFor = colorFor;
            _rightTextFor = rightTextFor;
        }

        /// <summary>Replaces the rows. Keeps the selection if still valid, otherwise selects the first row.</summary>
        public void SetItems(IReadOnlyList<T> items)
        {
            _items = items;
            if (SelectedIndex < 0 || SelectedIndex >= _items.Count)
                SelectedIndex = _items.Count > 0 ? 0 : -1;
        }

        public void Update(GameTime gameTime, MouseInputSnapshot mouse)
        {
            _hoveredIndex = RowAt(mouse.Position);

            if (mouse.ButtonPressed)
                _pressedIndex = _hoveredIndex;

            if (mouse.ButtonReleased)
            {
                // A "click" = pressed and released on the same row.
                if (_hoveredIndex >= 0 && _hoveredIndex == _pressedIndex)
                    HandleClick(_hoveredIndex, gameTime.TotalTime);

                _pressedIndex = -1;
            }
        }

        private void HandleClick(int index, float now)
        {
            // Every click selects the row (if it isn't already).
            if (index != SelectedIndex)
            {
                SelectedIndex = index;
                SelectionChanged?.Invoke(_items[index]);
            }

            // Second click on the same row, quickly enough = double-click.
            bool isDoubleClick = index == _lastClickIndex && now - _lastClickTime <= DoubleClickSeconds;

            if (isDoubleClick)
            {
                ItemActivated?.Invoke(_items[index]);
                _lastClickIndex = -1;   // reset, so a triple-click doesn't count as two double-clicks
            }
            else
            {
                _lastClickIndex = index;
                _lastClickTime = now;
            }
        }

        public void Render()
        {
            int visibleRows = Math.Min(_items.Count, VisibleRowCount);

            for (int i = 0; i < visibleRows; i++)
            {
                var row = new Rectangle(Bounds.X, Bounds.Y + i * RowHeight, Bounds.Width, RowHeight);

                if (i == SelectedIndex)
                    Raylib.DrawRectangleRec(row, _theme.SelectionBand);
                else if (i == _hoveredIndex)
                    Raylib.DrawRectangleRec(row, _theme.HoverBand);

                T item = _items[i];
                float textY = row.Y + (RowHeight - FontSize) / 2f;

                string label = i == SelectedIndex ? $"» {_labelFor(item)}" : _labelFor(item);
                _theme.DrawText(label, new Vector2(row.X + 12f, textY), FontSize, _colorFor(item));

                string? right = _rightTextFor?.Invoke(item);
                if (!string.IsNullOrEmpty(right))
                {
                    float width = _theme.MeasureText(right, FontSize).X;
                    _theme.DrawText(right, new Vector2(row.X + row.Width - width - 12f, textY), FontSize, _theme.InkFaded);
                }
            }

            // TODO: scrolling once lists get longer than the area (needs mouse wheel in MouseInputSnapshot).
        }

        private int VisibleRowCount => (int)(Bounds.Height / RowHeight);

        private int RowAt(Vector2 point)
        {
            if (!Raylib.CheckCollisionPointRec(point, Bounds)) return -1;

            int index = (int)((point.Y - Bounds.Y) / RowHeight);
            return index < Math.Min(_items.Count, VisibleRowCount) ? index : -1;
        }
    }
}
