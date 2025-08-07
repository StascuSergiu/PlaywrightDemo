using Microsoft.Playwright;
using PlaywrightTests.Configuration;

namespace PlaywrightTests.Configuration;

public sealed class BrowserManager
{
    private static readonly Lazy<BrowserManager> _instance = new(() => new BrowserManager());
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;
    private static readonly object _lock = new();
    private static bool _isInitialized = false;

    public static BrowserManager Instance => _instance.Value;

    private BrowserManager() { }

    public async Task<IBrowser> GetBrowserAsync()
    {
        if (!_isInitialized)
        {
            await InitializeBrowserAsync();
        }
        return _browser ?? throw new InvalidOperationException("Browser not initialized");
    }

    private async Task InitializeBrowserAsync()
    {
        lock (_lock)
        {
            if (_isInitialized) return;
        }

        try
        {
            Console.WriteLine("Initializing Playwright and Browser...");
            _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(BrowserConfiguration.GetLaunchOptions());
            
            lock (_lock)
            {
                _isInitialized = true;
            }
            
            Console.WriteLine("Browser instance created successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to initialize browser: {ex.Message}");
            throw;
        }
    }

    public async Task<IBrowserContext> CreateContextAsync()
    {
        var browser = await GetBrowserAsync();
        var context = await browser.NewContextAsync(BrowserConfiguration.GetDefaultContextOptions());
        Console.WriteLine("New browser context created");
        return context;
    }

    public async Task CleanupAsync()
    {
        try
        {
            if (_browser != null)
            {
                await _browser.CloseAsync();
                _browser = null;
                Console.WriteLine("Browser closed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error closing browser: {ex.Message}");
        }

        try
        {
            if (_playwright != null)
            {
                _playwright.Dispose();
                _playwright = null;
                Console.WriteLine("Playwright disposed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error disposing Playwright: {ex.Message}");
        }

        lock (_lock)
        {
            _isInitialized = false;
        }
    }
}
