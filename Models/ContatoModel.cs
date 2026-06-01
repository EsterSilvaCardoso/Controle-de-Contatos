using System.ComponentModel.DataAnnotations;

namespace ControleContatos.Models
{
    public class ContatoModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "*Digite o nome do contato")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "*Digite o e-mail do contato")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.(com|com\.br)$", ErrorMessage = "O e-mail deve ser válido e terminar com .com ou .com.br")]
        public string Email { get; set; }
        [Required(ErrorMessage = "*Digite o celular do contato")]
        [Phone(ErrorMessage = "Digite um celular válido")]
        public string Celular { get; set; }
    }
}
