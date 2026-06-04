using Microsoft.AspNetCore.Mvc;
using CadastroAlunosApp.Models;

namespace CadastroAlunosApp.Controllers
{
    public class AlunoController : Controller
    {
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Aluno model)
        {
            if (ModelState.IsValid)
            {
                // Envia os dados preenchidos para a tela de confirmação
                return View("Confirmacao", model);
            }
            return View(model);
        }
    }
}