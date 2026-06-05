using BookstoreMvc.Models;
using BookstoreMvc.ViewModels;

namespace BookstoreMvc.Services;

public class BookService
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Isbn = "ISBN-001", Title = "Lập trình C# từ cơ bản đến nâng cao", Author = "Nguyen Van A", Genre = "Công nghệ", Publisher = "NXB Khoa học", Price = 150000, Stock = 25, MinStock = 5, PublishedAt = new DateTime(2022, 3, 10), LastUpdatedAt = DateTime.Now },
        new Book { Id = 2, Isbn = "ISBN-002", Title = "Clean Code - Viết code sạch", Author = "Robert C. Martin", Genre = "Công nghệ", Publisher = "NXB Trẻ", Price = 280000, Stock = 12, MinStock = 5, PublishedAt = new DateTime(2021, 6, 15), LastUpdatedAt = DateTime.Now },
        new Book { Id = 3, Isbn = "ISBN-003", Title = "Đắc nhân tâm", Author = "Dale Carnegie", Genre = "Kỹ năng sống", Publisher = "NXB Tổng hợp", Price = 95000, Stock = 3, MinStock = 5, PublishedAt = new DateTime(2020, 1, 20), LastUpdatedAt = DateTime.Now },
        new Book { Id = 4, Isbn = "ISBN-004", Title = "Tư duy nhanh và chậm", Author = "Daniel Kahneman", Genre = "Tâm lý học", Publisher = "NXB Lao động", Price = 210000, Stock = 0, MinStock = 3, PublishedAt = new DateTime(2019, 8, 5), LastUpdatedAt = DateTime.Now },
        new Book { Id = 5, Isbn = "ISBN-005", Title = "Harry Potter và Hòn đá Phù thủy", Author = "J.K. Rowling", Genre = "Tiểu thuyết", Publisher = "NXB Trẻ", Price = 120000, Stock = 40, MinStock = 10, PublishedAt = new DateTime(2023, 2, 14), LastUpdatedAt = DateTime.Now },
        new Book { Id = 6, Isbn = "ISBN-006", Title = "ASP.NET Core in Action", Author = "Andrew Lock", Genre = "Công nghệ", Publisher = "NXB Manning", Price = 450000, Stock = 8, MinStock = 5, PublishedAt = new DateTime(2022, 11, 1), LastUpdatedAt = DateTime.Now },
        new Book { Id = 7, Isbn = "ISBN-007", Title = "Nhà giả kim", Author = "Paulo Coelho", Genre = "Tiểu thuyết", Publisher = "NXB Hội Nhà Văn", Price = 85000, Stock = 2, MinStock = 5, PublishedAt = new DateTime(2021, 4, 22), LastUpdatedAt = DateTime.Now },
    };

    public List<Book> GetAll() => _books.ToList();

    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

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
            Isbn = $"ISBN-{newId:000}",
            Title = model.Title,
            Author = model.Author,
            Genre = model.Genre,
            Publisher = model.Publisher,
            Price = model.Price,
            Stock = model.Stock,
            MinStock = model.MinStock,
            PublishedAt = DateTime.Now,
            LastUpdatedAt = DateTime.Now
        };
        _books.Add(book);
        return book;
    }

    public string GetStockStatus(Book book)
    {
        if (book.Stock == 0) return "Hết hàng";
        if (book.Stock < book.MinStock) return "Sắp hết";
        return "Còn hàng";
    }
}
