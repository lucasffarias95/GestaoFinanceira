# Gestão Financeira API

API REST desenvolvida em **C#** e **ASP.NET Core** com **Entity Framework Core** e **SQL Server**, estruturada em camadas (**Controller**, **Service** e **Repository**) com operações assíncronas (`async/await`), injeção de dependência e tratamento padronizado de status HTTP.

## Tecnologias utilizadas

- C# / .NET (ASP.NET Core)
- Entity Framework Core
- SQL Server
- Injeção de Dependência e programação assíncrona (`async/await`)

## Arquitetura e organização

- **Controllers:** recebem as requisições HTTP, delegam para a camada de serviço e retornam os códigos HTTP adequados (`200`, `201`, `204`, `400`, `404`, `409`).
- **Services:** concentram as regras de negócio e validações (`ArgumentException` para dados inválidos e `InvalidOperationException` para conflitos como duplicidade).
- **Repositories:** encapsulam o acesso aos dados via Entity Framework Core (incluindo consultas de leitura com `AsNoTracking()`).

## Endpoints implementados — Categoria

- `GET /api/categoria` — Lista todas as categorias (`200 OK`).
- `GET /api/categoria/{id}` — Busca uma categoria por ID (`200 OK`, `400 Bad Request` ou `404 Not Found`).
- `POST /api/categoria` — Cria uma nova categoria (`201 Created`, `400 Bad Request` ou `409 Conflict`).
- `PUT /api/categoria/{id}` — Atualiza uma categoria existente (`200 OK`, `400 Bad Request`, `404 Not Found` ou `409 Conflict`).
- `DELETE /api/categoria/{id}` — Remove uma categoria por ID (`204 No Content`, `400 Bad Request` ou `404 Not Found`).

## Como executar localmente

1. Clone o repositório e entre na pasta do projeto.
2. Configure a string de conexão do SQL Server no ambiente local (`appsettings.Development.json` ou variáveis de ambiente).
3. Aplique as migrations do Entity Framework Core, se necessário.
4. Execute a aplicação com `dotnet run`.

## Próximos passos

- Introduzir DTOs (Data Transfer Objects) para separar modelos de entrada/saída da entidade de domínio.
- Implementar o módulo de **Lançamentos** (receitas e despesas) vinculado a categorias.
