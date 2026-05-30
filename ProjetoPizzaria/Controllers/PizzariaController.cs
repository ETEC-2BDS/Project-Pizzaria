using Microsoft.AspNetCore.Mvc;
using ProjetoPizzaria.Models;

namespace ProjetoPizzaria.Controllers
{
    public class PizzariaController : Controller
    {
        [HttpGet]
        public IActionResult NovoPedido()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Resumo(Pedido pedido)
        {
            ViewBag.Total = pedido.CalcularTotal();
            return View(pedido);
        }
    }
}
