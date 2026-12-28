using System.Runtime.CompilerServices;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.Products;
using Xunit;

namespace QaPracticeHub.Tests;

public class ProductTests(BrowserFixture fixture) : PlaywrightTestBase(fixture)
{
    private const string FortyCharacters = "0123456789012345678901234567890123456789";
    private const string HundredCharacters = FortyCharacters + FortyCharacters + "01234567890123456789";

    private static readonly ProductDetails _widget = new("Automation Widget", "ATW-001", "Widgets", "19.99", "42");
    private static readonly ProductDetails _widgetShown = _widget with { Price = "$19.99" };

    // Products the app starts with.
    private static readonly ProductDetails _keyboard = new("Mechanical Keyboard", "MK-014", "Accessories", "89.5", "35");
    private static readonly ProductDetails _keyboardShown = _keyboard with { Price = "$89.50" };
    private static readonly ProductDetails _laptopStandShown = new("Laptop Stand", "LS-100", "Furniture", "$45.00", "Out of stock");

    [Fact]
    public async Task AddProduct_NewRowAppearsWithEnteredValues()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator =>
            coordinator.RunAddProductWorkflowAsync(_widget, _widgetShown));

        Assert.True(result.Passed, $"Expected a new product row with the entered values. {result.Message}");
    }

    [Fact]
    public async Task AddProduct_WithoutCategoryOrStock_ShowsDefaults()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunAddProductWorkflowAsync(
            _widget with { Category = "", Stock = "0" },
            _widgetShown with { Category = "General", Stock = "Out of stock" }));

        Assert.True(result.Passed, $"Expected the General category and an out-of-stock label. {result.Message}");
    }

    [Fact]
    public async Task AddProduct_EmptyForm_ShowsAllErrors()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunInvalidAddWorkflowAsync(
            ProductDetails.Empty,
            new Dictionary<ProductField, string>
            {
                [ProductField.Name] = "Name is required.",
                [ProductField.Sku] = "SKU is required.",
                [ProductField.Price] = "Price must be a number greater than zero.",
                [ProductField.Stock] = "Stock must be a whole number of zero or more.",
            }));

        Assert.True(result.Passed, $"Expected an error on every required field and no new product. {result.Message}");
    }

    [Theory]
    [InlineData(ProductField.Name, HundredCharacters + "x", "Name must be 100 characters or fewer.")]
    [InlineData(ProductField.Sku, FortyCharacters + "x", "SKU must be 40 characters or fewer.")]
    [InlineData(ProductField.Sku, "WM-001", "A product with this SKU already exists.")]
    [InlineData(ProductField.Price, "0", "Price must be a number greater than zero.")]
    [InlineData(ProductField.Price, "-5", "Price must be a number greater than zero.")]
    [InlineData(ProductField.Stock, "-1", "Stock must be a whole number of zero or more.")]
    [InlineData(ProductField.Stock, "1.5", "Stock must be a whole number of zero or more.")]
    public async Task AddProduct_InvalidField_ShowsOnlyThatError(ProductField field, string value, string expectedError)
    {
        ProductDetails entered = field switch
        {
            ProductField.Name => _widget with { Name = value },
            ProductField.Sku => _widget with { Sku = value },
            ProductField.Price => _widget with { Price = value },
            ProductField.Stock => _widget with { Stock = value },
            _ => throw new ArgumentOutOfRangeException(nameof(field)),
        };

        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunInvalidAddWorkflowAsync(
            entered, new Dictionary<ProductField, string> { [field] = expectedError }));

        Assert.True(result.Passed, $"Expected only the {field} error and no new product. {result.Message}");
    }

    [Fact]
    public async Task AddProduct_Cancelled_ClearsForm()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunCancelAddWorkflowAsync(_widget));

        Assert.True(result.Passed, $"Expected cancelling to clear the form and add nothing. {result.Message}");
    }

    [Fact]
    public async Task EditProduct_UpdatesRow()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunEditProductWorkflowAsync(
            _keyboard, _keyboard with { Price = "79.5" }, _keyboardShown with { Price = "$79.50" }));

        Assert.True(result.Passed, $"Expected the pre-filled form to update the product's price. {result.Message}");
    }

    [Fact]
    public async Task EditProduct_WithAnotherProductsSku_IsRejected()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunInvalidEditWorkflowAsync(
            _keyboard,
            _keyboard with { Sku = "WM-001" },
            new Dictionary<ProductField, string> { [ProductField.Sku] = "A product with this SKU already exists." },
            _keyboardShown));

        Assert.True(result.Passed, $"Expected the duplicate SKU to be rejected and the row unchanged. {result.Message}");
    }

    [Fact]
    public async Task EditProduct_Cancelled_LeavesRowUnchanged()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunCancelEditWorkflowAsync(
            _keyboard, _keyboard with { Price = "79.5" }, _keyboardShown));

        Assert.True(result.Passed, $"Expected cancelling to leave the product unchanged. {result.Message}");
    }

    [Fact]
    public async Task DeleteProduct_Confirmed_RemovesRow()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator =>
            coordinator.RunDeleteProductWorkflowAsync(_laptopStandShown));

        Assert.True(result.Passed, $"Expected the product to be removed after confirming. {result.Message}");
    }

    [Fact]
    public async Task DeleteProduct_Cancelled_KeepsRow()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator =>
            coordinator.RunCancelDeleteWorkflowAsync(_laptopStandShown));

        Assert.True(result.Passed, $"Expected the product to stay after cancelling. {result.Message}");
    }

    [Fact]
    public async Task DeleteDialog_KeepsKeyboardFocusInside()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator =>
            coordinator.RunDeleteDialogFocusWorkflowAsync(_laptopStandShown));

        Assert.True(result.Passed, $"Expected Tab to stay within the delete dialog. {result.Message}");
    }

    [Fact]
    public async Task ApiError_OnLoad_RecoversOnRetry()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunLoadErrorWorkflowAsync());

        Assert.True(result.Passed, $"Expected a load error that clears on retry. {result.Message}");
    }

    [Fact]
    public async Task ApiError_OnAdd_RecoversOnRetry()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator =>
            coordinator.RunAddErrorWorkflowAsync(_widget, _widgetShown));

        Assert.True(result.Passed, $"Expected adding to fail, keep the entered values, then succeed. {result.Message}");
    }

    [Fact]
    public async Task ApiError_OnEdit_RecoversOnRetry()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator => coordinator.RunEditErrorWorkflowAsync(
            _keyboard, _keyboard with { Price = "79.5" }, _keyboardShown with { Price = "$79.50" }));

        Assert.True(result.Passed, $"Expected saving to fail, keep the entered values, then succeed. {result.Message}");
    }

    [Fact]
    public async Task ApiError_OnDelete_RecoversOnRetry()
    {
        ValidationResult result = await WithProductCoordinatorAsync(coordinator =>
            coordinator.RunDeleteErrorWorkflowAsync(_laptopStandShown));

        Assert.True(result.Passed, $"Expected deleting to fail in the dialog, then succeed. {result.Message}");
    }

    private Task<ValidationResult> WithProductCoordinatorAsync(
        Func<ProductCoordinator, Task<ValidationResult>> workflow, [CallerMemberName] string testName = "") =>
        RunOnNewPageAsync(page => workflow(new ProductCoordinator(new ProductPage(page))), testName);
}
