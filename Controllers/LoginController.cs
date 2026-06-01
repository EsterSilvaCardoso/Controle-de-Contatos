using ControleContatos.Enums;
using ControleContatos.Helper;
using ControleContatos.Models;
using ControleContatos.Repositorio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ControleContatos.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;
        private readonly IEmail _email;
        public LoginController(IConfiguration configuration,
                                IUsuarioRepositorio usuarioRepositorio,
                                ISessao sessao,
                                IEmail email) 
        {
            _configuration = configuration;
            _usuarioRepositorio = usuarioRepositorio;
            _sessao = sessao;
            _email = email;

        }
        public IActionResult Index()
        {
            if (_sessao.BuscarSessaoDoUsuario() != null) return RedirectToAction("Index", "Home");
            return View();
        }

        public IActionResult RedefinirSenha()
        {
            return View();
        }

        public IActionResult Sair()
        {
            _sessao.RemoverSessaoDoUsuario();
            return RedirectToAction("Index", "Login");
        }
        
        [HttpPost]
        public IActionResult Entrar(LoginModel loginModel)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    UsuarioModel usuario = _usuarioRepositorio.BuscarPorLogin(loginModel.Login);

                    if(usuario != null)
                    {
                        if(usuario.SenhaValida(loginModel.Senha))
                        {
                            _sessao.CriarSessaoDoUsuario(usuario);
                            return RedirectToAction("Index", "Home");
                        }
                        TempData["MensagemErro"] = $"Senha inválida! Tente novamente.";
                    }
                    TempData["MensagemErro"] = $"Usuário ou senha inválido(s)! Tente novamente.";


                }
                return View("Index");
            }

            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, houve um erro ao tentar realizar o login, erro {erro.Message}. Tente novamente mais tarde!";
                return RedirectToAction("Index");
            }
            
        }

        [HttpPost] 
        public IActionResult LinkRedefinicao(RedefinirSenhaModel redefinirSenhaModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UsuarioModel usuario = _usuarioRepositorio.BuscarPorEmail(redefinirSenhaModel.Email);

                    if (usuario != null)
                    {
                        string baseUrl = _configuration.GetSection("AppSettings:BaseUrl").Value;

                        if (string.IsNullOrEmpty(baseUrl))
                        {
                            baseUrl = $"{Request.Scheme}://{Request.Host}";
                        }

                        string linkRedefinicao = $"{baseUrl}/Login/NovaSenha/{usuario.Id}";

                        string assunto = "Controle de Contatos - Redefinição de Senha";
                        string mensagem = $"<h1>Redefinição de Senha</h1>" +
                                          $"<p>Olá, {usuario.Nome}. Clique no botão abaixo para retornar ao sistema e criar sua nova senha:</p>" +
                                          $"<a href='{linkRedefinicao}' style='display:inline-block; padding:12px 24px; background-color:#28a745; color:white; text-decoration:none; border-radius:4px;'>Definir Nova Senha</a>" +
                                          $"<br/><br/><p>Se o botão acima não funcionar, copie e cole o endereço abaixo no seu navegador:</p>" +
                                          $"<p>{linkRedefinicao}</p>";


                        bool emailEnviado = _email.Enviar(usuario.Email, assunto, mensagem);

                        if (emailEnviado)
                        {
                            TempData["MensagemSucesso"] = "Enviamos um link de redefinição para o seu e-mail cadastrado.";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            TempData["MensagemErro"] = "Não conseguimos enviar o e-mail de recuperação. Teste suas credenciais de SMTP.";
                        }
                        return RedirectToAction("Index", "Login");
                    }
                    TempData["MensagemErro"] = $"Não conseguimos redefinir a senha, por favor verifique os requisitos.";


                }
                return View("Index");
            }

            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, houve um erro ao tentar redefinir a senha, erro {erro.Message}. Tente novamente mais tarde!";
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public IActionResult NovaSenha(int id)
        {
            CadastroModel modelo = new CadastroModel { Id = id };
            return View(modelo);
        }

        [HttpPost]
        public IActionResult SalvarNovaSenha(CadastroModel cadastro)
        {
            try
            {
                ModelState.Remove("Nome");
                ModelState.Remove("Login");
                ModelState.Remove("Email");

                if (ModelState.IsValid)
                {
                    
                    UsuarioModel usuario = _usuarioRepositorio.ListarPorId(cadastro.Id);

                    if (usuario != null)
                    {
                        
                        usuario.Senha = cadastro.Senha.GerarHash();

                        _usuarioRepositorio.Atualizar(usuario);

                        TempData["MensagemSucesso"] = "Senha redefinida com sucesso!";
                        return RedirectToAction("Index");
                    }

                    TempData["MensagemErro"] = "Não foi possível localizar o usuário para atualizar a senha.";
                }

                return View("NovaSenha", cadastro);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao gravar nova senha: {erro.Message}";
                return View("NovaSenha", cadastro);
            }
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(CadastroModel cadastro)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UsuarioModel usuario = new UsuarioModel()
                    {
                        Nome = cadastro.Nome,
                        Login = cadastro.Login,
                        Email = cadastro.Email,
                        Senha = cadastro.Senha, 
                        Perfil = PerfilEnum.Padrao 
                    };
                    _usuarioRepositorio.Adicionar(usuario);

                    TempData["MensagemSucesso"] = "Cadastro realizado com sucesso!";
                    return RedirectToAction("Index");
                }

                return View(cadastro);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, não foi possível cadastrar: {erro.Message}";
                return View(cadastro);
            }
        }
        
    }
}
