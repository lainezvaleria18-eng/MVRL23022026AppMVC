using Microsoft.AspNetCore.Mvc;

namespace MVRL23022026AppMVC.Controllers
{
    public class ValeriaController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(double nota1, double nota2, double nota3, double nota4)
        {
            double resultado = (nota1 + nota2 + nota3 + nota4) / 4;
            double promedioFinal = Math.Round(resultado, 2);

            ViewBag.Promedio = promedioFinal;
            ViewBag.N1 = nota1;
            ViewBag.N2 = nota2;
            ViewBag.N3 = nota3;
            ViewBag.N4 = nota4;

            return View();
        }
    }
}