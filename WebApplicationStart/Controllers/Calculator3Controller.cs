using Microsoft.AspNetCore.Mvc;

namespace WebApplicationStart.Controllers
{
    [Route("calc")]
    public class CalcController : Controller
    {
        [HttpGet("index")]
        public string Index(double a = 0, double b = 0, string c = "+")
        {
            var result = c switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" when b != 0 => a / b,
                "/" => double.NaN,
                _ => double.NaN
            };

            if (c == "/" && b == 0)
                return "Ошибка: деление на ноль невозможно";

            if (double.IsNaN(result))
                return "Ошибка: используйте операции +, -, * или /";

            return $"{a} {c} {b} = {result}";
        }
    }
}