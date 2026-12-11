# Hogwarts Characters API

API REST de personagens de Hogwarts em **ASP.NET Core 8**, organizada em camadas (Domain, Data, Service, Application) com **Entity Framework Core** e **SQL Server**.

Projeto de estudo de arquitetura em camadas: contrato de repositório genérico, serviço com regra de negócio, DTOs separados da entidade, injeção de dependência e Swagger.

## Stack

- .NET 8 / ASP.NET Core
- Entity Framework Core 8 (SQL Server)
- AutoMapper 14
- xUnit, Moq, EF Core InMemory, TestServer
- Swashbuckle (Swagger / OpenAPI 3)

## Arquitetura

```
Hogwarts.Application   Controllers, Startup, Swagger
        |
Hogwarts.CrossCutting  Injeção de dependência, perfis do AutoMapper
        |
Hogwarts.Service       Regra de negócio
        |
Hogwarts.Data          DbContext, mapeamento, repositórios, migrations
        |
Hogwarts.Domain        Entidades, DTOs, interfaces (sem dependência de framework)
```

A dependência aponta sempre para dentro: `Domain` não conhece EF, banco nem HTTP.

## Endpoints

| Método | Rota | Resultado |
|---|---|---|
| GET | `/api/Character/GetAllCharacterHouse/house={house}` | 200 com a lista da casa |
| GET | `/api/Character/{id}` | 200, ou 404 se o id não existe |
| POST | `/api/Character` | 201 com `Location`, ou 400 |
| PUT | `/api/Character` | 200, ou 404 se o id não existe |
| DELETE | `/api/Character/{id}` | 200, ou 404 se o id não existe |

O contrato completo está em [`docs/openapi.json`](docs/openapi.json), gerado a partir da API em execução.

### Exemplo

```bash
curl -X POST http://localhost:5000/api/Character \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Hermione Granger",
    "role": "student",
    "school": "Hogwarts School of Witchcraft and Wizardry",
    "house": "1760529f-6d51-4cb1-bcb1-25087fce5bde",
    "patronus": "otter"
  }'
```

## Como rodar

### Com Docker (API + SQL Server)

```bash
docker compose up --build
```

A API sobe em `http://localhost:5000` e o Swagger abre na raiz. O compose aplica as migrations na subida (`MIGRATION=APLICAR`).

### Local

Pré-requisito: .NET 8 SDK e um SQL Server acessível.

```bash
# 1. A conexão vem do ambiente, nunca do código
export CONNECTION="Server=localhost,1433;Initial Catalog=dbhogwarts;User ID=sa;Password=SuaSenhaForte@123"

# 2. Cria/atualiza o banco
dotnet ef database update --project Hogwarts.Data --startup-project Hogwarts.Application

# 3. Sobe
dotnet run --project Hogwarts.Application
```

Swagger em `http://localhost:5000`.

### Variáveis de ambiente

| Variável | Obrigatória | Para quê |
|---|---|---|
| `CONNECTION` | sim | string de conexão do SQL Server |
| `MIGRATION` | não | `APLICAR` aplica as migrations na subida; ausente, o schema não é tocado |

## Testes

```bash
dotnet test
```

**22 testes, todos passando**, sem precisar de SQL Server — os testes usam EF Core InMemory.

| Projeto | Testes | Cobre |
|---|---|---|
| `Hogwarts.Service.Test` | 5 | regra de negócio do serviço, com repositório mockado |
| `Hogwarts.Application.Test` | 5 | respostas do controller a `ModelState` inválido |
| `Hogwarts.Data.Test` | 6 | CRUD no repositório + comportamento de id inexistente |
| `Hogwarts.Integration.Test` | 6 | API inteira via TestServer: 404, 400 e fluxo POST→GET→PUT→DELETE |

## Decisões técnicas

**A conexão vem de variável de ambiente.** O repositório original tinha usuário e senha de banco escritos em `ContextFactory`, `launchSettings.json`, `Startup` e no teste. Tudo isso saiu do código: `CONNECTION` vem do ambiente, e o `ContextFactory` (usado pelo `dotnet ef`) falha com mensagem clara quando ela não existe.

**Id inexistente devolve 404, não 200 vazio.** Antes, `GET /api/Character/{id}` com id desconhecido retornava 200 com um DTO em branco, e `DELETE` retornava 200 com `false`. Um cliente não tinha como distinguir "não existe" de "existe e está vazio". O `PUT` era pior: mapeava o DTO, chamava `UpdateAsync`, que devolvia `null` quando a linha não existia, mas o serviço devolvia o DTO do corpo como se tivesse salvado. Agora o serviço consulta antes e o controller responde 404.

**Testes não dependem de infraestrutura.** Os testes de dados e de integração apontavam para `Server=.` (SQL Server local). Só passavam na máquina de quem tinha aquele servidor, e falhavam em CI. Passaram a usar EF Core InMemory: o teste de integração sobe a API inteira com `TestServer` e exercita controller → service → repositório → EF, que é o caminho com lógica. O SQL Server real fica para a verificação manual com `docker compose up`; o teste automatizado não depende dele.

**AutoMapper 14, não 15+, com um custo assumido.** A partir da versão 15 o AutoMapper exige licença comercial (dual license RPL/comercial). A 14 é a última sob MIT, e ficar nela evita uma obrigação de licença num repositório público — mas o `dotnet build` emite `NU1903` para a 14.0.0: a falha de recursão descontrolada (DoS) só foi corrigida na 15.1.1, que já é a linha licenciada. Para este projeto o risco é baixo, porque a entrada é um DTO fixo de cinco campos de texto (máximo 100 caracteres cada) e não há payload aninhado arbitrário. Num serviço exposto a entrada aninhada de terceiros, a escolha correta seria pagar a licença ou trocar o mapper.

**Migrations aplicadas só quando pedido.** O `Startup` original aplicava migrations sempre que `MIGRATION=APLICAR` estivesse no ambiente; agora a comparação é explícita e, sem a variável, o schema não é alterado ao subir a aplicação.

## O que este projeto não faz

- Não tem autenticação nem autorização: os endpoints são abertos.
- Não tem paginação na listagem por casa.
- Não integra com a Potter API: a `house` é só um identificador, sem validação contra a lista oficial de casas.
- Não tem tratamento global de exceções (`ProblemDetails` só aparece nos 400 de validação).

## Licença

MIT — veja [LICENSE](LICENSE).
