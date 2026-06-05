using BookstoreMvc.Services;
using BookstoreMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreMvc.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    private BookListItemViewModel ToListItemViewModel(Models.Book b) => new()
    {
        Id = b.Id,
        Isbn = b.Isbn,
        Title = b.Title,
        Author = b.Author,
        Genre = b.Genre,
        Publisher = b.Publisher,
        PriceText = b.Price.ToString("N0") + " đ",
        Stock = b.Stock,
        StockStatus = _bookService.GetStockStatus(b)
    };

    [HttpGet]
    public IActionResult Index()
    {
        var viewModel = _bookService.GetAll()
            .Select(ToListItemViewModel)
            .ToList();
        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Detail(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null) return NotFound();

        var viewModel = new BookDetailViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Publisher = book.Publisher,
            PriceText = book.Price.ToString("N0") + " đ",
            Stock = book.Stock,
            MinStock = book.MinStock,
            StockStatus = _bookService.GetStockStatus(book),
            PublishedAt = book.PublishedAt.ToString("dd/MM/yyyy"),
            LastUpdatedAt = book.LastUpdatedAt.ToString("dd/MM/yyyy HH:mm")
        };
        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Stats()
    {
        var books = _bookService.GetAll();
        var listItems = books.Select(ToListItemViewModel).ToList();
        var totalValue = books.Sum(b => b.Price * b.Stock);

        var viewModel = new BookStatsViewModel
        {
            TotalBooks = books.Count,
            TotalStock = books.Sum(b => b.Stock),
            TotalValueText = totalValue.ToString("N0") + " đ",
            InStockCount = books.Count(b => _bookService.GetStockStatus(b) == "Còn hàng"),
            LowStockCount = books.Count(b => _bookService.GetStockStatus(b) == "Sắp hết"),
            OutOfStockCount = books.Count(b => _bookService.GetStockStatus(b) == "Hết hàng"),
            LowStockBooks = listItems.Where(b => b.StockStatus is "Sắp hết" or "Hết hàng").ToList()
        };
        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Search(string? keyword, decimal? minPrice)
    {
        var books = _bookService.Search(keyword, minPrice)
            .Select(ToListItemViewModel)
            .ToList();

        var viewModel = new BookSearchViewModel
        {
            Keyword = keyword ?? "",
            MinPrice = minPrice,
            Books = books
        };
        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new BookCreateViewModel { Stock = 1, MinStock = 1 };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        _bookService.Create(model);
        TempData["SuccessMessage"] = "Đã thêm sách thành công.";
        return RedirectToAction(nameof(Index));
    }
}
