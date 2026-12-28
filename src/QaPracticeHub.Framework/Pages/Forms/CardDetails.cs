namespace QaPracticeHub.Framework.Pages.Forms;

// What is typed into the Card payment form.
public sealed record CardDetails(string Cardholder, string Number, string Expiry, string Cvc);
