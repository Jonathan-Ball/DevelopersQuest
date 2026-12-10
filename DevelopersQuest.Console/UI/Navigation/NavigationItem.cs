namespace DevelopersQuest.Console.UI.Navigation;

public class NavigationItem<T>
{
    public string Label { get; }
    public T Value { get; set; }

    public NavigationItem(T value, string label)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        Value = value;
        Label = label;
    }
}