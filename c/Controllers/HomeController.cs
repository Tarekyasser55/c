using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Demo11.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        //public ContentResult Index()
        //{
        //    //var result = new ContentResult();

        //    //result.ContentType = "hello from home";
        //    //result.StatusCode = (int)HttpStatusCode.OK;

        //    return Content("hello again from home");

        //}
        public IActionResult Index()
        {
            return View();
        }



        //public RedirectResult update() { 

        //    var URl= new RedirectResult("https://www.google.com");
        //    return URl;

        //}
        [HttpGet]
        public IActionResult Privacy() { 
        
            return View();
        
        }

        public IActionResult ContactUs()
        {

            return View();

        }

        public IActionResult AboutUs()
        {

            return View();

        }

        
        //public IActionResult update()
        //{ 


        //    return RedirectToAction("Index");

        //}
    }
}
