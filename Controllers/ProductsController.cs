using Microsoft.AspNetCore.Mvc;
using MvcDemo.Models;//assuming you have a Models folder with Product model

namespace MvcDemo.Controllers
{
    public class ProductsController : Controller
    {//controllers are responsible for handling user requests and returning responses


        // GET: Products/Index
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { id = 1, Name = "Laptop", Price = 999.00M },
                new Product { id = 2, Name = "Mouse", Price = 250.00M },
                new Product { id = 3, Name = "Printer", Price = 550.00M }
            };
            return View(products);//passing products to the view
        }



        // GET: Products/Create(Displying form)
        public IActionResult Create()
        {
            return View();//returns the view for creating a new product via from
        }

        //post: Products/Create(handling form submission)
        [HttpPost]
        public IActionResult Create(Product products)
        {
            if (ModelState.IsValid)//checking the validation rules
            {
                //saving the database
                
                return RedirectToAction("Index");
                //redirecting to index action aftre successful creation
            }
            return View(products);//showing the form again with validation errors
        }
    }
}
