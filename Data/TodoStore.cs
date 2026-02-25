using MyMvcApp.Models;

namespace MyMvcApp.Data;

public static class TodoStore
{
    private static readonly List<TodoItem> _items = new();
    private static int _nextId = 1;

    public static List<TodoItem> GetAll() => _items;

    public static void Add(string title)
    {
        title = (title ?? "").Trim();
        if (title.Length == 0) return;

        _items.Add(new TodoItem
        {
            Id = _nextId++,
            Title = title,
            IsDone = false
        });
    }

    public static void ToggleDone(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return;
        item.IsDone = !item.IsDone;
    }

    public static void Delete(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return;
        _items.Remove(item);
    }
}
