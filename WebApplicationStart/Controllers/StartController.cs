using Microsoft.AspNetCore.Mvc;
using System;

namespace WebApplicationStart.Controllers
{
    public class StartController : Controller
    {
        public string Hello()
        {
            int hour = DateTime.Now.Hour;
            string greeting;

            if (hour >= 0 && hour < 6)
                greeting = "Доброй ночи";
            else if (hour >= 6 && hour < 12)
                greeting = "Доброе утро";
            else if (hour >= 12 && hour < 18)
                greeting = "Добрый день";
            else
                greeting = "Добрый вечер";

            return greeting;
        }
    }
}