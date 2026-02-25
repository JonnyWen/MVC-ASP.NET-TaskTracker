using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Data;

namespace MyMvcApp.Controllers;

public class TodosController : Controller
{
    // GET /Todos
    [HttpGet]
    public IActionResult Index()
    {
        var items = TodoStore.GetAll();
        return View(items);
    }

    // POST /Todos/Add
    [HttpPost]
    public IActionResult Add(string title)
    {
        TodoStore.Add(title);
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Toggle/5
    [HttpPost]
    public IActionResult Toggle(int id)
    {
        TodoStore.ToggleDone(id);
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Delete/5
    [HttpPost]
    public IActionResult Delete(int id)
    {
        TodoStore.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}

