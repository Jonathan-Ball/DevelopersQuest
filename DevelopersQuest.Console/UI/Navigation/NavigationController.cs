namespace DevelopersQuest.Console.UI.Navigation;

/// <summary>One item in the visible window, with its position in the full list.</summary>
public readonly record struct VisibleItem<T>(int Index, NavigationItem<T> Item, bool IsSelected);

public class NavigationController<T>
{
    private readonly List<NavigationItem<T>> _items;
    private int _visibleCount = int.MaxValue;

    public int SelectedIndex { get; private set; }

    /// <summary>Index of the first item in the window.</summary>
    public int ScrollOffset { get; private set; }

    /// <summary>Up on the first item goes to the last, and the other way round. Turn it off for long scrolling lists.</summary>
    public bool WrapAround { get; set; } = true;

    /// <summary>How many rows the list has room for. Unlimited until a screen sets it.</summary>
    public int VisibleCount
    {
        get => _visibleCount;
        set
        {
            _visibleCount = Math.Max(1, value);
            EnsureSelectedVisible();
        }
    }

    public NavigationItem<T>? SelectedItem => _items.Count == 0 ? null : _items[SelectedIndex];

    public IReadOnlyList<NavigationItem<T>> Items => _items;

    public bool HasMoreAbove => ScrollOffset > 0;
    public bool HasMoreBelow => _items.Count - ScrollOffset > _visibleCount;

    /// <summary>Only the items inside the window, each with its real index.</summary>
    public IEnumerable<VisibleItem<T>> VisibleItems
    {
        get
        {
            int end = (int)Math.Min((long)_items.Count, (long)ScrollOffset + _visibleCount);

            for (int i = ScrollOffset; i < end; i++)
                yield return new VisibleItem<T>(i, _items[i], i == SelectedIndex);
        }
    }

    public NavigationController(IEnumerable<NavigationItem<T>> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        _items = items.ToList();

        SelectedIndex = 0;
    }

    public void Select(T value)
    {
        int index = _items.FindIndex(item => EqualityComparer<T>.Default.Equals(item.Value, value));

        if (index < 0) return;

        SelectedIndex = index;
        EnsureSelectedVisible();
    }

    public void MoveUp()
    {
        if (_items.Count == 0)
            return;

        if (SelectedIndex > 0) SelectedIndex--;
        else if (WrapAround) SelectedIndex = _items.Count - 1;

        EnsureSelectedVisible();
    }

    public void MoveDown()
    {
        if (_items.Count == 0)
            return;

        if (SelectedIndex < _items.Count - 1) SelectedIndex++;
        else if (WrapAround) SelectedIndex = 0;

        EnsureSelectedVisible();
    }

    public void PageUp() => MoveBy(-(Math.Min(_visibleCount, _items.Count) - 1));

    public void PageDown() => MoveBy(Math.Min(_visibleCount, _items.Count) - 1);

    public void MoveToStart() => MoveBy(-_items.Count);

    public void MoveToEnd() => MoveBy(_items.Count);

    private void MoveBy(int amount)
    {
        if (_items.Count == 0)
            return;

        SelectedIndex = Math.Clamp(SelectedIndex + amount, 0, _items.Count - 1);
        EnsureSelectedVisible();
    }

    // Scrolls only as far as needed: the highlight walks to the edge, then the list shifts one item at a time.
    private void EnsureSelectedVisible()
    {
        if (SelectedIndex < ScrollOffset)
            ScrollOffset = SelectedIndex;
        else if (SelectedIndex - ScrollOffset >= _visibleCount)
            ScrollOffset = SelectedIndex - _visibleCount + 1;

        ScrollOffset = Math.Clamp(ScrollOffset, 0, Math.Max(0, _items.Count - _visibleCount));
    }
}