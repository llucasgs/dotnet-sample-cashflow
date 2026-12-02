# 💰 CashFlow – Contas a Pagar e Receber em .NET

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/C%23-Language-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/ASP.NET_Core-API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/Blazor-Frontend-512BD4?style=for-the-badge&logo=blazor&logoColor=white" />
  <img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
</p>

# 🇧🇷 Português

## 📌 Sobre o Projeto

O **CashFlow** é um sistema de controle de **contas a pagar e receber**, construído sobre um template corporativo em **.NET** com separação clara entre camadas e foco em escalabilidade, organização e testabilidade.

O módulo financeiro foi desenvolvido com apoio de **agentes de IA**, guiados pelas instruções, prompts e skills versionados no próprio repositório.

## 🏗 Visão Geral da Arquitetura

```
Cliente (Browser/Mobile)
        ↓
Frontend (Blazor)
        ↓
Refit (DTOs)
        ↓
Controllers (API)
        ↓
Services (Regras de Negócio)
        ↓
Infrastructure (Banco, Email, Jobs, IA)
        ↓
Resposta
```

## 🔹 Frontend

- Blazor
- Auth0
- Radzen
- Refit
- Internacionalização (.resx)
- Estrutura modular

## 🔹 Backend

- ASP.NET Core Web API
- Controllers REST
- Camada de Services
- Validações centralizadas
- Tratamento global de exceções
- Cache híbrido
- Swagger

# 🧱 Estrutura da Solução

## 🌍 Projetos Globais

- `AppProject.Exceptions`
- `AppProject.Models`
- `AppProject.Resources`
- `AppProject.Utils`

## 🟢 Backend

- `AppProject.Core.API`
- `AppProject.Core.Services.<Module>`
- `AppProject.Core.Contracts`
- `AppProject.Core.Controllers.<Module>`
- `AppProject.Core.Infrastructure.Database`
- `AppProject.Core.Infrastructure.Email`
- `AppProject.Core.Infrastructure.Jobs`
- `AppProject.Core.Infrastructure.AI`
- `AppProject.Core.Models.<Module>`

## 🟣 Frontend

- `AppProject.Web`
- `AppProject.Web.Framework`
- `AppProject.Web.ApiClient.<Module>`
- `AppProject.Web.Models.<Module>`
- `AppProject.Web.Shared`
- `AppProject.Web.<Module>`

## 🧪 Testes

- `AppProject.Core.Tests.<Module>`
- `AppProject.Web.Tests.<Module>`

# 🛠 Tecnologias

## 🔷 Core

<p>
  <img src="https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white"/>
  <img src="https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/Blazor-512BD4?style=flat-square&logo=blazor&logoColor=white"/>
</p>

## 🗄 Banco de Dados

<p>
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white"/>
  <img src="https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white"/>
</p>

## 🔐 Autenticação

<p>
  <img src="https://img.shields.io/badge/Auth0-EB5424?style=flat-square&logo=auth0&logoColor=white"/>
</p>

## 🔄 Comunicação com a API

<p>
  <img src="https://img.shields.io/badge/Refit-00ADD8?style=flat-square"/>
  <img src="https://img.shields.io/badge/Swagger-85EA2D?style=flat-square&logo=swagger&logoColor=black"/>
</p>

## 📊 Logs e Qualidade de Código

<p>
  <img src="https://img.shields.io/badge/Serilog-0E9BA4?style=flat-square"/>
  <img src="https://img.shields.io/badge/StyleCop-000000?style=flat-square"/>
</p>

## 📬 Serviços Externos

<p>
  <img src="https://img.shields.io/badge/SendGrid-00B3E3?style=flat-square&logo=sendgrid&logoColor=white"/>
  <img src="https://img.shields.io/badge/Hangfire-FF6C37?style=flat-square"/>
  <img src="https://img.shields.io/badge/OpenAI-412991?style=flat-square&logo=openai&logoColor=white"/>
</p>

## 🧪 Testes Automatizados

<p>
  <img src="https://img.shields.io/badge/NUnit-25A162?style=flat-square"/>
  <img src="https://img.shields.io/badge/Moq-000000?style=flat-square"/>
  <img src="https://img.shields.io/badge/Bogus-FF6F00?style=flat-square"/>
  <img src="https://img.shields.io/badge/Shouldly-512BD4?style=flat-square"/>
</p>

## 🧠 Princípios Arquiteturais

- Separação de responsabilidades
- Inversão de dependência
- Modularização por domínio
- Abstração de infraestrutura
- DTOs isolados por camada
- Estratégia de cache híbrido
- Internacionalização
- Alta testabilidade

## 💰 Módulo Financeiro (Financial)

- Cadastro de **contas financeiras** e **categorias financeiras**
- **Contas a pagar** e **contas a receber**, com baixa (data de pagamento/recebimento e conta financeira)
- Filtros por período de vencimento, situação, conta e categoria
- Tela de **saldo das contas financeiras**
- Bloqueio de exclusão de contas e categorias já usadas em lançamentos
- Telas de listagem e cadastro em Blazor + Radzen, com carregamento *lazy* do módulo

Também acompanha o CRUD de **países, estados, cidades e bairros** do módulo `General`.

## 🤖 Desenvolvimento com IA

O repositório traz a base de conhecimento usada pelos agentes de IA:

- `.ai/`: instruções, prompts e skills (CRUD de backend e frontend, entidades, permissões, idiomas, testes…)
- `AGENTS.md` (Codex), `CLAUDE.md` (Claude Code) e `.github/copilot-instructions.md` (GitHub Copilot) apontam para essa base
- `docs/`: documentação técnica do template (arquitetura, guia de desenvolvimento, integrações, testes)

## 🌐 Idiomas

A API e o frontend suportam **15 idiomas** (padrão `pt-BR`):

`pt-BR` · `en-US` · `es-ES` · `fr-FR` · `de-DE` · `it-IT` · `ru-RU` · `zh-CN` · `ja-JP` · `ko-KR` · `hi-IN` · `bn-BD` · `id-ID` · `ar-SA` · `he-IL`

## ⚙️ Como executar

### Pré-requisitos

- .NET SDK 10
- SQL Server (Express serve)
- Conta no Auth0 (autenticação), SendGrid (emails) e um endpoint compatível com a API da OpenAI (IA)

### Configuração

Os arquivos de configuração usam marcadores `<<SET_...>>`. Substitua-os pelos seus valores (de preferência em `appsettings.Development.json`, que está no `.gitignore`):

- `src/AppProject.Core.API/appsettings.json`: `ConnectionStrings`, `Auth0`, `SystemAdminUser`, `Cors`, `AllowedHosts`, `SendEmail` e `AI`
- `src/AppProject.Web/wwwroot/appsettings.json`: `Auth0` e `Api:BaseUrl`

### Rodando

```bash
cd src
dotnet build AppProject.slnx
dotnet run --project AppProject.Core.API   # API (aplica os migrations ao iniciar)
dotnet run --project AppProject.Web        # Frontend Blazor WebAssembly
dotnet test AppProject.slnx                # Testes automatizados
```

Em ambiente de desenvolvimento o Swagger fica em `/swagger` e o painel do Hangfire em `/hangfire`.

## 🚧 Status

✅ Template concluído
✅ Módulo financeiro concluído

## 🙏 Créditos

Projeto desenvolvido durante o curso **Arquitetura .NET: Crie Sistemas com Backend e Frontend em C#** (Udemy), na seção *Construindo sistemas reais: contas a pagar e receber*, com base no repositório do instrutor: [Develop4Us-Company/dotnet-sample-cashflow](https://github.com/Develop4Us-Company/dotnet-sample-cashflow), licenciado sob Apache 2.0. Diferencial desta versão: suporte a 15 idiomas.

---

# 🇺🇸 English

## 📌 About

**CashFlow** is an **accounts payable and receivable** system built on top of an enterprise **.NET** template, with clear layer separation, scalability and maintainability in mind.

The financial module was built with the help of **AI agents**, guided by the instructions, prompts and skills versioned in the repository itself.

## 🏗 Architecture Overview

```
Client (Browser/Mobile)
        ↓
Frontend (Blazor)
        ↓
Refit (DTO Contracts)
        ↓
Controllers (API Layer)
        ↓
Services (Business Rules)
        ↓
Infrastructure (Database, Email, Jobs, AI)
        ↓
Response
```

## 🔹 Frontend

- Blazor
- Auth0
- Radzen UI Components
- Refit
- Internationalization (.resx)
- Modular structure

## 🔹 Backend

- ASP.NET Core Web API
- REST Controllers
- Service Layer
- Centralized validations
- Global exception handling
- Hybrid cache strategy
- Swagger documentation

# 🧱 Solution Structure

## 🌍 Global Projects

- `AppProject.Exceptions`
- `AppProject.Models`
- `AppProject.Resources`
- `AppProject.Utils`

## 🟢 Backend

- `AppProject.Core.API`
- `AppProject.Core.Services.<Module>`
- `AppProject.Core.Contracts`
- `AppProject.Core.Controllers.<Module>`
- `AppProject.Core.Infrastructure.Database`
- `AppProject.Core.Infrastructure.Email`
- `AppProject.Core.Infrastructure.Jobs`
- `AppProject.Core.Infrastructure.AI`
- `AppProject.Core.Models.<Module>`

## 🟣 Frontend

- `AppProject.Web`
- `AppProject.Web.Framework`
- `AppProject.Web.ApiClient.<Module>`
- `AppProject.Web.Models.<Module>`
- `AppProject.Web.Shared`
- `AppProject.Web.<Module>`

## 🧪 Tests

- `AppProject.Core.Tests.<Module>`
- `AppProject.Web.Tests.<Module>`

# 🛠 Technologies

## 🔷 Core

<p>
  <img src="https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white"/>
  <img src="https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/Blazor-512BD4?style=flat-square&logo=blazor&logoColor=white"/>
</p>

## 🗄 Database

<p>
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white"/>
  <img src="https://img.shields.io/badge/Entity_Framework-512BD4?style=flat-square&logo=dotnet&logoColor=white"/>
</p>

## 🔐 Authentication

<p>
  <img src="https://img.shields.io/badge/Auth0-EB5424?style=flat-square&logo=auth0&logoColor=white"/>
</p>

## 🔄 API Communication

<p>
  <img src="https://img.shields.io/badge/Refit-00ADD8?style=flat-square"/>
  <img src="https://img.shields.io/badge/Swagger-85EA2D?style=flat-square&logo=swagger&logoColor=black"/>
</p>

## 📊 Logging & Code Quality

<p>
  <img src="https://img.shields.io/badge/Serilog-0E9BA4?style=flat-square"/>
  <img src="https://img.shields.io/badge/StyleCop-000000?style=flat-square"/>
</p>

## 📬 External Services

<p>
  <img src="https://img.shields.io/badge/SendGrid-00B3E3?style=flat-square&logo=sendgrid&logoColor=white"/>
  <img src="https://img.shields.io/badge/Hangfire-FF6C37?style=flat-square"/>
  <img src="https://img.shields.io/badge/OpenAI-412991?style=flat-square&logo=openai&logoColor=white"/>
</p>

## 🧪 Testing Stack

<p>
  <img src="https://img.shields.io/badge/NUnit-25A162?style=flat-square"/>
  <img src="https://img.shields.io/badge/Moq-000000?style=flat-square"/>
  <img src="https://img.shields.io/badge/Bogus-FF6F00?style=flat-square"/>
  <img src="https://img.shields.io/badge/Shouldly-512BD4?style=flat-square"/>
</p>

## 🧠 Architectural Principles

- Separation of concerns
- Dependency inversion
- Modular domain organization
- Infrastructure abstraction
- Layer-isolated DTOs
- Hybrid caching
- Internationalization
- High testability

---

## 💰 Financial Module

- **Financial accounts** and **financial categories** registration
- **Accounts payable** and **accounts receivable**, with settlement (payment/receipt date and financial account)
- Filters by due date range, status, account and category
- **Financial account balances** page
- Accounts and categories already used by entries cannot be deleted
- Blazor + Radzen list and form pages, with *lazy loaded* module assemblies

It also ships the **countries, states, cities and neighborhoods** CRUD from the `General` module.

## 🤖 AI-assisted development

The repository includes the knowledge base used by the AI agents:

- `.ai/`: instructions, prompts and skills (backend and frontend CRUD, entities, permissions, localization, tests…)
- `AGENTS.md` (Codex), `CLAUDE.md` (Claude Code) and `.github/copilot-instructions.md` (GitHub Copilot) point to it
- `docs/`: technical documentation of the template (architecture, development guide, integrations, testing)

## 🌐 Languages

Both the API and the frontend support **15 languages** (default `pt-BR`):

`pt-BR` · `en-US` · `es-ES` · `fr-FR` · `de-DE` · `it-IT` · `ru-RU` · `zh-CN` · `ja-JP` · `ko-KR` · `hi-IN` · `bn-BD` · `id-ID` · `ar-SA` · `he-IL`

## ⚙️ Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server (Express is fine)
- Auth0 (authentication), SendGrid (emails) and an OpenAI-compatible endpoint (AI)

### Configuration

Configuration files use `<<SET_...>>` placeholders. Replace them with your own values (preferably in `appsettings.Development.json`, which is git-ignored):

- `src/AppProject.Core.API/appsettings.json`: `ConnectionStrings`, `Auth0`, `SystemAdminUser`, `Cors`, `AllowedHosts`, `SendEmail` and `AI`
- `src/AppProject.Web/wwwroot/appsettings.json`: `Auth0` and `Api:BaseUrl`

### Running

```bash
cd src
dotnet build AppProject.slnx
dotnet run --project AppProject.Core.API   # API (applies migrations on startup)
dotnet run --project AppProject.Web        # Blazor WebAssembly frontend
dotnet test AppProject.slnx                # Automated tests
```

In development, Swagger is available at `/swagger` and the Hangfire dashboard at `/hangfire`.

## 🚧 Status

✅ Template completed
✅ Financial module completed

## 🙏 Credits

Built while taking the course **Arquitetura .NET: Crie Sistemas com Backend e Frontend em C#** (Udemy), in the section *Building real systems: accounts payable and receivable*, based on the instructor's repository: [Develop4Us-Company/dotnet-sample-cashflow](https://github.com/Develop4Us-Company/dotnet-sample-cashflow), licensed under Apache 2.0. What this version adds: support for 15 languages.

---

# 👨‍💻 Author

Lucas Silva  
FullStack Developer  
.NET • Blazor • ASP.NET Core • SQL Server
