namespace QaPracticeHub.Framework.Pages.Forms;

// The filters set in the Search & filter form. Empty text leaves that filter off.
public sealed record SearchFilters(
    string Query, SearchCategory Category, string MinPrice, string MaxPrice, bool InStockOnly);
