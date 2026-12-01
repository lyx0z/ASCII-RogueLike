namespace Roguelike.Core.Root;

public class ActionLog
{
    private const int MaxMessages = 5;

    private readonly List<string> messages = [];

    public IReadOnlyList<string> Messages => messages;

    public void Clear() => messages.Clear();

    public void Add(string message)
    {
        messages.Add(message);
        if (messages.Count > MaxMessages)
        {
            messages.RemoveAt(0);
        }
    }
}
