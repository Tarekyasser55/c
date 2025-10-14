using Microsoft.AspNetCore.Mvc;

namespace Demo11.Controllers
{
    public class ProductsController : Controller
    {
        public string get(int id)
        {
            return $"product with id :{id}";
        }


    }
}
