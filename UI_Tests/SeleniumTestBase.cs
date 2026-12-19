using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace UI_Tests;

public abstract class SeleniumTestBase
{
    private readonly List<int> _paintIds = [];
    private readonly List<int> _pigmentIds = [];
    private readonly List<int> _brandIds = [];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected IWebDriver Driver { get; private set; } = null!;
    protected WebDriverWait Wait { get; private set; } = null!;
    protected HttpClient ApiClient { get; private set; } = null!;
    protected string UiBaseUrl { get; private set; } = null!;

    [SetUp]
    public void SetUpBrowser()
    {
        _paintIds.Clear();
        _pigmentIds.Clear();
        _brandIds.Clear();

        var apiBaseUrl = Environment.GetEnvironmentVariable("UI_TEST_API_URL") ?? "http://localhost:5144";
        UiBaseUrl = Environment.GetEnvironmentVariable("UI_TEST_BASE_URL") ?? "http://localhost:5173";
        ApiClient = new HttpClient
        {
            BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/")
        };

        Driver = new ChromeDriver();
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15))
        {
            PollingInterval = TimeSpan.FromMilliseconds(100)
        };

        Driver.Navigate().GoToUrl(UiBaseUrl);
        WaitForTestId("tab-paints");
    }

    [TearDown]
    public async Task CleanUpBrowserAndTestData()
    {
        try
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
        finally
        {
            if (ApiClient is not null)
            {
                foreach (var id in _paintIds.AsEnumerable().Reverse())
                {
                    await DeleteIfPresentAsync($"api/paints/{id}");
                }

                foreach (var id in _pigmentIds.AsEnumerable().Reverse())
                {
                    await DeleteIfPresentAsync($"api/pigments/{id}");
                }

                foreach (var id in _brandIds.AsEnumerable().Reverse())
                {
                    await DeleteIfPresentAsync($"api/brands/{id}");
                }

                ApiClient.Dispose();
            }
        }
    }

    protected void OpenTab(string tabName)
    {
        var tab = ClickTestId($"tab-{tabName.ToLowerInvariant()}");
        Wait.Until(_ => tab.GetAttribute("aria-current") == "page");
    }

    protected IWebElement WaitForTestId(string testId) =>
        Wait.Until(driver => driver.FindElements(By.CssSelector($"[data-testid='{testId}']"))
            .FirstOrDefault(element => element.Displayed))!;

    protected IWebElement ClickTestId(string testId)
    {
        var element = Wait.Until(driver => driver.FindElements(By.CssSelector($"[data-testid='{testId}']"))
            .FirstOrDefault(candidate => candidate.Displayed && candidate.Enabled))!;
        element.Click();
        return element;
    }

    protected IWebElement WaitForElement(By selector) =>
        Wait.Until(driver => driver.FindElements(selector).FirstOrDefault(element => element.Displayed))!;

    protected static By TestId(string testId) => By.CssSelector($"[data-testid='{testId}']");

    protected void WaitUntil(Func<IWebDriver, bool> condition) => Wait.Until(condition);

    protected void WaitForBanner(string className, string? text = null)
    {
        Wait.Until(driver => driver.FindElements(By.CssSelector($".alert.{className}"))
            .Any(element => element.Displayed &&
                            (text is null || element.Text.Contains(text, StringComparison.OrdinalIgnoreCase))));
    }

    protected IWebElement WaitForRow(string text)
    {
        return Wait.Until(driver => driver.FindElements(By.CssSelector("tbody tr"))
            .FirstOrDefault(row => row.Displayed && row.Text.Contains(text, StringComparison.OrdinalIgnoreCase)))!;
    }

    protected IWebElement? FindRow(string text) => Driver.FindElements(By.CssSelector("tbody tr"))
        .FirstOrDefault(row => row.Displayed && row.Text.Contains(text, StringComparison.OrdinalIgnoreCase));

    protected void WaitForRowToDisappear(string text) => Wait.Until(_ => FindRow(text) is null);

    protected int GetTableRowCount() => Driver.FindElements(By.CssSelector("tbody tr")).Count;

    protected void ClickRowAction(string rowText, string buttonText)
    {
        var row = WaitForRow(rowText);
        var button = row.FindElements(By.TagName("button"))
            .First(element => element.Text.Trim().Equals(buttonText, StringComparison.OrdinalIgnoreCase));
        Wait.Until(_ => button.Displayed && button.Enabled);
        button.Click();
    }

    protected IWebElement WaitForOpenDialog() => WaitForElement(By.CssSelector("dialog[open]"));

    protected void WaitForDialogToClose() => Wait.Until(driver => driver.FindElements(By.CssSelector("dialog[open]")).Count == 0);

    protected void ConfirmDialogAction(string buttonText)
    {
        var dialog = WaitForOpenDialog();
        var button = dialog.FindElements(By.TagName("button"))
            .First(element => element.Text.Trim().Equals(buttonText, StringComparison.OrdinalIgnoreCase));
        Wait.Until(_ => button.Displayed && button.Enabled);
        button.Click();
    }

    protected void FillTestId(string testId, string value)
    {
        var input = WaitForTestId(testId);
        input.Clear();
        input.SendKeys(value);
    }

    protected IWebElement FindLabeledInput(string label) =>
        Driver.FindElement(By.XPath($"//label[.//span[normalize-space()='{label}']]//input"));

    protected IWebElement FindLabeledTextArea(string label) =>
        Driver.FindElement(By.XPath($"//label[.//span[normalize-space()='{label}']]//textarea"));

    protected void FillLabeledInput(string label, string value)
    {
        var input = FindLabeledInput(label);
        input.Clear();
        input.SendKeys(value);
    }

    protected void FillLabeledTextArea(string label, string value)
    {
        var input = FindLabeledTextArea(label);
        input.Clear();
        input.SendKeys(value);
    }

    protected void SelectTestId(string testId, string value) =>
        new SelectElement(WaitForTestId(testId)).SelectByValue(value);

    protected static string UniqueName(string prefix)
    {
        const int maxNameLength = 50;
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var maxPrefixLength = maxNameLength - uniqueSuffix.Length - 1;
        var safePrefix = prefix[..Math.Min(prefix.Length, maxPrefixLength)];
        return $"{safePrefix}-{uniqueSuffix}";
    }

    protected static string UniqueColorCode() => RandomNumberGenerator.GetInt32(100, 1000).ToString("000");

    protected static int GetRowId(IWebElement row) => int.Parse(row.FindElement(By.TagName("td")).Text);

    protected async Task<BrandDto> CreateBrandAsync(string? name = null)
    {
        var result = await PostAsync<BrandDto>("api/brands", new BrandPayload(
            name ?? UniqueName("Selenium Brand"),
            "Ukraine",
            "Created by Selenium UI tests"));
        TrackBrand(result.Id);
        return result;
    }

    protected async Task<PigmentDto> CreatePigmentAsync(bool isNatural, string? name = null, string? group = null)
    {
        var code = await UniquePigmentCodeAsync(isNatural, group);
        var result = await PostAsync<PigmentDto>("api/pigments", new PigmentPayload(
            code,
            name ?? UniqueName("Selenium Pigment")));
        TrackPigment(result.Id);
        return result;
    }

    protected async Task<PaintDto> CreatePaintAsync(
        int brandId,
        string? colorCode = null,
        string? colorName = null,
        params PaintIngredientPayload[] ingredients)
    {
        var result = await PostAsync<PaintDto>("api/paints", new PaintPayload(
            colorCode ?? UniqueColorCode(),
            colorName ?? UniqueName("Selenium Paint"),
            "Watercolor",
            125.5m,
            12,
            4,
            "SemiTransparent",
            brandId,
            ingredients));
        TrackPaint(result.Id);
        return result;
    }

    protected void TrackBrand(int id) => _brandIds.Add(id);
    protected void TrackPigment(int id) => _pigmentIds.Add(id);
    protected void TrackPaint(int id) => _paintIds.Add(id);

    protected async Task<T> GetAsync<T>(string endpoint)
    {
        var result = await ApiClient.GetFromJsonAsync<T>(endpoint, JsonOptions);
        return result ?? throw new InvalidOperationException($"The API returned no data for {endpoint}.");
    }

    protected async Task<T> PostAsync<T>(string endpoint, object payload)
    {
        using var response = await ApiClient.PostAsJsonAsync(endpoint, payload, JsonOptions);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return result ?? throw new InvalidOperationException($"The API returned no data for {endpoint}.");
    }

    protected async Task<T> PutAsync<T>(string endpoint, object payload)
    {
        using var response = await ApiClient.PutAsJsonAsync(endpoint, payload, JsonOptions);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return result ?? throw new InvalidOperationException($"The API returned no data for {endpoint}.");
    }

    protected async Task<string> UniquePigmentCodeAsync(bool isNatural, string? group = null)
    {
        var existing = await GetAsync<List<PigmentDto>>("api/pigments");
        var codeGroup = group ?? (isNatural ? "Br" : "B");
        var prefix = isNatural ? $"N{codeGroup}" : $"P{codeGroup}";
        for (var attempt = 0; attempt < 999; attempt++)
        {
            var code = $"{prefix}{RandomNumberGenerator.GetInt32(1, 1000)}";
            if (existing.All(pigment => pigment.Code != code))
            {
                return code;
            }
        }

        throw new InvalidOperationException("Could not generate an unused pigment code.");
    }

    private async Task DeleteIfPresentAsync(string endpoint)
    {
        using var response = await ApiClient.DeleteAsync(endpoint);
        if (response.StatusCode != HttpStatusCode.NotFound)
        {
            response.EnsureSuccessStatusCode();
        }
    }

    protected sealed record BrandPayload(string Name, string Country, string? Description);
    protected sealed record PigmentPayload(string Code, string Name);
    protected sealed record PaintIngredientPayload(int PigmentId, bool IsPrimary);
    protected sealed record PaintPayload(
        string ColorCode,
        string ColorName,
        string Type,
        decimal Price,
        int Volume,
        int Lightfastness,
        string Transparency,
        int BrandId,
        IReadOnlyCollection<PaintIngredientPayload> Ingredients);
    protected sealed record BrandDto(int Id, string Name, string Country, string? Description);
    protected sealed record PigmentDto(int Id, string Code, string Name, bool IsNatural);
    protected sealed record PaintDto(
        int Id,
        BrandShortDto Brand,
        string ColorCode,
        string ColorName,
        string Type,
        decimal Price,
        int Volume,
        int Lightfastness,
        string Transparency,
        IReadOnlyCollection<PaintIngredientDto> Ingredients,
        string FullTitle);
    protected sealed record BrandShortDto(int Id, string Name);
    protected sealed record PaintIngredientDto(
        int PigmentId,
        bool IsPrimary,
        string Code,
        string Name,
        bool IsNatural);
}