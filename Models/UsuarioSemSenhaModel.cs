using ControleContatos.Enums;
using System.ComponentModel.DataAnnotations;

namespace ControleContatos.Models
{
    public class UsuarioSemSenhaModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "*Digite o nome do usuário")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "*Digite o login do usuário")]
        public string Login { get; set; }
        [Required(ErrorMessage = "*Digite o e-mail do usuário")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.(com|com\.br)$", ErrorMessage = "O e-mail deve ser válido e terminar com .com ou .com.br")]
        public string Email { get; set; }
        [Required(ErrorMessage = "*Informe o perfil do usuário")]
        public PerfilEnum? Perfil { get; set; }

    }
}
