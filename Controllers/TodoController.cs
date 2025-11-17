using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TodoController : Controller
    {
        private static List<TodoItem> Todos = new List<TodoItem>();
        public IActionResult Index()
        {
            return View(Todos);
        }
        [HttpPost]
        public IActionResult Add(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                Todos.Add(new TodoItem
                {
                    Id = Todos.Count + 1,
                    Title = title,
                    IsDone = false
                });
            }
            return RedirectToAction("Index");
        }
        public IActionResult Toggle(int id)
        {
            var item = Todos.FirstOrDefault(t => t.Id == id);
            if (item != null)
                item.IsDone = !item.IsDone;
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var item = Todos.FirstOrDefault(t => t.Id == id);
            if (item != null)
                Todos.Remove(item);
            return RedirectToAction("Index");
        }
    }
}
