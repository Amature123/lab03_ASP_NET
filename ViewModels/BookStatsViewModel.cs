namespace BookstoreMvc.ViewModels;

public class BookStatsViewModel
{
    public int TotalBooks { get; set; }
    public int TotalStock { get; set; }
    public string TotalValueText { get; set; } = "";
    public int InStockCount { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public List<BookListItemViewModel> LowStockBooks { get; set; } = new();
}
