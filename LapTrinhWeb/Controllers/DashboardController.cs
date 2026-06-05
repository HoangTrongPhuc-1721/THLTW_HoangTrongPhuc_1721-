using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LapTrinhWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DashboardController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Hàm xử lý khi Admin bấm nút Đổi Banner
        [HttpPost]
        public async Task<IActionResult> UploadBanner(IFormFile bannerFile)
        {
            if (bannerFile != null && bannerFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string filePath = Path.Combine(uploadsFolder, "banner.jpg");

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await bannerFile.CopyToAsync(fileStream);
                }
                TempData["Success"] = "Đổi Banner thành công!";
            }
            return RedirectToAction("Index");
        }
    }
}