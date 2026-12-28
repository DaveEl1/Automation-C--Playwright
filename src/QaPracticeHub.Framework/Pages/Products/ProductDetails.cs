namespace QaPracticeHub.Framework.Pages.Products;

// A product as text: either as typed into the form (price "89.5") or as shown in its table row (price "$89.50").
public sealed record ProductDetails(string Name, string Sku, string Category, string Price, string Stock)
{
    public static ProductDetails Empty { get; } = new("", "", "", "", "");
}
