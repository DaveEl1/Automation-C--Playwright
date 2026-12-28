using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

// Transactions: card payment and shipping details.
public partial class FormsActor
{
    public async Task PopulatePaymentAsync(string cardholder, string cardNumber, string expiry, string cvc)
    {
        await TypeTextAction.TypeAsync(Locators.CardholderInput, cardholder);
        await TypeTextAction.TypeAsync(Locators.CardNumberInput, cardNumber);
        await TypeTextAction.TypeAsync(Locators.CardExpiryInput, expiry);
        await TypeTextAction.TypeAsync(Locators.CardCvcInput, cvc);
    }

    public Task SubmitPaymentAsync() => ClickAction.ClickAsync(Locators.PayButton);

    public async Task PopulateShippingAsync(string fullName, string address, string city, string postalCode)
    {
        await TypeTextAction.TypeAsync(Locators.ShippingNameInput, fullName);
        await TypeTextAction.TypeAsync(Locators.ShippingAddressInput, address);
        await TypeTextAction.TypeAsync(Locators.ShippingCityInput, city);
        await TypeTextAction.TypeAsync(Locators.ShippingPostalCodeInput, postalCode);
    }

    public Task SubmitShippingAsync() => ClickAction.ClickAsync(Locators.PlaceOrderButton);
}
