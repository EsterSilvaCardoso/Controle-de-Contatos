# 📇 Controle de Contatos

Sistema de gestão de contatos desenvolvido em **ASP.NET Core MVC**.

## 🚀 Funcionalidades

- ✅ Cadastro, edição e exclusão de contatos
- ✅ Sistema de autenticação com sessão
- ✅ Redefinição de senha via e-mail
- ✅ Hash de senha para segurança

## 🛠️ Tecnologias

| Camada | Tecnologia |
|--------|-----------|
| Backend | ASP.NET Core MVC |
| Frontend | HTML5, CSS3, Bootstrap 5, JavaScript |
| Banco de Dados | SQL Server |
| ORM | Entity Framework Core |
| Autenticação | Sessão + Hash SHA256 |
| E-mail | SMTP (Gmail) |

## 📁 Arquitetura
Controllers/     → Recebe requisições e retorna Views
Models/          → Entidades e ViewModels
Repositorio/     → Acesso a dados (Repository Pattern)
Data/            → Contexto do Entity Framework
Views/           → Telas do sistema (Razor)
Helper/          → Classes auxiliares (Sessão, Email, Criptografia)

### 🔐 Tela de Login
Sistema de autenticação com sessão, utilizando hash SHA256 para armazenamento seguro de senhas. 
Inclui funcionalidade de redefinição de senha via e-mail SMTP e link para criação de nova conta.
<img width="1366" height="591" alt="tela inicial" src="https://github.com/user-attachments/assets/b0eafcb0-1a30-4baa-9760-45718eb183ba" />

### 📝 Auto-Cadastro de Usuários
Tela de cadastro público acessível pela tela de login ("Criar Conta"). 
Novos usuários são registrados automaticamente com **perfil Padrão**, podendo apenas visualizar e gerenciar contatos. 
A elevação para **Administrador** deve ser feita manualmente por um administrador existente.
<img width="1366" height="597" alt="cadastro usuario padrao" src="https://github.com/user-attachments/assets/e29b80e5-68dc-4448-90be-b46e17d03299" />

### 🔑 Redefinição de Senha
Tela para solicitar redefinição de senha via e-mail. O usuário informa seu e-mail cadastrado e recebe um link seguro 
para criar uma nova senha. Implementado com envio de e-mail via SMTP (Gmail) e geração de link com URL pública.
<img width="1366" height="587" alt="redefinição de senha" src="https://github.com/user-attachments/assets/19803406-3fe3-4319-85e2-079578463567" />

### 🏠 Dashboard / Página Inicial
Após autenticação, o usuário é redirecionado para a página inicial com menu de navegação. 
Sistema identifica o usuário logado ("Olá, Admin") e disponibiliza acesso às funcionalidades de Contatos e Usuários.
<img width="1366" height="591" alt="tela bem vindo" src="https://github.com/user-attachments/assets/6ddb9565-b8fd-4001-b63f-ca3a38998481" />

### 📋 Listagem de Contatos (CRUD)
Tela principal de gestão de contatos com:
- **Paginação** configurável (10 registros por página)
- **Busca/Pesquisa** por nome ou e-mail
- **Ordenação** por colunas (ID, Nome, E-mail, Celular)
- **Ações rápidas**: Editar e Apagar para cada registro
- **Adicionar novo contato** via botão superior
- <img width="1366" height="580" alt="lista contatos" src="https://github.com/user-attachments/assets/a7bcb98c-5c86-4a2d-88b9-859a29644d63" />

### ✏️ Edição de Contato
Formulário de edição com campos preenchidos automaticamente (Nome, E-mail, Celular). 
Validação de dados e botões de ação para salvar alterações ou voltar à listagem.
<img width="1366" height="595" alt="editar usuario" src="https://github.com/user-attachments/assets/49e6c87d-99a5-4d97-a0bd-b2619b2063e8" />

### 🗑️ Confirmação de Exclusão
Tela de confirmação antes de apagar um contato, exibindo o nome do contato para evitar exclusões acidentais. 
Opções de cancelar ou confirmar a exclusão definitiva do registro no banco de dados.
<img width="1366" height="593" alt="excluir contato" src="https://github.com/user-attachments/assets/9e742046-4dcd-4889-9235-11e2bee36102" />

### ➕ Cadastro de Contato
Formulário de cadastro com campos para Nome, E-mail e Celular. 
Validação de dados obrigatórios e máscara para celular, com opção de adicionar ou voltar à listagem.
<img width="1366" height="593" alt="cadastrar contato" src="https://github.com/user-attachments/assets/3e523317-0c6c-440d-841b-5bbac3275e8e" />

### 👥 Listagem de Usuários
Tela de gestão de usuários com controle de perfis (Administrador e Padrão). 
Exibe informações completas: ID, Nome, Login, E-mail, Perfil e Data de Cadastro. 
Inclui paginação, busca e ações de editar/apagar.
<img width="1366" height="589" alt="lista de usuarios" src="https://github.com/user-attachments/assets/3cc24047-fadc-4870-94a6-8e420b8a2792" />

### ✏️ Edição de Usuário
Formulário de edição de usuários com campos preenchidos automaticamente: Nome, E-mail, Login e Perfil (Administrador/Padrão). 
Permite alterar dados e permissões do usuário no sistema.
<img width="1366" height="595" alt="editar usuario" src="https://github.com/user-attachments/assets/a6ee563c-ec0e-4c6f-8adb-b5312bf5dea8" />

### ➕ Cadastro de Usuário
Formulário de cadastro de novos usuários com validação em tempo real e campos obrigatórios: 
Nome, E-mail (com autocomplete de domínios), Login, Perfil (Administrador/Padrão) e Senha. 
Inclui hash de senha para segurança.
<img width="1366" height="589" alt="cadastro usuario 2" src="https://github.com/user-attachments/assets/f7f16206-a528-410c-b603-07e33f1257e1" />
<img width="1366" height="589" alt="cadastro usuario" src="https://github.com/user-attachments/assets/fd5893af-f315-4da2-bdc9-5486c2b07583" />

### 🗑️ Confirmação de Exclusão de Usuário
Tela de confirmação antes de remover um usuário do sistema, exibindo o nome do usuário para evitar exclusões acidentais. 
Garante segurança na exclusão de contas com opções de cancelar ou confirmar.
<img width="1366" height="593" alt="excluir usuario" src="https://github.com/user-attachments/assets/2990e229-3c45-4703-a77b-c4ecc74dc229" />

### 🔒 Controle de Acesso por Perfil
O sistema possui controle de acesso baseado em perfis:
- **Administrador**: Acesso completo a Contatos e Usuários (CRUD completo)
- **Usuário Padrão**: Acesso apenas à gestão de Contatos, sem acesso ao menu de Usuários

Na imagem, o usuário "Teste" (perfil Padrão) visualiza apenas as opções "Página Inicial", "Contato" e "Sair", 
enquanto administradores têm acesso adicional ao menu "Usuários".
<img width="1366" height="593" alt="usuario padrao" src="https://github.com/user-attachments/assets/d43377cd-e9a5-4e8b-8d22-f299cdd5abff" />

## 🔐 Segurança

- **Hash de senha**: SHA256 antes de salvar no banco
- **Controle de acesso**: Perfis Administrador e Padrão
- **Usuário Padrão**: Acesso apenas a Contatos (não vê menu Usuários)
- **Administrador**: Acesso completo a todas as funcionalidades
- **Auto-cadastro**: Novos usuários entram como Padrão, apenas admin pode promover
