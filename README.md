<div align="center">

# EXOAPI // GERENCIAMENTO DE PROJETOS

**API RESTful desenvolvida em .NET 8 para gerenciamento de Livros e Usuários, com autenticação JWT e arquitetura em camadas.**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](https://swagger.io/)

</div>

---

## 00 // OBJETIVO

Desenvolver a API do aplicativo **ExoApi**, disponibilizando os recursos para leitura, escrita, atualização e deleção de projetos, garantindo a segurança das informações através de autenticação via token (JWT).

**Principais Entregas:**
- Arquitetura em Camadas (Domain, Infrastructure, Application, API).
- Entity Framework Core para manipulação do banco de dados SQL Server.
- Autenticação e Autorização restringindo rotas de exclusão.
- Documentação interativa com Swagger.

---

## 01 // ARQUITETURA E TECNOLOGIAS

A solução foi dividida em 4 projetos para manter o código limpo e organizado:

| Camada | Responsabilidade |
| :--- | :--- |
| `ExoApi.Domain` | Contém as Entidades (`Livro`, `Usuario`). |
| `ExoApi.Infrastructure` | Contém o `DbContext` e as configurações do Entity Framework. |
| `ExoApi.Application` | Reservada para regras de negócio/serviços. |
| `ExoApi.API` | Controllers, configurações de JWT, Swagger e injeção de dependência. |

**Tecnologias utilizadas:**
- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQL Server (via Docker)
- JWT (JSON Web Tokens)

---

## 02 // ENDPOINTS DA API

### Livros
- `GET /api/livros` - Lista todos os livros.
- `GET /api/livros/{id}` - Busca um livro por ID.
- `POST /api/livros` - Cadastra um novo livro.
- `PUT /api/livros/{id}` - Atualiza um livro existente.
- `DELETE /api/livros/{id}` - Exclui um livro. **(Requer Autenticação)**

### Usuários
- `POST /api/usuarios/login` - Valida credenciais e retorna o Token JWT.

---

## 03 // EVIDÊNCIAS DE FUNCIONAMENTO

Abaixo estão as evidências dos testes realizados na API, comprovando a documentação, a autenticação e a proteção dos endpoints.

**1. Documentação no Swagger**
Visão geral dos endpoints disponíveis e do botão de autorização.
<img width="963" height="501" alt="image" src="https://github.com/user-attachments/assets/2e6c392e-b5fb-46b3-8642-df2d433d5871" />

**2. Geração de Token (Login)**
Requisição `POST` para a rota de login, retornando o Status `200 OK` e o Token JWT gerado.
<img width="937" height="454" alt="image" src="https://github.com/user-attachments/assets/c0f71a53-107e-442d-b2d7-fc008a53f236" />


**3. Proteção de Rota (Sem Token)**
Tentativa de exclusão sem o envio do Token JWT. A API bloqueia a ação retornando `401 Unauthorized`.
<img width="954" height="558" alt="image" src="https://github.com/user-attachments/assets/f5dbfed9-b26b-42d0-9080-89d05d4a5bad" />


**4. Exclusão Autorizada (Com Token)**
Requisição de exclusão enviando o Token JWT via Header. A API processa a exclusão com sucesso retornando `204 No Content`.
<img width="942" height="567" alt="image" src="https://github.com/user-attachments/assets/a67256d1-f40b-4908-b0c1-a3d84e455bbe" />


---

## 04 // COMO EXECUTAR O PROJETO

**Pré-requisitos:** .NET 8 SDK, SQL Server (ou Docker).

1. Clone o repositório:
   ```bash
   git clone https://github.com/SEU_USUARIO/ExoApi.git
