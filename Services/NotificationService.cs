namespace liidimittari.Services;

public enum NoticeKind { Success, Info, Error }

public sealed record Notice(Guid Id, string Message, NoticeKind Kind, DateTime CreatedAt);

public sealed class NotificationService
{
    private readonly List<Notice> _notices = [];

    public event Action? OnChange;

    public IReadOnlyList<Notice> Notices => _notices;

    public void Show(string message, NoticeKind kind)
    {
        _notices.Add(new Notice(Guid.NewGuid(), message, kind, DateTime.UtcNow));
        OnChange?.Invoke();
    }

    public void Dismiss(Guid id)
    {
        if (_notices.RemoveAll(n => n.Id == id) > 0)
        {
            OnChange?.Invoke();
        }
    }
}
