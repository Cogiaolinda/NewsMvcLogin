using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsMvcLogin.Models;

namespace NewsMvcLogin.Controllers;

public class HomeController : Controller
{
    private static readonly List<NewsArticle> Articles = new()
    {
        new NewsArticle { Id = 1, Title = "Công nghệ AI đang thay đổi cách học lập trình", Category = "Công nghệ", Summary = "AI giúp sinh viên tra cứu kiến thức, luyện code và sửa lỗi nhanh hơn.", Content = "Trí tuệ nhân tạo đang được ứng dụng rộng rãi trong giáo dục, đặc biệt là học lập trình.", ImageUrl = "/images/news-1.svg", PublishedAt = DateTime.Now.AddDays(-1) },
        new NewsArticle { Id = 2, Title = "ASP.NET Core MVC phù hợp để xây dựng website tin tức", Category = "Lập trình Web", Summary = "Mô hình MVC giúp tách rõ dữ liệu, giao diện và xử lý logic.", Content = "ASP.NET Core MVC gồm Model, View và Controller. Đây là nền tảng phù hợp để xây dựng website tin tức.", ImageUrl = "/images/news-2.svg", PublishedAt = DateTime.Now.AddDays(-2) },
        new NewsArticle { Id = 3, Title = "Bảo mật form đăng nhập và đăng ký", Category = "Bảo mật", Summary = "Hash mật khẩu, validate input và chống CSRF là các phần quan trọng.", Content = "Khi làm đăng nhập, không lưu mật khẩu dạng plain text. Nên hash mật khẩu, kiểm tra dữ liệu đầu vào và dùng ValidateAntiForgeryToken để giảm rủi ro CSRF.", ImageUrl = "/images/news-3.svg", PublishedAt = DateTime.Now.AddDays(-3) }
    };

    public IActionResult Index(string? keyword)
    {
        var result = Articles.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            result = result.Where(a => a.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) || a.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }
        ViewBag.Keyword = keyword;
        return View(result.OrderByDescending(a => a.PublishedAt).ToList());
    }

    [Authorize]
    public IActionResult Details(int id)
    {
        var article = Articles.FirstOrDefault(a => a.Id == id);
        if (article == null) return NotFound();
        return View(article);
    }

    public IActionResult About() => View();
}
