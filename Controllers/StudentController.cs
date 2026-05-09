using BaiTapTuan3.Models;
using Microsoft.AspNetCore.Mvc;

namespace BaiTapTuan3.Controllers
{
    public class StudentController : Controller
    {
        // GET: /Student/Index
        [HttpGet]
        public IActionResult Index()
        {
            return View(new StudentRegistration());
        }

        // POST: /Student/ShowKQ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ShowKQ(StudentRegistration student)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", student);
            }

            RegistrationStore.Add(student);
            int countSameMajor = RegistrationStore.CountByMajor(student.ChuyenNganh);

            ViewBag.SoLuong = countSameMajor;
            return View(student);
        }
    }
}
