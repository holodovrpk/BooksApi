using BooksApi.Services;

namespace BooksApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Создаём "строитель" приложения — он готовит DI-контейнер, настройки и инфраструктуру.
            var builder = WebApplication.CreateBuilder(args);
            // Регистрируем сервис BookStorage как Singleton.
            // Это означает, что в приложении будет существовать только ОДИН объект BookStorage,
            // и он будет доступен во всех контроллерах.
            builder.Services.AddSingleton<BookStorage>();

            builder.WebHost.UseUrls("http://0.0.0.0:5293"); // для доступности во всей сети
            // Добавляем поддержку контроллеров.
            // Без этого атрибуты [ApiController], [HttpGet], [HttpPost] и др. работать не будут.
            builder.Services.AddControllers();
            // Создаём само приложение на основе настроек builder.
            var app = builder.Build();
            // Включаем маршрутизацию контроллеров.
            // Теперь ASP.NET Core автоматически найдёт классы вида
            //     BooksController : ControllerBase
            // и сопоставит им маршруты:
            //     GET  /api/books
            //     POST /api/books
            // и т.д.
            app.MapControllers();
            // ▶ Запуск приложения
            app.Run();
        }
    }
}
