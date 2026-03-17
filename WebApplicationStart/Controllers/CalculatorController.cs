using Microsoft.AspNetCore.Mvc;

namespace WebApplicationStart.Controllers
{
    public class CalculatorController : Controller
    {
        [Route("calculator/index/{a?}/{b?}")]
        public IActionResult Index(double a = 0, double b = 0)
        {
            double result = a + b;
            return Content($"{a} + {b} = {result}");
        }
    }
}