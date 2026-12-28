using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Products;

// Every workflow first waits for the seed products, so later counts are compared with a loaded table.
// "Entered" products are as typed into the form; "shown" products are as displayed in the table.
public class ProductCoordinator : BaseCoordinator<ProductPage>
{
    private const int SeedProductCount = 4;
    private const string SimulatedError = "Simulated API failure. Disable \"Simulate API errors\" and try again.";

    private readonly ProductActor _actor;
    private readonly ProductValidator _validator;

    public ProductCoordinator(ProductPage page) : base(page)
    {
        _actor = new ProductActor(page.Locators);
        _validator = new ProductValidator(page.Locators);
    }

    public async Task<ValidationResult> RunAddProductWorkflowAsync(ProductDetails entered, ProductDetails shown)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.SubmitAddProductAsync();
                return await _validator.ValidateProductRowAsync(shown);
            },
            () => _validator.ValidateProductCountAsync(SeedProductCount + 1),
            () => _validator.ValidateSaveSucceededAsync(),
            () => _validator.ValidateEmptyAddFormAsync());
    }

    public async Task<ValidationResult> RunCancelAddWorkflowAsync(ProductDetails entered)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.CancelFormAsync();
                return await _validator.ValidateEmptyAddFormAsync();
            },
            () => _validator.ValidateProductCountAsync(SeedProductCount));
    }

    public async Task<ValidationResult> RunInvalidAddWorkflowAsync(
        ProductDetails entered, IReadOnlyDictionary<ProductField, string> expectedErrors)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.SubmitAddProductAsync();
                return await _validator.ValidateRejectedAsync(expectedErrors);
            },
            () => _validator.ValidateProductCountAsync(SeedProductCount));
    }

    public async Task<ValidationResult> RunEditProductWorkflowAsync(
        ProductDetails original, ProductDetails entered, ProductDetails shown)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenEditFormAndValidateAsync(original),
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.SaveChangesAsync();
                return await _validator.ValidateAddFormShownAsync();
            },
            () => _validator.ValidateProductRowAsync(shown),
            () => _validator.ValidateProductCountAsync(SeedProductCount));
    }

    public async Task<ValidationResult> RunInvalidEditWorkflowAsync(
        ProductDetails original, ProductDetails entered, IReadOnlyDictionary<ProductField, string> expectedErrors, ProductDetails shown)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenEditFormAndValidateAsync(original),
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.SaveChangesAsync();
                return await _validator.ValidateRejectedAsync(expectedErrors);
            },
            () => _validator.ValidateProductRowAsync(shown));
    }

    public async Task<ValidationResult> RunCancelEditWorkflowAsync(
        ProductDetails original, ProductDetails entered, ProductDetails shown)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenEditFormAndValidateAsync(original),
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.CancelFormAsync();
                return await _validator.ValidateAddFormShownAsync();
            },
            () => _validator.ValidateProductRowAsync(shown));
    }

    public async Task<ValidationResult> RunDeleteProductWorkflowAsync(ProductDetails product)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenDeleteDialogAndValidateAsync(product),
            async () =>
            {
                await _actor.ConfirmDeleteAsync();
                return await _validator.ValidateDeleteDialogClosedAsync();
            },
            () => _validator.ValidateProductRemovedAsync(product.Sku),
            () => _validator.ValidateProductCountAsync(SeedProductCount - 1));
    }

    public async Task<ValidationResult> RunCancelDeleteWorkflowAsync(ProductDetails product)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenDeleteDialogAndValidateAsync(product),
            async () =>
            {
                await _actor.CancelDeleteAsync();
                return await _validator.ValidateDeleteDialogClosedAsync();
            },
            () => _validator.ValidateProductRowAsync(product),
            () => _validator.ValidateProductCountAsync(SeedProductCount));
    }

    // Focus starts on Cancel, the safe choice, and Tab moves between the dialog's two buttons without leaving it.
    public async Task<ValidationResult> RunDeleteDialogFocusWorkflowAsync(ProductDetails product)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenDeleteDialogAndValidateAsync(product),
            () => _validator.ValidateFocusedDialogButtonAsync("Cancel"),
            async () =>
            {
                await _actor.TabForwardInDialogAsync();
                return await _validator.ValidateFocusedDialogButtonAsync("Delete product");
            },
            async () =>
            {
                await _actor.TabForwardInDialogAsync();
                return await _validator.ValidateFocusedDialogButtonAsync("Cancel");
            },
            async () =>
            {
                await _actor.TabBackwardInDialogAsync();
                return await _validator.ValidateFocusedDialogButtonAsync("Delete product");
            });
    }

    // A failed refresh keeps the products already loaded on screen.
    public async Task<ValidationResult> RunLoadErrorWorkflowAsync()
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            EnableErrorsAndValidateAsync,
            async () =>
            {
                await _actor.SetErrorSimulationAsync(false);
                return await RetryLoadingAndValidateCountAsync(SeedProductCount);
            });
    }

    public async Task<ValidationResult> RunAddErrorWorkflowAsync(ProductDetails entered, ProductDetails shown)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            EnableErrorsAndValidateAsync,
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.SubmitAddProductAsync();
                return await _validator.ValidateSaveFailedAsync(SimulatedError, entered);
            },
            async () =>
            {
                await _actor.SetErrorSimulationAsync(false);
                await _actor.SubmitAddProductAsync();
                return await _validator.ValidateSaveSucceededAsync();
            },
            () => RetryLoadingAndValidateCountAsync(SeedProductCount + 1),
            () => _validator.ValidateProductRowAsync(shown));
    }

    public async Task<ValidationResult> RunEditErrorWorkflowAsync(
        ProductDetails original, ProductDetails entered, ProductDetails shown)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            EnableErrorsAndValidateAsync,
            () => OpenEditFormAndValidateAsync(original),
            async () =>
            {
                await _actor.PopulateProductAsync(entered);
                await _actor.SaveChangesAsync();
                return await _validator.ValidateSaveFailedAsync(SimulatedError, entered);
            },
            async () =>
            {
                await _actor.SetErrorSimulationAsync(false);
                await _actor.SaveChangesAsync();
                return await _validator.ValidateAddFormShownAsync();
            },
            () => RetryLoadingAndValidateCountAsync(SeedProductCount),
            () => _validator.ValidateProductRowAsync(shown));
    }

    public async Task<ValidationResult> RunDeleteErrorWorkflowAsync(ProductDetails product)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            EnableErrorsAndValidateAsync,
            () => OpenDeleteDialogAndValidateAsync(product),
            async () =>
            {
                await _actor.ConfirmDeleteAsync();
                return await _validator.ValidateDeleteFailedAsync(SimulatedError);
            },
            async () =>
            {
                await _actor.CancelDeleteAsync();
                return await _validator.ValidateProductRowAsync(product);
            },
            async () =>
            {
                await _actor.SetErrorSimulationAsync(false);
                return await OpenDeleteDialogAndValidateAsync(product);
            },
            async () =>
            {
                await _actor.ConfirmDeleteAsync();
                return await _validator.ValidateDeleteDialogClosedAsync();
            },
            () => RetryLoadingAndValidateCountAsync(SeedProductCount - 1),
            () => _validator.ValidateProductRemovedAsync(product.Sku));
    }

    private async Task<ValidationResult> OpenEditFormAndValidateAsync(ProductDetails original)
    {
        await _actor.OpenEditFormAsync(original.Sku);
        return await _validator.ValidateEditFormAsync(original);
    }

    private async Task<ValidationResult> OpenDeleteDialogAndValidateAsync(ProductDetails product)
    {
        await _actor.OpenDeleteDialogAsync(product.Sku);
        return await _validator.ValidateDeleteDialogAsync(product);
    }

    private async Task<ValidationResult> EnableErrorsAndValidateAsync()
    {
        await _actor.SetErrorSimulationAsync(true);
        return await RunStepsAsync(
            () => _validator.ValidateLoadFailedAsync(SimulatedError),
            () => _validator.ValidateProductCountAsync(SeedProductCount));
    }

    // The table is hidden while loading, so waiting for it means that the retry has finished.
    private async Task<ValidationResult> RetryLoadingAndValidateCountAsync(int expectedCount)
    {
        await _actor.RetryLoadingAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(expectedCount),
            () => _validator.ValidateNoLoadErrorAsync());
    }
}
