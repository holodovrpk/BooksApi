using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BooksApi.Models;
using BooksApi.Services;

namespace BooksApi.Controllers
{
    // Атрибут обозначает, что это Web API-контроллер.
    // Включает автоматическую проверку моделей, корректные ответы 400/500,
    // привязку параметров и т.д.
    [ApiController]

    // Маршрут контроллера.
    // "api/[controller]" → [controller] заменяется именем класса без суффикса "Controller".
    //
    // Т.е. для BooksController маршрут будет:
    //      /api/books
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        // Ссылка на сервис-хранилище книг.
        // BookStorage — Singleton-сервис, который мы регистрировали в Program.cs.
        private BookStorage storage;

        // ерез конструктор получаем BookStorage из DI-контейнера.
        // ASP.NET Core автоматически передаст готовый объект BookStorage.
        public BooksController(BookStorage _storage)
        {
            storage = _storage;
        }

        [HttpGet] // обработка GET-запроса: /api/books
        public IActionResult GetAll()
        {
            var books = storage.Load(); // загружаем список книг из хранилища
            return Ok(books);           // возвращаем 200 OK + данные
        }

        [HttpGet("{id}")]        // обработка GET-запроса: /api/books/5
        public IActionResult GetById(int id)
        {
            var books = storage.Load();                     // загружаем все книги
            var book = books.FirstOrDefault(b => b.Id == id); // ищем книгу по Id

            if (book == null)
                return NotFound();                          // если не нашли → 404

            return Ok(book);                                // возвращаем найденную книгу
        }


        [HttpPost] // обработка POST-запроса: /api/books
        public IActionResult Create(Book newBook)
        {
            var books = storage.Load(); // загружаем список книг

            // генерируем новый Id (следующий после максимального)
            newBook.Id = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;

            books.Add(newBook);     // добавляем книгу в список
            storage.Save(books);    // сохраняем список обратно в JSON

            return Ok(newBook);     // возвращаем созданную книгу (200 OK)
        }

        [HttpDelete("{id}")]           // обработка DELETE-запроса: /api/books/5
        public IActionResult Delete(int id)
        {
            var books = storage.Load();                    // загружаем список книг
            var book = books.FirstOrDefault(b => b.Id == id); // ищем книгу по Id

            if (book == null)
                return NotFound();                         // если нет — возвращаем 404

            books.Remove(book);        // удаляем книгу
            storage.Save(books);       // сохраняем обновлённый список в JSON

            return Ok();               // возвращаем 200 OK без данных
        }
    }
}
