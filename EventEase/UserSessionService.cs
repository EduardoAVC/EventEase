using System.Collections.Generic;

public class UserSessionService
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public HashSet<int> RegisteredEvents { get; } = new();

    public void Clear()
    {
        UserName = null;
        Email = null;
        RegisteredEvents.Clear();
    }
}