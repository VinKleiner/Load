using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Підключаємо підтримку контролерів (щоб працював GalleriesController)
builder.Services.AddControllers();

var app = builder.Build();

//app.UseHttpsRedirection();

// Створюємо папку "uploads" для збереження завантажених фото
string folderName = "uploads";
var dir = Directory.GetCurrentDirectory();
string pathFolder = Path.Combine(dir, folderName);
Directory.CreateDirectory(pathFolder);

// Відкриваємо доступ до файлів із папки "uploads" за адресою "/images"
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(pathFolder),
    RequestPath = "/images"
});

app.UseAuthorization();

// Реєструємо маршрути контролерів (наприклад, api/Galleries/upload)
app.MapControllers();

app.Run();