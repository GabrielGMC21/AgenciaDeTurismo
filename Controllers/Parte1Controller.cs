using AgenciaDeTurismo.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgenciaDeTurismo.Controllers
{
    public class Parte1Controller : Controller
    {
        private readonly LoggerService _logger;

        public Parte1Controller()
        {
            _logger = new LoggerService();
        }

        [HttpGet]
        public IActionResult CalcularDesconto()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CalcularDesconto(decimal valorInput)
        {
            var service = new DescontoService();

            CalculateDelegate calc = service.AplicarDesconto;

            decimal resultado = calc(valorInput);

            ViewBag.ValorEntrada = valorInput;
            ViewBag.ValorComDesconto = resultado;

            return View();
        }

        [HttpGet]
        public IActionResult SimularValorReserva()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SimularValorReserva(int valorInput, int pessoaInput)
        {
            Func<int, int, decimal> calcularValorFinal = (preco, pessoas) => preco * pessoas;
            
            decimal valorFinal = calcularValorFinal(valorInput, pessoaInput);

            ViewBag.ValorEntrada = valorInput;
            ViewBag.QuantidadePessoas = pessoaInput;
            ViewBag.ValorFinal = valorFinal;

            return View();
        }

        [HttpGet]
        public IActionResult SimularLog()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SimularLog(string message)
        {
            Action<string> logDelegate = _logger.LogToConsole;
            logDelegate += _logger.LogToFile;
            logDelegate += _logger.LogToMemory;

            logDelegate(message);

            ViewBag.Message = message;

            return View();
        }
    }
}
