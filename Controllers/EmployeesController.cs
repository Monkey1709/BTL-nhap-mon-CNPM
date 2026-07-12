using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Models;

namespace ChazhiduWMS.Controllers
{
    public class EmployeesController : Controller
    {
        private static List<Employee> _fakeData = new List<Employee>
        {
            new Employee { Id = 1, Username = "admin01", FullName = "Nguyễn Văn Admin", Email = "admin01@chazhidu.vn", PhoneNumber = "0901111111", Role = "Admin", IsActive = true },
            new Employee { Id = 2, Username = "ql01", FullName = "Trần Thị Quản Lý", Email = "ql01@chazhidu.vn", PhoneNumber = "0902222222", Role = "QuanLyKho", IsActive = true },
            new Employee { Id = 3, Username = "nv01", FullName = "Lê Văn Nhân Viên", Email = "nv01@chazhidu.vn", PhoneNumber = "0903333333", Role = "NhanVienKho", IsActive = true },
            new Employee { Id = 4, Username = "kt01", FullName = "Phạm Thị Kế Toán", Email = "kt01@chazhidu.vn", PhoneNumber = "0904444444", Role = "KeToan", IsActive = false },
        };

        public IActionResult Index(string search)
        {
            var data = _fakeData.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(x =>
                    x.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Username.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return View(data.ToList());
        }

        [HttpGet]
        public IActionResult Create() => View(new Employee());

        [HttpPost]
        public IActionResult Create(Employee model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Id = _fakeData.Any() ? _fakeData.Max(x => x.Id) + 1 : 1;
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
        public IActionResult Edit(Employee model)
        {
            if (!ModelState.IsValid) return View(model);

            var item = _fakeData.FirstOrDefault(x => x.Id == model.Id);
            if (item != null)
            {
                item.Username = model.Username;
                item.FullName = model.FullName;
                item.Email = model.Email;
                item.PhoneNumber = model.PhoneNumber;
                item.Role = model.Role;
                item.IsActive = model.IsActive;
                if (!string.IsNullOrEmpty(model.Password))
                {
                    item.Password = model.Password;
                }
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