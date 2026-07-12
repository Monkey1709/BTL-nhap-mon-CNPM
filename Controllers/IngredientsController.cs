using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Models;

namespace ChazhiduWMS.Controllers
{
    public class IngredientsController : Controller
    {
        private static List<Ingredient> _fakeData = new List<Ingredient>
        {
            new Ingredient { Id = 1, Name = "Hoa cúc khô", Category = "Trà hoa", Unit = "gói", Price = 45000, Quantity = 120, MinThreshold = 20, ExpiryDate = DateTime.Now.AddMonths(6) },
            new Ingredient { Id = 2, Name = "Trà ô long", Category = "Trà lá", Unit = "hộp", Price = 60000, Quantity = 8, MinThreshold = 10, ExpiryDate = DateTime.Now.AddMonths(3) },
            new Ingredient { Id = 3, Name = "Túi lọc trà", Category = "Vật tư đóng gói", Unit = "túi", Price = 15000, Quantity = 0, MinThreshold = 5, ExpiryDate = null },
        };

        public IActionResult Index(string search)
        {
            var data = _fakeData.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return View(data.ToList());
        }

        [HttpGet]
        public IActionResult Create() => View(new Ingredient());

        [HttpPost]
        public IActionResult Create(Ingredient model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Id = _fakeData.Max(x => x.Id) + 1;
            _fakeData.Add(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _fakeData.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Ingredient model)
        {
            if (!ModelState.IsValid) return View(model);

            var item = _fakeData.FirstOrDefault(x => x.Id == model.Id);
            if (item != null)
            {
                item.Name = model.Name;
                item.Category = model.Category;
                item.Unit = model.Unit;
                item.Price = model.Price;
                item.Quantity = model.Quantity;
                item.MinThreshold = model.MinThreshold;
                item.ExpiryDate = model.ExpiryDate;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _fakeData.FirstOrDefault(x => x.Id == id);
            if (item != null) _fakeData.Remove(item);

            return RedirectToAction(nameof(Index));
        }
    }
}