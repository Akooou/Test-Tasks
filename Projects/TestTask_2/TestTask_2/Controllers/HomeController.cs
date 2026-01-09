using Microsoft.AspNetCore.Mvc;
using TestTask_2.Models;

namespace TestTask_2.Controllers
{
    public class HomeController : Controller
    {
        
        public static List<Item> Data = new List<Item>()
        {
            new Item { Id = 1, Name = "Первая папка", ParentId = null },
            new Item { Id = 2, Name = "Вторая папка", ParentId = null },
            new Item { Id = 3, Name = "Подпапка 1.1", ParentId = 1 }
        };

        public IActionResult Index()
        {
            
            var items = Data.Where(x => x.ParentId == null).ToList();
            return View(items);
        }

        
        public IActionResult GetChildren(int pid)
        {
            var children = Data.Where(x => x.ParentId == pid).ToList();
            
            return PartialView("_Node", children);
        }

        public IActionResult Save(int id, string name, int? pid)
        {
            if (id == 0) 
            {
                int nextId = Data.Count > 0 ? Data.Max(x => x.Id) + 1 : 1;
                Data.Add(new Item { Id = nextId, Name = name, ParentId = pid });
            }
            else 
            {
                var row = Data.FirstOrDefault(x => x.Id == id);
                if (row != null) row.Name = name;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var item = Data.FirstOrDefault(x => x.Id == id);
            if (item != null) Data.Remove(item);
            return RedirectToAction("Index");
        }
    }
}