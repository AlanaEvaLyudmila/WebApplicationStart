using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplicationStart.Models;

namespace WebApplicationStart.Controllers
{
    public class CalculatorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

		public string Index(int a = 0, int b = 0)
		{
			return $"{a} + {b} = {a + b}";
		}
		public IActionResult Tasks()
        {
            return View();
        }
    }
}
