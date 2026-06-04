using Microsoft.AspNetCore.Mvc;
using CadastroAlunosApp.Models;

namespace CadastroAlunosApp.Controllers
{
    public class ImcController : Controller
    {
        [HttpGet]
        public IActionResult Calcular()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calcular(ImcViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Realiza o cálculo do IMC
                model.ResultadoImc = model.Peso / (model.Altura * model.Altura);

                // Define a classificação com base no resultado
                if (model.ResultadoImc < 18.5) model.Classificacao = "Abaixo do peso";
                else if (model.ResultadoImc < 25) model.Classificacao = "Peso normal";
                else if (model.ResultadoImc < 30) model.Classificacao = "Sobrepeso";
                else model.Classificacao = "Obesidade";

                return View("Resultado", model);
            }
            return View(model);
        }
    }
}
