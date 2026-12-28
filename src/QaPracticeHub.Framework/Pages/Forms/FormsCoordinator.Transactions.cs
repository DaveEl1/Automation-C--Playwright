using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Transactions: card payment and shipping details.
public partial class FormsCoordinator
{
    public async Task<ValidationResult> RunPaymentWorkflowAsync(
        string cardholder, string cardNumber, string expiry, string cvc, string expectedLastFourDigits)
    {
        await Page.GoToAsync();
        await _actor.PopulatePaymentAsync(cardholder, cardNumber, expiry, cvc);
        await _actor.SubmitPaymentAsync();
        return await _validator.ValidatePaymentSuccessAsync(expectedLastFourDigits);
    }

    public async Task<ValidationResult> RunInvalidPaymentWorkflowAsync(
        string cardholder, string cardNumber, string expiry, string cvc, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulatePaymentAsync(cardholder, cardNumber, expiry, cvc);
        await _actor.SubmitPaymentAsync();
        return await _validator.ValidatePaymentErrorAsync(expectedError);
    }

    public async Task<ValidationResult> RunShippingWorkflowAsync(string fullName, string address, string city, string postalCode)
    {
        await Page.GoToAsync();
        await _actor.PopulateShippingAsync(fullName, address, city, postalCode);
        await _actor.SubmitShippingAsync();
        return await _validator.ValidateShippingSuccessAsync(address, city, postalCode);
    }

    public async Task<ValidationResult> RunInvalidShippingWorkflowAsync(
        string fullName, string address, string city, string postalCode, string expectedError)
    {
        await Page.GoToAsync();
        await _actor.PopulateShippingAsync(fullName, address, city, postalCode);
        await _actor.SubmitShippingAsync();
        return await _validator.ValidateShippingErrorAsync(expectedError);
    }
}
