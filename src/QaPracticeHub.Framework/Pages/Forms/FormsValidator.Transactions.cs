using QaPracticeHub.Framework.Base;

namespace QaPracticeHub.Framework.Pages.Forms;

// Transactions: card payment and shipping details.
public partial class FormsValidator
{
    public Task<ValidationResult> ValidatePaymentSuccessAsync(string lastFourDigits) =>
        ValidateSuccessAsync(Locators.PaymentSection, $"Payment authorized for card ending {lastFourDigits}.");

    public Task<ValidationResult> ValidatePaymentErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.PaymentSection, expectedMessage);

    public Task<ValidationResult> ValidateShippingSuccessAsync(string address, string city, string postalCode) =>
        ValidateSuccessAsync(Locators.ShippingSection, $"Order placed — shipping to {address}, {city} ({postalCode}).");

    public Task<ValidationResult> ValidateShippingErrorAsync(string expectedMessage) =>
        ValidateErrorAsync(Locators.ShippingSection, expectedMessage);
}
