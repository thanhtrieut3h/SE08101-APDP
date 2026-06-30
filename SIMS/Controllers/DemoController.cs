using Microsoft.AspNetCore.Mvc;

namespace SIMS.Controllers
{
    public class DemoController : Controller
    {
        public string Index()
        {
            return "Hi SE08101";
        }

        public string Product(int id, string name, int price)
        {
            return $"Code : {id} - Name : {name} - Price : {price}";
        }
        // https://localhost:7172/demo/product?id=10&name=samsung&price=300
    }
}
