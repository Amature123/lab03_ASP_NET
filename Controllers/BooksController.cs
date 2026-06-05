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

    public IActionResult Index()
    {
        var books = _bookService.GetAll()
            .Select(ToListItemViewModel)
            .ToList();
        return View(books);
    }

    public IActionResult Detail(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null) return NotFound($"Không tìm thấy sách có id = {id}");

        var viewModel = new BookDetailViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Publisher = book.Publisher,
            Price = book.Price,
            Quantity = book.Quantity,
            MinStock = book.MinStock,
            LastUpdatedAt = book.LastUpdatedAt
        };
        return View(viewModel);
    }

    public IActionResult Stats()
    {
        var stats = _bookService.GetStats();
        return View(stats);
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
        var viewModel = new BookCreateViewModel { Quantity = 1, MinStock = 1 };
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

    private static BookListItemViewModel ToListItemViewModel(Models.Book book) => new()
    {
        Id = book.Id,
        Isbn = book.Isbn,
        Title = book.Title,
        Author = book.Author,
        Genre = book.Genre,
        Price = book.Price,
        Quantity = book.Quantity,
        MinStock = book.MinStock
    };
}
