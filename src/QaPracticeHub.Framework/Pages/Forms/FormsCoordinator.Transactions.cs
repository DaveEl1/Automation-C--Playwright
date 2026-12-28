using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Transactions: card payment and shipping details.
public partial class FormsCoordinator
{
    public async Task<ValidationResult> RunPaymentWorkflowAsync(CardDetails card, string expectedLastFourDigits)
    {
        await Page.GoToAsync();
        await _actor.PopulatePaymentAsync(card);
        await _actor.SubmitPaymentAsync();
        return await _validator.ValidatePaymentSuccessAsync(expectedLastFourDigits);
    }

    public async Task<ValidationResult> RunInvalidPaymentWorkflowAsync(CardDetails card, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulatePaymentAsync(card);
        await _actor.SubmitPaymentAsync();
        return await _validator.ValidatePaymentErrorAsync(expectedError);
    }

    public async Task<ValidationResult> RunShippingWorkflowAsync(ShippingDetails shipping)
    {
        await Page.GoToAsync();
        await _actor.PopulateShippingAsync(shipping);
        await _actor.SubmitShippingAsync();
        return await _validator.ValidateShippingSuccessAsync(shipping);
    }

    public async Task<ValidationResult> RunInvalidShippingWorkflowAsync(ShippingDetails shipping, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateShippingAsync(shipping);
        await _actor.SubmitShippingAsync();
        return await _validator.ValidateShippingErrorAsync(expectedError);
    }
}
