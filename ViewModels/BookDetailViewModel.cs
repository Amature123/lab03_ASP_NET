namespace BookstoreMvc.ViewModels;

public class BookDetailViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string PriceText { get; set; } = "";
    public int Stock { get; set; }
    public int MinStock { get; set; }
    public string StockStatus { get; set; } = "";
    public string PublishedAt { get; set; } = "";
    public string LastUpdatedAt { get; set; } = "";
}
