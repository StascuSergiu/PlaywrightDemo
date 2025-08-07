using Microsoft.Playwright;

namespace PlaywrightTests.Configuration;

public static class TestContext
{
    private static IBrowserContext? _context;
    private static IPage? _page;
    private static readonly object _lock = new();

    public static IBrowserContext? Context
    {
        get { lock (_lock) { return _context; } }
        set { lock (_lock) { _context = value; } }
    }

    public static IPage? Page
    {
        get { lock (_lock) { return _page; } }
        set { lock (_lock) { _page = value; } }
    }

    public static void Clear()
    {
        lock (_lock)
        {
            _context = null;
            _page = null;
        }
    }
}
