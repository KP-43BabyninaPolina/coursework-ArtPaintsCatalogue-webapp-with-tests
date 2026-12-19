using System.Text.RegularExpressions;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UI_Tests;

[TestFixture]
[NonParallelizable]
public sealed class CatalogueCrudUiScenariosTests : SeleniumTestBase
{
    [Test]
    public async Task BrandCrudPersistenceTest()
    {
        var name = UniqueName("C01 Brand");
        const string country = "Ukraine";
        const string description = "Brand created in the browser";
        OpenTab("brands");
        FillLabeledInput("Name *", name);
        FillLabeledInput("Country *", country);
        FillLabeledTextArea("Description", description);
        SubmitForm();

        var createdBanner = WaitForBannerAndGetText("alert-success", name);
        var brandId = GetIdFromBanner(createdBanner);
        TrackBrand(brandId);
        var brandRow = WaitForRow(name);
        Assert.That(GetRowId(brandRow), Is.EqualTo(brandId));

        FillTestId("lookup-brand-id", brandId.ToString());
        ClickTestId("lookup-brand-submit");
        var details = WaitForElement(By.CssSelector(".details-box"));
        Assert.That(details.Text, Does.Contain(name).And.Contain(country).And.Contain(description));

        ClickRowAction(name, "Edit");
        Wait.Until(_ => Driver.FindElement(By.CssSelector(".card h2")).Text == $"Edit Brand #{brandId}");
        var updatedName = UniqueName("C01 Updated Brand");
        const string updatedCountry = "Canada";
        const string updatedDescription = "Updated through the UI";
        FillLabeledInput("Name *", updatedName);
        FillLabeledInput("Country *", updatedCountry);
        FillLabeledTextArea("Description", updatedDescription);
        SubmitForm();
        WaitForBanner("alert-success", updatedName);
        var updatedRow = WaitForRow(updatedName);
        Assert.That(updatedRow.Text, Does.Contain(updatedCountry).And.Contain(updatedDescription));
        Assert.That(WaitForElement(By.CssSelector(".details-box")).Text,
            Does.Contain(updatedName).And.Contain(updatedCountry).And.Contain(updatedDescription));

        var refresh = Driver.FindElements(By.CssSelector(".table-header button"))
            .First(button => button.Text.Trim() == "Refresh");
        refresh.Click();
        WaitForRow(updatedName);
        Wait.Until(_ => WaitForElement(By.CssSelector(".details-box")).Text.Contains(updatedDescription));

        ClickRowAction(updatedName, "Delete");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-success", updatedName);
        WaitForRowToDisappear(updatedName);

        FillTestId("lookup-brand-id", brandId.ToString());
        ClickTestId("lookup-brand-submit");
        WaitForBanner("alert-error");
        Assert.That(Driver.FindElement(By.CssSelector(".alert-error")).Text, Does.Contain("Not Found"));
    }

    [Test]
    public async Task PigmentCrudOriginUpdateTest()
    {
        var initialCode = await UniquePigmentCodeAsync(true);
        var initialName = UniqueName("C02 Natural Pigment");
        OpenTab("pigments");
        FillTestId("pigment-code-input", initialCode);
        FillTestId("pigment-name-input", initialName);
        ClickTestId("pigment-submit");
        var createdBanner = WaitForBannerAndGetText("alert-success", initialCode);
        var pigmentId = GetIdFromBanner(createdBanner);
        TrackPigment(pigmentId);

        WaitForTestId($"pigment-row-{pigmentId}");
        Assert.That(WaitForTestId($"pigment-origin-{pigmentId}").Text, Is.EqualTo("Natural"));
        FillTestId("lookup-pigment-id", pigmentId.ToString());
        ClickTestId("lookup-pigment-submit");
        var details = WaitForElement(By.CssSelector(".details-box"));
        Assert.That(details.Text, Does.Contain(initialCode).And.Contain(initialName).And.Contain("Natural"));

        ClickTestId($"pigment-edit-{pigmentId}");
        var updatedCode = await UniquePigmentCodeAsync(false);
        var updatedName = UniqueName("C02 Synthetic Pigment");
        FillTestId("pigment-code-input", updatedCode);
        FillTestId("pigment-name-input", updatedName);
        ClickTestId("pigment-submit");
        WaitForBanner("alert-success", updatedCode);
        Wait.Until(_ => WaitForTestId($"pigment-row-{pigmentId}").Text.Contains(updatedName));
        Assert.That(WaitForTestId($"pigment-origin-{pigmentId}").Text, Is.EqualTo("Synthetic"));

        ClickTestId("pigments-refresh");
        Wait.Until(_ => WaitForTestId($"pigment-row-{pigmentId}").Text.Contains(updatedCode));
        Assert.That(WaitForTestId($"pigment-origin-{pigmentId}").Text, Is.EqualTo("Synthetic"));

        ClickTestId($"pigment-delete-{pigmentId}");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-success", updatedCode);
        Wait.Until(_ => Driver.FindElements(TestId($"pigment-row-{pigmentId}")).Count == 0);
    }

    [Test]
    public async Task PaintCrudIngredientAssociationsTest()
    {
        var brand = await CreateBrandAsync();
        var pigment1 = await CreatePigmentAsync(true, "C03 Natural Primary");
        var pigment2 = await CreatePigmentAsync(false, "C03 Synthetic Secondary");
        var colorCode = UniqueColorCode();
        var colorName = UniqueName("C03 Paint");
        OpenTab("paints");
        ClickTestId("paints-refresh");
        WaitForTestId($"paint-pigment-checkbox-{pigment1.Id}");
        WaitForTestId($"paint-pigment-checkbox-{pigment2.Id}");
        SelectTestId("paint-brand-select", brand.Id.ToString());
        FillTestId("paint-color-code-input", colorCode);
        FillTestId("paint-color-name-input", colorName);
        SelectTestId("paint-type-select", "Acrylic");
        SelectTestId("paint-transparency-select", "Opaque");
        var priceInput = WaitForTestId("paint-price-input");
        priceInput.Clear();
        var decimalSeparator = ((IJavaScriptExecutor)Driver)
            .ExecuteScript("return new Intl.NumberFormat().format(1.1).substring(1, 2);")!.ToString();
        priceInput.SendKeys($"175{decimalSeparator}25");
        Assert.That(priceInput.GetAttribute("value"), Is.EqualTo("175.25"));
        FillTestId("paint-volume-input", "15");
        FillTestId("paint-lightfastness-input", "5");
        ClickTestId($"paint-pigment-checkbox-{pigment1.Id}");
        ClickTestId($"paint-pigment-checkbox-{pigment2.Id}");
        ClickTestId($"paint-pigment-primary-{pigment1.Id}");
        ClickTestId("paint-submit");

        var createdBanner = WaitForBannerAndGetText("alert-success", colorName);
        var paintId = GetIdFromBanner(createdBanner);
        TrackPaint(paintId);
        var row = WaitForTestId($"paint-row-{paintId}");
        Assert.That(row.Text, Does.Contain(brand.Name).And.Contain("Acrylic").And.Contain(colorName).And.Contain("15 ml"));
        var ingredientText = row.FindElement(By.CssSelector(".badge-list")).Text;
        Assert.That(ingredientText.IndexOf(pigment1.Code, StringComparison.Ordinal),
            Is.LessThan(ingredientText.IndexOf(pigment2.Code, StringComparison.Ordinal)));
        Assert.That(row.Text, Does.Contain("Primary"));

        FillTestId("lookup-paint-id", paintId.ToString());
        ClickTestId("lookup-paint-submit");
        var details = WaitForElement(By.CssSelector(".details-box"));
        Assert.That(details.Text, Does.Contain(pigment1.Code).And.Contain(pigment2.Code)
            .And.Contain("175.25").And.Contain("15 ml").And.Contain("Opaque"));

        ClickTestId($"paint-edit-{paintId}");
        var updatedColorName = UniqueName("C03 Updated Paint");
        FillTestId("paint-color-name-input", updatedColorName);
        FillTestId("paint-volume-input", "20");
        ClickTestId($"paint-pigment-primary-{pigment1.Id}");
        ClickTestId($"paint-pigment-primary-{pigment2.Id}");
        ClickTestId("paint-submit");
        WaitForBanner("alert-success", updatedColorName);
        row = WaitForTestId($"paint-row-{paintId}");
        Assert.That(row.Text, Does.Contain(updatedColorName).And.Contain("20 ml").And.Contain(pigment2.Code));
        Assert.That(row.FindElements(TestId($"paint-primary-{paintId}")).Count, Is.EqualTo(1));

        ClickTestId("paints-refresh");
        row = WaitForTestId($"paint-row-{paintId}");
        Assert.That(row.Text, Does.Contain(updatedColorName).And.Contain(pigment2.Code));

        ClickTestId($"paint-delete-{paintId}");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-success", updatedColorName);
        Wait.Until(_ => Driver.FindElements(TestId($"paint-row-{paintId}")).Count == 0);

        OpenTab("pigments");
        WaitForTestId($"pigment-row-{pigment1.Id}");
        WaitForTestId($"pigment-row-{pigment2.Id}");
    }

    [Test]
    public async Task RestrictRelatedDeletionUntilPaintRemovedTest()
    {
        var brand = await CreateBrandAsync();
        var pigment = await CreatePigmentAsync(true, "C04 Related Pigment");
        var paint = await CreatePaintAsync(brand.Id, colorName: "C04 Related Paint",
            ingredients: new PaintIngredientPayload(pigment.Id, true));

        OpenTab("brands");
        WaitForRow(brand.Name);
        ClickRowAction(brand.Name, "Delete");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-error", "brand with paint");
        Assert.That(FindRow(brand.Name), Is.Not.Null);

        OpenTab("pigments");
        WaitForTestId($"pigment-row-{pigment.Id}");
        ClickTestId($"pigment-delete-{pigment.Id}");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-error", "pigment with paint");
        Assert.That(WaitForTestId($"pigment-row-{pigment.Id}"), Is.Not.Null);

        OpenTab("paints");
        ClickTestId("paints-refresh");
        WaitForTestId($"paint-row-{paint.Id}");
        ClickTestId($"paint-delete-{paint.Id}");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-success", "C04 Related Paint");
        Wait.Until(_ => Driver.FindElements(TestId($"paint-row-{paint.Id}")).Count == 0);

        OpenTab("pigments");
        WaitForTestId($"pigment-row-{pigment.Id}");
        ClickTestId($"pigment-delete-{pigment.Id}");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-success", pigment.Code);
        Wait.Until(_ => Driver.FindElements(TestId($"pigment-row-{pigment.Id}")).Count == 0);

        OpenTab("brands");
        WaitForRow(brand.Name);
        ClickRowAction(brand.Name, "Delete");
        WaitForOpenDialog();
        ConfirmDialogAction("Delete");
        WaitForBanner("alert-success", brand.Name);
        WaitForRowToDisappear(brand.Name);
    }

    [Test]
    public async Task RefreshPaintDetailsAfterRelatedRenamesTest()
    {
        var brand = await CreateBrandAsync();
        var pigment = await CreatePigmentAsync(false, "C05 Before Pigment", "B");
        var paint = await CreatePaintAsync(brand.Id, colorName: "C05 Cached Paint",
            ingredients: new PaintIngredientPayload(pigment.Id, true));

        OpenTab("paints");
        ClickTestId("paints-refresh");
        WaitForTestId($"paint-row-{paint.Id}");
        SelectTestId("paint-brand-filter", brand.Id.ToString());
        WaitForTestId($"paint-row-{paint.Id}");
        FillTestId("lookup-paint-id", paint.Id.ToString());
        ClickTestId("lookup-paint-submit");
        WaitForElement(By.CssSelector(".details-box"));

        OpenTab("brands");
        ClickRowAction(brand.Name, "Edit");
        var updatedBrandName = UniqueName("C05 Updated Brand");
        FillLabeledInput("Name *", updatedBrandName);
        SubmitForm();
        WaitForBanner("alert-success", updatedBrandName);

        OpenTab("pigments");
        ClickTestId($"pigment-edit-{pigment.Id}");
        var updatedPigmentCode = await UniquePigmentCodeAsync(true, "R");
        var updatedPigmentName = UniqueName("C05 Natural Pigment");
        FillTestId("pigment-code-input", updatedPigmentCode);
        FillTestId("pigment-name-input", updatedPigmentName);
        ClickTestId("pigment-submit");
        WaitForBanner("alert-success", updatedPigmentCode);

        OpenTab("paints");
        var refreshedPaintRow = WaitForTestId($"paint-row-{paint.Id}");
        Assert.That(refreshedPaintRow.Text, Does.Contain(updatedBrandName).And.Contain(paint.ColorName));
        SelectTestId("paint-brand-filter", brand.Id.ToString());
        WaitForTestId($"paint-row-{paint.Id}");
        var selectedBrand = new SelectElement(WaitForTestId("paint-brand-filter")).SelectedOption.Text;
        Assert.That(selectedBrand, Is.EqualTo($"Brand: {updatedBrandName}"));

        FillTestId("lookup-paint-id", paint.Id.ToString());
        ClickTestId("lookup-paint-submit");
        var details = WaitForElement(By.CssSelector(".details-box"));
        Assert.That(details.Text, Does.Contain(updatedBrandName)
            .And.Contain(updatedPigmentCode)
            .And.Contain(updatedPigmentName)
            .And.Contain("Natural"));
    }

    private void SubmitForm()
    {
        var button = Driver.FindElement(By.CssSelector("form.form-stack button[type='submit']"));
        Wait.Until(_ => button.Displayed && button.Enabled);
        button.Click();
    }

    private string WaitForBannerAndGetText(string className, string text)
    {
        WaitForBanner(className, text);
        return Driver.FindElement(By.CssSelector($".alert.{className}")).Text;
    }

    private static int GetIdFromBanner(string banner)
    {
        var match = Regex.Match(banner, @"#(?<id>\d+)");
        Assert.That(match.Success, Is.True, $"The success banner did not contain a generated ID: {banner}");
        return int.Parse(match.Groups["id"].Value);
    }
}