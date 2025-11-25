using Microsoft.AspNetCore.Mvc;
using NetCoreMVCApp.Models;

namespace NetCoreMVCApp.Controllers
{
    public class RegisterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult User(Register register)
        {
            if (ModelState.IsValid)
            {
                TempData["Sucess"] = "User Registration is Successfully";
                return RedirectToAction("Index");
            }

            return View("Index", register);
        }


    }

}
