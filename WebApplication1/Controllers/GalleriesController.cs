using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GalleriesController : ControllerBase
    {
        [HttpPost]
        [Route("upload")]
        public async Task<IActionResult> UploadImage([FromBody] UploadImage model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Photo))
                    return BadRequest(new { error = "Поле Photo не може бути порожнім." });

                // Генеруємо випадкове ім'я файлу з розширенням .jpg
                string fileName = $"{Path.GetRandomFileName()}.jpg";

                // Якщо рядок містить префікс data:image/...;base64, — відрізаємо його
                string base64Data = model.Photo.Contains(',')
                    ? model.Photo.Split(',')[1]
                    : model.Photo;

                // Перетворюємо рядок Base64 назад у масив байтів
                byte[] bytes = Convert.FromBase64String(base64Data);

                // Завантажуємо зображення у пам'ять через бібліотеку ImageSharp
                using Image image = Image.Load(bytes);

                // Зменшуємо зображення так, щоб сторона не перевищувала 600 px,
                // зберігаючи початкові пропорції (ResizeMode.Max)
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(600, 600),
                    Mode = ResizeMode.Max
                }));

                // Формуємо шлях збереження у папку "uploads" і зберігаємо файл
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                Directory.CreateDirectory(uploadsFolder);
                string fileSave = Path.Combine(uploadsFolder, fileName);

                await image.SaveAsJpegAsync(fileSave);

                // Повертаємо клієнту відносний URL, за яким фото доступне через UseStaticFiles
                return Ok(new { image = $"/images/{fileName}" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    // Модель запиту з полем Photo (зображення у форматі Base64)
    public class UploadImage
    {
        public string Photo { get; set; } = string.Empty;
    }
}