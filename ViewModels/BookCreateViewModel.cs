using System.ComponentModel.DataAnnotations;

namespace BookstoreMvc.ViewModels;

public class BookCreateViewModel
{
    [Required(ErrorMessage = "Tên sách không được để trống")]
    [StringLength(200, ErrorMessage = "Tên sách không được vượt quá 200 ký tự")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Tác giả không được để trống")]
    [StringLength(100, ErrorMessage = "Tên tác giả không được vượt quá 100 ký tự")]
    public string Author { get; set; } = "";

    [Required(ErrorMessage = "Thể loại không được để trống")]
    public string Genre { get; set; } = "";

    [Required(ErrorMessage = "Nhà xuất bản không được để trống")]
    public string Publisher { get; set; } = "";

    [Range(1000, 10000000, ErrorMessage = "Giá bán phải từ 1.000 đến 10.000.000")]
    public decimal Price { get; set; }

    [Range(0, 10000, ErrorMessage = "Số lượng tồn phải từ 0 đến 10.000")]
    public int Stock { get; set; }

    [Range(0, 10000, ErrorMessage = "Mức tồn tối thiểu phải từ 0 đến 10.000")]
    public int MinStock { get; set; }
}
