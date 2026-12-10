namespace DevelopersQuest.Console.UI.Navigation;

public class NavigationController<T>
{
    private readonly List<NavigationItem<T>> _items;

    public int SelectedIndex { get; private set; }

    public NavigationItem<T>? SelectedItem =>
        _items.Count == 0 ? null : _items[SelectedIndex];

    public IReadOnlyList<NavigationItem<T>> Items => _items;

    public NavigationController(IEnumerable<NavigationItem<T>> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        _items = items.ToList();

        SelectedIndex = 0;
    }

    public void Select(T value)
    {
        int index = _items.FindIndex(item => EqualityComparer<T>.Default.Equals(item.Value, value));

        if (index >= 0) SelectedIndex = index;
    }

    public void MoveUp()
    {
        if (_items.Count == 0)
            return;

        SelectedIndex = (SelectedIndex - 1 + _items.Count) % _items.Count;
    }

    public void MoveDown()
    {
        if (_items.Count == 0)
            return;

        SelectedIndex = (SelectedIndex + 1) % _items.Count;
    }

    public void MoveLeft()
    {
        // To be implemented when we introduce horizontal navigation.
    }

    public void MoveRight()
    {
        // To be implemented when we introduce horizontal navigation.
    }
}