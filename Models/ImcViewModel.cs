using System.ComponentModel.DataAnnotations;

namespace CadastroAlunosApp.Models
{
    public class ImcViewModel
    {
        [Required(ErrorMessage = "O peso é obrigatório.")]
        [Range(1, 500, ErrorMessage = "Peso inválido.")]
        public double Peso { get; set; }

        [Required(ErrorMessage = "A altura é obrigatória.")]
        [Range(0.1, 3.0, ErrorMessage = "Altura inválida.")]
        public double Altura { get; set; }

        public double ResultadoImc { get; set; }
        public string Classificacao { get; set; }
    }
}