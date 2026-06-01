using ControleContatos.Enums;
using ControleContatos.Helper;
using System.ComponentModel.DataAnnotations;

namespace ControleContatos.Models
{
    public class UsuarioModel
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
        [Required(ErrorMessage = "Digite uma senha.")]
        [StringLength(8,
        MinimumLength = 6,
        ErrorMessage = "A senha deve ter entre 6 e 8 caracteres.")]
        [RegularExpression(
        @"^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{6,8}$",
        ErrorMessage = "A senha deve conter uma letra maiúscula, um número e um caractere especial.")]
        public string Senha { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool SenhaValida (string senha)
        {
            return Senha == senha.GerarHash();
        }
        public void SetSenhaHash()
        {
            Senha = Senha.GerarHash();
        }

    }
}
