using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace UI_Tests;

[TestFixture]
[NonParallelizable]
public sealed class CatalogueUiScenariosTests : SeleniumTestBase
{
    [Test]
    public void NavigationTabSwitchingTest()
    {
        var initialUrl = Driver.Url;
        Assert.That(WaitForTestId("tab-paints").GetAttribute("class"), Does.Contain("active"));

        OpenTab("brands");
        Assert.That(WaitForTestId("tab-brands").GetAttribute("class"), Does.Contain("active"));
        WaitForElement(By.XPath("//h2[normalize-space()='Add New Brand']"));
        WaitForElement(By.XPath("//h2[starts-with(normalize-space(), 'All Brands')]"));
        Assert.That(Driver.FindElements(TestId("paint-submit")), Is.Empty);

        OpenTab("pigments");
        Assert.That(WaitForTestId("tab-pigments").GetAttribute("class"), Does.Contain("active"));
        WaitForElement(By.XPath("//h2[normalize-space()='Add New Pigment']"));
        WaitForElement(By.XPath("//h2[starts-with(normalize-space(), 'Pigments Catalogue')]"));
        Assert.That(Driver.FindElements(By.XPath("//h2[normalize-space()='Add New Brand']")), Is.Empty);
        Assert.That(Driver.FindElements(By.XPath("//h2[starts-with(normalize-space(), 'All Brands')]")), Is.Empty);

        OpenTab("paints");
        Assert.That(WaitForTestId("tab-paints").GetAttribute("class"), Does.Contain("active"));
        WaitForElement(By.XPath("//h2[normalize-space()='Add New Paint']"));
        WaitForElement(By.XPath("//h2[starts-with(normalize-space(), 'Paints Catalogue')]"));
        Assert.That(Driver.Url, Is.EqualTo(initialUrl));
    }

    [Test]
    public async Task PaintPigmentCheckboxToggleTest()
    {
        var pigment = await CreatePigmentAsync(true, "B02 Toggle Pigment");
        var checkboxTestId = $"paint-pigment-checkbox-{pigment.Id}";
        var primaryTestId = $"paint-pigment-primary-{pigment.Id}";
        var legend = By.CssSelector("[data-testid='paint-ingredient-picker'] legend");

        OpenTab("paints");
        ClickTestId("paints-refresh");
        var checkbox = WaitForTestId(checkboxTestId);
        WaitForTestId("paint-ingredient-picker");
        Assert.That(checkbox.Selected, Is.False);
        Assert.That(Driver.FindElement(legend).Text, Is.EqualTo("Pigments (0/5)"));
        Assert.That(Driver.FindElements(TestId(primaryTestId)), Is.Empty);

        ClickTestId(checkboxTestId);
        WaitUntil(_ => Driver.FindElement(TestId(checkboxTestId)).Selected);
        WaitUntil(_ => Driver.FindElement(legend).Text == "Pigments (1/5)");
        Assert.That(Driver.FindElements(TestId(primaryTestId)), Has.Count.EqualTo(1));

        ClickTestId(checkboxTestId);
        WaitUntil(_ => !Driver.FindElement(TestId(checkboxTestId)).Selected);
        WaitUntil(_ => Driver.FindElement(legend).Text == "Pigments (0/5)");
        Assert.That(Driver.FindElements(TestId(primaryTestId)), Is.Empty);
    }

    [Test]
    public async Task BrandEditCancelTest()
    {
        var brandName = UniqueName("B03 Original Brand");
        const string country = "Ukraine";
        const string description = "Initial text";
        var brand = await PostAsync<BrandDto>("api/brands", new BrandPayload(brandName, country, description));
        TrackBrand(brand.Id);

        OpenTab("brands");
        WaitForRow(brand.Name);
        Assert.That(WaitForElement(By.CssSelector(".card h2")).Text, Is.EqualTo("Add New Brand"));
        Assert.That(Driver.FindElements(By.XPath("//form[contains(@class, 'form-stack')]//button[normalize-space()='Cancel']")),
            Is.Empty);

        ClickRowAction(brand.Name, "Edit");
        Wait.Until(_ => Driver.FindElement(By.CssSelector(".card h2")).Text == $"Edit Brand #{brand.Id}");
        Assert.That(FindLabeledInput("Name *").GetAttribute("value"), Is.EqualTo(brandName));
        Assert.That(FindLabeledInput("Country *").GetAttribute("value"), Is.EqualTo(country));
        Assert.That(FindLabeledTextArea("Description").GetAttribute("value"), Is.EqualTo(description));
        Assert.That(Driver.FindElements(By.XPath("//form[contains(@class, 'form-stack')]//button[normalize-space()='Cancel']")),
            Has.Count.EqualTo(1));

        FillLabeledInput("Name *", UniqueName("B03 Temporary Name"));
        var cancelButton = Driver.FindElement(
            By.XPath("//form[contains(@class, 'form-stack')]//button[normalize-space()='Cancel']"));
        Wait.Until(_ => cancelButton.Displayed && cancelButton.Enabled);
        cancelButton.Click();

        Wait.Until(_ => Driver.FindElement(By.CssSelector(".card h2")).Text == "Add New Brand");
        Assert.That(FindLabeledInput("Name *").GetAttribute("value"), Is.Empty);
        Assert.That(FindLabeledInput("Country *").GetAttribute("value"), Is.Empty);
        Assert.That(FindLabeledTextArea("Description").GetAttribute("value"), Is.Empty);
        Assert.That(Driver.FindElements(By.XPath("//form[contains(@class, 'form-stack')]//button[normalize-space()='Cancel']")),
            Is.Empty);
        var unchangedRow = WaitForRow(brandName);
        Assert.That(unchangedRow.Text, Does.Contain(country).And.Contain(description));
    }

    [Test]
    public async Task PaintPigmentLimitTest()
    {
        var pigments = new List<PigmentDto>();
        for (var index = 0; index < 6; index++)
        {
            pigments.Add(await CreatePigmentAsync(index % 2 == 0, $"B01 Pigment {index + 1}"));
        }

        OpenTab("paints");
        ClickTestId("paints-refresh");
        WaitForTestId("paint-ingredient-picker");
        foreach (var pigment in pigments)
        {
            WaitForTestId($"paint-pigment-checkbox-{pigment.Id}");
        }

        Assert.That(Driver.FindElement(By.CssSelector("[data-testid='paint-ingredient-picker'] legend")).Text,
            Is.EqualTo("Pigments (0/5)"));

        for (var index = 0; index < 5; index++)
        {
            ClickTestId($"paint-pigment-checkbox-{pigments[index].Id}");
            var expectedCount = index + 1;
            WaitUntil(_ => Driver.FindElement(By.CssSelector("[data-testid='paint-ingredient-picker'] legend")).Text ==
                           $"Pigments ({expectedCount}/5)");
            Assert.That(Driver.FindElements(TestId($"paint-pigment-primary-{pigments[index].Id}")).Count,
                Is.EqualTo(1));
        }

        var sixthCheckbox = WaitForTestId($"paint-pigment-checkbox-{pigments[5].Id}");
        Assert.That(sixthCheckbox.Enabled, Is.False);

        ClickTestId($"paint-pigment-primary-{pigments[0].Id}");
        WaitUntil(_ => WaitForTestId($"paint-pigment-primary-{pigments[0].Id}").GetAttribute("aria-pressed") == "true");
        ClickTestId($"paint-pigment-primary-{pigments[1].Id}");
        WaitUntil(_ => WaitForTestId($"paint-pigment-primary-{pigments[0].Id}").GetAttribute("aria-pressed") == "false" &&
                       WaitForTestId($"paint-pigment-primary-{pigments[1].Id}").GetAttribute("aria-pressed") == "true");
        ClickTestId($"paint-pigment-primary-{pigments[1].Id}");
        WaitUntil(_ => pigments.Take(5).All(pigment =>
            WaitForTestId($"paint-pigment-primary-{pigment.Id}").GetAttribute("aria-pressed") == "false"));

        ClickTestId($"paint-pigment-checkbox-{pigments[0].Id}");
        WaitUntil(_ => Driver.FindElement(By.CssSelector("[data-testid='paint-ingredient-picker'] legend")).Text ==
                       "Pigments (4/5)");
        WaitUntil(_ => WaitForTestId($"paint-pigment-checkbox-{pigments[5].Id}").Enabled);
    }

    [Test]
    public async Task ConfirmDialogCancelAndDeleteTest()
    {
        var brand = await CreateBrandAsync();
        OpenTab("brands");
        WaitForRow(brand.Name);

        ClickRowAction(brand.Name, "Delete");
        var dialog = WaitForOpenDialog();
        Assert.That(dialog.FindElement(By.Id("confirm-dialog-title")).Text, Is.EqualTo("Warning"));
        Assert.That(dialog.Text, Does.Contain(brand.Name).And.Contain(brand.Id.ToString()));
        Assert.That(dialog.FindElements(By.TagName("button")).Select(button => button.Text.Trim()),
            Does.Contain("Delete").And.Contain("Cancel"));

        ConfirmDialogAction("Cancel");
        WaitForDialogToClose();
        Assert.That(FindRow(brand.Name), Is.Not.Null);

        ClickRowAction(brand.Name, "Delete");
        WaitForOpenDialog();
        new Actions(Driver).SendKeys(Keys.Escape).Perform();
        WaitForDialogToClose();
        Assert.That(FindRow(brand.Name), Is.Not.Null);

        ClickRowAction(brand.Name, "Delete");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-success", brand.Name);
        WaitForRowToDisappear(brand.Name);
    }

    [Test]
    public async Task PaintLookupByIdTest()
    {
        var brand = await CreateBrandAsync();
        var pigment = await CreatePigmentAsync(true, "B03 Natural Pigment");
        var paint = await CreatePaintAsync(brand.Id, UniqueColorCode(), "Lookup Paint",
            new PaintIngredientPayload(pigment.Id, true));

        OpenTab("paints");
        ClickTestId("paints-refresh");
        WaitForTestId($"paint-row-{paint.Id}");
        FillTestId("lookup-paint-id", paint.Id.ToString());
        ClickTestId("lookup-paint-submit");
        var details = WaitForElement(By.CssSelector(".details-box"));
        Assert.That(details.Text, Does.Contain(paint.FullTitle)
            .And.Contain(brand.Name)
            .And.Contain($"#{paint.ColorCode} {paint.ColorName}")
            .And.Contain(paint.Type)
            .And.Contain(pigment.Code)
            .And.Contain("Primary")
            .And.Contain("Natural"));

        details.FindElement(By.XPath(".//button[normalize-space()='Close']")).Click();
        Wait.Until(_ => Driver.FindElements(By.CssSelector(".details-box")).Count == 0);

        FillTestId("lookup-paint-id", "999999");
        ClickTestId("lookup-paint-submit");
        WaitForBanner("alert-error");
        Assert.That(Driver.FindElement(By.CssSelector(".alert-error")).Text, Does.Contain("Not Found"));
        Assert.That(Driver.FindElements(By.CssSelector(".details-box")).Count, Is.Zero);

        var invalidId = WaitForTestId("lookup-paint-id");
        invalidId.Clear();
        invalidId.SendKeys("0");
        ClickTestId("lookup-paint-submit");
        var isValid = Convert.ToBoolean(
            ((IJavaScriptExecutor)Driver).ExecuteScript("return arguments[0].checkValidity();", invalidId));
        Assert.That(isValid, Is.False);
    }

    [Test]
    public async Task PaintBrandAndPigmentFilteringTest()
    {
        var brandA = await CreateBrandAsync();
        var brandB = await CreateBrandAsync();
        var pigment = await CreatePigmentAsync(true, "B05 Shared Pigment");
        var paintA = await CreatePaintAsync(brandA.Id, colorName: "B05 Paint A",
            ingredients: new PaintIngredientPayload(pigment.Id, true));
        var paintB = await CreatePaintAsync(brandB.Id, colorName: "B05 Paint B");
        var initialUrl = Driver.Url;

        OpenTab("brands");
        WaitForRow(brandA.Name);
        ClickRowAction(brandA.Name, "View Paints");
        Wait.Until(_ => new SelectElement(WaitForTestId("paint-brand-filter")).SelectedOption.GetAttribute("value") ==
                       brandA.Id.ToString());
        WaitForTestId($"paint-row-{paintA.Id}");
        Wait.Until(_ => Driver.FindElements(TestId($"paint-row-{paintB.Id}")).Count == 0);

        SelectTestId("paint-brand-filter", "all");
        WaitForTestId($"paint-row-{paintA.Id}");
        WaitForTestId($"paint-row-{paintB.Id}");

        OpenTab("pigments");
        WaitForTestId($"pigment-row-{pigment.Id}");
        ClickTestId($"pigment-view-paints-{pigment.Id}");
        Wait.Until(_ => Driver.FindElement(By.CssSelector("[data-testid='tab-paints']"))
            .GetAttribute("aria-current") == "page");
        WaitForTestId($"paint-row-{paintA.Id}");
        Wait.Until(_ => Driver.FindElements(TestId($"paint-row-{paintB.Id}")).Count == 0);
        Assert.That(Driver.Url, Is.EqualTo(initialUrl));
    }

}