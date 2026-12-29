using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Transactions: card payment and shipping details.
public partial class FormsValidator
{
    public Task<ValidationResult> ValidatePaymentSuccessAsync(string lastFourDigits) =>
        ValidateSuccessAsync(Locators.PaymentResult, $"Payment authorized for card ending {lastFourDigits}.");

    public Task<ValidationResult> ValidatePaymentErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.PaymentResult, expectedMessage);

    public Task<ValidationResult> ValidateShippingSuccessAsync(ShippingDetails shipping) =>
        ValidateSuccessAsync(Locators.ShippingResult, $"Order placed — shipping to {shipping.Address}, {shipping.City} ({shipping.PostalCode}).");

    public Task<ValidationResult> ValidateShippingErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.ShippingResult, expectedMessage);
}
