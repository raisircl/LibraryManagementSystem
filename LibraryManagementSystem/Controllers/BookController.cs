using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepo _bookRepo;

        public BookController(IBookRepo bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public IActionResult Index()
        {
            var books = _bookRepo.GetBooks();
            return View(books);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _bookRepo.CreateBook(book);
                return RedirectToAction("Index");
            }
            return View(book);
        }
        
        [HttpGet]
        public IActionResult Details(int id)
        {
            var book = _bookRepo.GetBooks().FirstOrDefault(b => b.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);

        }
        public IActionResult Delete(int id)
        {
            var book = _bookRepo.GetBooks().FirstOrDefault(b => b.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            _bookRepo.DeleteBook(book);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var book = _bookRepo.GetBooks().FirstOrDefault(b => b.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                _bookRepo.UpdateBook(book);
                return RedirectToAction("Index");
            }
            return View(book);
        }
    }
}
