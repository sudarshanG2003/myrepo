using Microsoft.AspNetCore.Mvc;
using NetCoreMVCApp.Models;

namespace NetCoreMVCApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
       
        public IActionResult Create (ProductController product)
        {
            if (ModelState.IsValid)
            {
                ViewData["sucess"] = "Record Save Sucessfully";
            }
            return RedirectToAction("Index");
        }
        public JsonResult Products()
        {
            Product product = new Product();

            product.ProductName = "Mango";
            product.CompanyName = "SNR Rarming";
            product.Price = 30;
            return Json(product);

        }
        public ActionResult Pack()
        {
           
            return View();
        }
        public ContentResult Notification()
        { 

            return Content("4 Notification Send");
        }
        public ViewResult ProductStatus()
        {
            return View();
        }
        //public FileResult CountryExport()
        //{ 
        //    byte[] fileData;
        //    return File(fileData, "Application/json");

        //}
        public IActionResult _CommonContent()
        {
            return PartialView();
        }




    }

}
