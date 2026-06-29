using Microsoft.AspNetCore.Mvc;
using GSULibrary.Models;

namespace GSULibrary.Controllers
{
    public class BookController : Controller
    {
        private GSUBookContext context { get; set; }

        public BookController(GSUBookContext ctx) => context = ctx;

        [HttpGet]
        public IActionResult AddEdit()
        {
            return View(new GSUBook());
        }

        [HttpPost]
        public IActionResult AddEdit(GSUBook book)
        {
            if (ModelState.IsValid)
            {
                context.Books.Add(book);
                context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View(book);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var book = context.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(GSUBook book)
        {
            if (ModelState.IsValid)
            {
                context.Books.Update(book);
                context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View(book);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var book = context.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult Delete(GSUBook book)
        {
            context.Books.Remove(book);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}
