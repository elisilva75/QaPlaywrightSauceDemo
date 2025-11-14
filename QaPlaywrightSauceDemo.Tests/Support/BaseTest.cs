using Microsoft.Playwright;
using NUnit.Framework;
using QaPlaywrightSauceDemo.Config;

namespace QaPlaywrightSauceDemo.Support
{
    [TestFixture]
    public class BaseTest
    {
        protected IPlaywright? _playwright;
        protected IBrowser? _browser;
        protected IBrowserContext? _context;
        protected IPage? _page;

        [SetUp]
        public async Task SetUp()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ▶️  Iniciando teste: {TestContext.CurrentContext.Test.Name}");

            _playwright = await Playwright.CreateAsync();

            var launchOptions = new BrowserTypeLaunchOptions
            {
                Headless = TestConfiguration.Headless,
                SlowMo = TestConfiguration.SlowMo
            };

            // USAR O BROWSER CONFIGURADO NO appsettings.json
            _browser = TestConfiguration.Browser.ToLower() switch
            {
                "firefox" => await _playwright.Firefox.LaunchAsync(launchOptions),
                "webkit" => await _playwright.Webkit.LaunchAsync(launchOptions),
                "chromium" => await _playwright.Chromium.LaunchAsync(launchOptions),
                _ => await _playwright.Webkit.LaunchAsync(launchOptions) // Default: Webkit
            };

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 🌐 Browser: {TestConfiguration.Browser}");

            // Criar contextOptions condicionalmente
            var contextOptions = new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
            };

            // Adicionar gravação de vídeo SOMENTE se estiver habilitado
            if (TestConfiguration.VideoEnabled)
            {
                contextOptions.RecordVideoDir = "videos/";
                contextOptions.RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 };
            }

            _context = await _browser.NewContextAsync(contextOptions);
            _page = await _context.NewPageAsync();
            _page.SetDefaultTimeout(TestConfiguration.Timeout);

            await _page.GotoAsync(TestConfiguration.BaseUrl);
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ✅ Browser iniciado - URL: {TestConfiguration.BaseUrl}");
        }

        [TearDown]
        public async Task TearDown()
        {
            var testResult = TestContext.CurrentContext.Result.Outcome.Status;
            var testName = TestContext.CurrentContext.Test.Name;

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 🏁 Teste finalizado: {testName} - Status: {testResult}");

            if (testResult == NUnit.Framework.Interfaces.TestStatus.Failed && 
                TestConfiguration.ScreenshotOnFailure && 
                _page != null)
            {
                var screenshotPath = $"screenshots/{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                await _page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = screenshotPath,
                    FullPage = true
                });
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 📸 Screenshot: {screenshotPath}");
            }

            if (_context != null) await _context.CloseAsync();
            if (_browser != null) await _browser.CloseAsync();
            _playwright?.Dispose();

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 🔚 Browser fechado");
        }
    }
}