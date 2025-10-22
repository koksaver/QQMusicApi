using System.Collections.Concurrent;

namespace QQMusicApi.Services;

public class GlobalCookieService
{
    private readonly ConcurrentDictionary<string, Dictionary<string, string>> _allCookies = new();
    private readonly Dictionary<string, string> _userCookie = new();

    public Dictionary<string, string> GetUserCookie()
    {
        return new Dictionary<string, string>(_userCookie);
    }

    public void SetUserCookie(Dictionary<string, string> cookie)
    {
        _userCookie.Clear();
        foreach (var kvp in cookie)
        {
            _userCookie[kvp.Key] = kvp.Value;
        }
    }

    public Dictionary<string, Dictionary<string, string>> GetAllCookies()
    {
        return new Dictionary<string, Dictionary<string, string>>(_allCookies);
    }

    public Dictionary<string, string>? GetCookieById(string id)
    {
        return _allCookies.TryGetValue(id, out var cookie) ? cookie : null;
    }

    public void SetCookieById(string id, Dictionary<string, string> cookie)
    {
        _allCookies[id] = cookie;
    }
}
