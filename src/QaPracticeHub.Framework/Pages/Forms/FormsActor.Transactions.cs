using QaPracticeHub.Framework.Base.Actions;

namespace QaPracticeHub.Framework.Pages.Forms;

// Transactions: card payment and shipping details.
public partial class FormsActor
{
    public async Task PopulatePaymentAsync(CardDetails card)
    {
        await TypeTextAction.TypeAsync(Locators.CardholderInput, card.Cardholder);
        await TypeTextAction.TypeAsync(Locators.CardNumberInput, card.Number);
        await TypeTextAction.TypeAsync(Locators.CardExpiryInput, card.Expiry);
        await TypeTextAction.TypeAsync(Locators.CardCvcInput, card.Cvc);
    }

    public Task SubmitPaymentAsync() => ClickAction.ClickAsync(Locators.PayButton);

    public async Task PopulateShippingAsync(ShippingDetails shipping)
    {
        await TypeTextAction.TypeAsync(Locators.ShippingNameInput, shipping.FullName);
        await TypeTextAction.TypeAsync(Locators.ShippingAddressInput, shipping.Address);
        await TypeTextAction.TypeAsync(Locators.ShippingCityInput, shipping.City);
        await TypeTextAction.TypeAsync(Locators.ShippingPostalCodeInput, shipping.PostalCode);
    }

    public Task SubmitShippingAsync() => ClickAction.ClickAsync(Locators.PlaceOrderButton);
}
