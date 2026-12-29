using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Pages.Forms;

// Transactions: card payment and shipping details.
public partial class FormsLocators
{
    public ILocator PaymentSection => FormSection("Card payment");
    public ILocator CardholderInput => PaymentSection.Locator("#pay-cardholder");
    public ILocator CardNumberInput => PaymentSection.Locator("#pay-card-number");
    public ILocator CardExpiryInput => PaymentSection.Locator("#pay-expiry");
    public ILocator CardCvcInput => PaymentSection.Locator("#pay-cvc");
    public ILocator PayButton => PaymentSection.GetByRole(AriaRole.Button, new() { Name = "Pay $49.00" });
    public ILocator PaymentResult => PaymentSection.GetByTestId("payment-result");

    public ILocator ShippingSection => FormSection("Shipping details");
    public ILocator ShippingNameInput => ShippingSection.Locator("#checkout-name");
    public ILocator ShippingAddressInput => ShippingSection.Locator("#checkout-address");
    public ILocator ShippingCityInput => ShippingSection.Locator("#checkout-city");
    public ILocator ShippingPostalCodeInput => ShippingSection.Locator("#checkout-postal");
    public ILocator PlaceOrderButton => ShippingSection.GetByRole(AriaRole.Button, new() { Name = "Place order" });
    public ILocator ShippingResult => ShippingSection.GetByTestId("checkout-result");
}
