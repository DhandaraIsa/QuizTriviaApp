# Quiz Trivia App 🎯 (ASP.NET Core MVC)

Aplicação web de **Quiz/Trivia** desenvolvida com **ASP.NET Core MVC**, organizada em camadas (Controllers, Models, Services e Data) para manter o código limpo, escalável e fácil de manter.

O objetivo do app é permitir que usuários respondam perguntas de quiz, com fluxo de perguntas e respostas, e estrutura pronta para integrar banco de dados.

---

## ✨ Funcionalidades

- Exibição de quiz e perguntas (MVC)
- Separação por camadas (Controller → Service → Data)
- Estrutura pronta para persistência (Connection String no `appsettings.json`)
- Rotas configuradas para iniciar em `Quiz/Index`

---

## 🧩 Tecnologias

- **C#**
- **.NET / ASP.NET Core MVC**
- **Razor Views**
- Estrutura para integração com **SQL Server** (configurável)

---

## 📁 Estrutura do Projeto

QuizTriviaApp/
├── Controllers/ # Controladores (rotas e fluxo)
├── Models/ # Entidades / ViewModels
├── Views/ # Telas (Razor)
├── Services/ # Regras de negócio
├── Data/ # Acesso a dados / contexto (se aplicável)
├── Program.cs # Host da aplicação
├── Startup.cs # Configuração de serviços e pipeline
└── appsettings.json # Configurações (connection string, logs)

## ▶️ Como executar

### Pré-requisitos
- .NET SDK instalado (recomendado: versão compatível com seu projeto)
- Visual Studio 2022 ou VS Code (opcional)

### Rodando pelo terminal
1. Clone o repositório:
```bash
git clone https://github.com/SEU_USUARIO/QuizTriviaApp.git

cd QuizTriviaApp/QuizTriviaApp

Execute:

dotnet run

Abra no navegador a URL exibida no terminal (ex: https://localhost:5001).
