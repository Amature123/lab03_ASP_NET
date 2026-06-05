using BookstoreMvc.Models;
using BookstoreMvc.ViewModels;

namespace BookstoreMvc.Services;

public class BookService
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Isbn = "BK-FIC-001", Title = "Đắc Nhân Tâm", Author = "Dale Carnegie", Genre = "Kỹ năng sống", Publisher = "NXB Tổng hợp TP.HCM", Price = 88000, Quantity = 25, MinStock = 5, LastUpdatedAt = new DateTime(2025, 5, 10, 8, 30, 0) },
        new Book { Id = 2, Isbn = "BK-NOV-002", Title = "Nhà Giả Kim", Author = "Paulo Coelho", Genre = "Tiểu thuyết", Publisher = "NXB Hội Nhà Văn", Price = 75000, Quantity = 3, MinStock = 5, LastUpdatedAt = new DateTime(2025, 5, 10, 8, 30, 0) },
        new Book { Id = 3, Isbn = "BK-SCI-003", Title = "Lược Sử Thời Gian", Author = "Stephen Hawking", Genre = "Khoa học", Publisher = "NXB Trẻ", Price = 120000, Quantity = 0, MinStock = 3, LastUpdatedAt = new DateTime(2025, 5, 10, 8, 30, 0) },
        new Book { Id = 4, Isbn = "BK-BIO-004", Title = "Steve Jobs", Author = "Walter Isaacson", Genre = "Tiểu sử", Publisher = "NXB Thế Giới", Price = 195000, Quantity = 12, MinStock = 4, LastUpdatedAt = new DateTime(2025, 5, 10, 8, 30, 0) },
        new Book { Id = 5, Isbn = "BK-PHI-005", Title = "Sapiens: Lược Sử Loài Người", Author = "Yuval Noah Harari", Genre = "Lịch sử", Publisher = "NXB Tri Thức", Price = 175000, Quantity = 2, MinStock = 5, LastUpdatedAt = new DateTime(2025, 5, 10, 8, 30, 0) },
        new Book { Id = 6, Isbn = "BK-PRG-006", Title = "Clean Code", Author = "Robert C. Martin", Genre = "Công nghệ", Publisher = "NXB Lao Động", Price = 220000, Quantity = 8, MinStock = 3, LastUpdatedAt = new DateTime(2025, 5, 10, 8, 30, 0) },
        new Book { Id = 7, Isbn = "BK-CHD-007", Title = "Hoàng Tử Bé", Author = "Antoine de Saint-Exupéry", Genre = "Thiếu nhi", Publisher = "NXB Kim Đồng", Price = 55000, Quantity = 30, MinStock = 10, LastUpdatedAt = new DateTime(2025, 5, 10, 8, 30, 0) },
    };

    public List<Book> GetAll() => _books.ToList();

    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

    public BookStatsViewModel GetStats()
    {
        return new BookStatsViewModel
        {
            TotalBooks = _books.Count,
            TotalQuantity = _books.Sum(b => b.Quantity),
            TotalInventoryValue = _books.Sum(b => b.Price * b.Quantity),
            OutOfStockCount = _books.Count(b => b.Quantity <= 0),
            NeedReorderCount = _books.Count(b => b.Quantity > 0 && b.Quantity <= b.MinStock)
        };
    }

    public List<Book> Search(string? keyword, decimal? minPrice)
    {
        var query = _books.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(b =>
                b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Genre.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Publisher.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Isbn.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }
        if (minPrice.HasValue)
        {
            query = query.Where(b => b.Price >= minPrice.Value);
        }
        return query.ToList();
    }

    public Book Create(BookCreateViewModel model)
    {
        var newId = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
        var book = new Book
        {
            Id = newId,
            Isbn = $"BK-NEW-{newId:000}",
            Title = model.Title,
            Author = model.Author,
            Genre = model.Genre,
            Publisher = model.Publisher,
            Price = model.Price,
            Quantity = model.Quantity,
            MinStock = model.MinStock,
            LastUpdatedAt = DateTime.Now
        };
        _books.Add(book);
        return book;
    }
}
