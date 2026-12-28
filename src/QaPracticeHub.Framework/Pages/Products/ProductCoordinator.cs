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
            () => _validator.ValidateProductCountAsync(SeedProductCount + 1));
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

    // The edit form is opened first, because turning errors on hides the table and its Edit buttons.
    public async Task<ValidationResult> RunEditErrorWorkflowAsync(
        ProductDetails original, ProductDetails entered, ProductDetails shown)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenEditFormAndValidateAsync(original),
            EnableErrorsAndValidateAsync,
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

    // The dialog is opened first, for the same reason, so the toggle is then switched from the keyboard.
    public async Task<ValidationResult> RunDeleteErrorWorkflowAsync(ProductDetails product)
    {
        await Page.GoToAsync();
        return await RunStepsAsync(
            () => _validator.ValidateProductCountAsync(SeedProductCount),
            () => OpenDeleteDialogAndValidateAsync(product),
            async () =>
            {
                await _actor.SwitchErrorSimulationByKeyboardAsync();
                await _actor.ConfirmDeleteAsync();
                return await _validator.ValidateDeleteFailedAsync(SimulatedError);
            },
            async () =>
            {
                await _actor.SwitchErrorSimulationByKeyboardAsync();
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
        return await _validator.ValidateLoadFailedAsync(SimulatedError);
    }

    private async Task<ValidationResult> RetryLoadingAndValidateCountAsync(int expectedCount)
    {
        await _actor.RetryLoadingAsync();
        return await _validator.ValidateProductCountAsync(expectedCount);
    }
}
