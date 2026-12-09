# InventorySystem — Inventário de equipamentos

- **Integrante** — Arthur Aparecido Sousa Silva E Isadora Santos Leal
- **Curso e instituição** — Sistemas de Informação, UNIPAM
- **Disciplina** — Desenvolvimento de Sistemas de Informação Avançado I (DSIA)

Sistema de cadastro e movimentação de equipamentos entre setores. O relacionamento é 1:N: um setor pode possuir vários equipamentos, e cada equipamento pertence a um setor. A transferência é feita alterando o setor do equipamento na edição.

## Executar com Docker

Para clonar e executar o projeto, instale o Git e o Docker Desktop com Docker Compose e contêineres Linux. A aplicação usa C#, .NET 10, ASP.NET Core MVC, Razor, Entity Framework Core e PostgreSQL 17. O Docker fornece o SDK e o banco. As portas locais 5080 e 5432 devem estar disponíveis.

```powershell
git clone https://github.com/DevArthurSousa/InventorySystem.git
cd InventorySystem
docker compose --profile app up -d --build --wait
```

Abra [o InventorySystem](http://localhost:5080). Cadastre um setor e depois um equipamento. O Compose aguarda o PostgreSQL ficar saudável, aplica as migrations com `dotnet ef database update` e inicia a Web. É normal o serviço `migrations` terminar com código zero. Para conferir o resultado, execute `docker compose logs migrations`.

Para parar, execute `docker compose --profile app down`. O volume nomeado `inventory_data` mantém os cadastros para a próxima execução.

### Executar com o SDK local

Em um ambiente que permita executar assemblies de desenvolvimento, instale também o .NET SDK 10. Na raiz do clone, com a porta 5080 disponível, execute:

```powershell
docker compose up -d --wait
dotnet restore
dotnet tool restore
dotnet build
dotnet ef database update --project src/InventorySystem.Infrastructure --startup-project src/InventorySystem.Web
dotnet run --project src/InventorySystem.Web
```

A string de conexão local fica em `src/InventorySystem.Web/appsettings.json`. Os contêineres usam o host interno `postgres`. As credenciais são de desenvolvimento local. Para encerrar esse modo, pressione Ctrl+C e execute `docker compose down`.

Se o Windows indicar `0x800711C7` ou registrar um bloqueio de DLL do projeto em **CodeIntegrity/Operational**, use a execução com Docker descrita acima. Ela mantém as políticas de segurança ativas.

## Arquitetura

| Projeto        | Responsabilidade                                                                             |
| -------------- | -------------------------------------------------------------------------------------------- |
| Domain         | Entidades Setor e Equipamento, interfaces de repositório e Unit of Work, exceção de negócio. |
| Application    | AppServices, DTOs, regras de negócio, coordenação das operações.                             |
| Infrastructure | EF Core, PostgreSQL, DbContext, configurações, migrations, repositórios e Unit of Work.      |
| Web            | Controllers MVC, Views Razor, endpoints da API REST e configuração da aplicação.             |

As dependências são fornecidas por injeção de dependência no `Program.cs` por meio de `AddInfrastructure()` e `AddApplication()`. As interfaces ficam no Domain e as implementações ficam na Infrastructure. O `IUnitOfWork.CommitAsync()` confirma as alterações no banco. Os equipamentos são carregados com o setor por meio de `Include`.

### Entidades

- Setor: Id, Nome, Sigla, NumeroSala e coleção Equipamentos.
- Equipamento: Id, Nome, NumeroPatrimonio, Valor, SetorId e navegação Setor.

### Regras de negócio

1. `SetorAppService.Excluir`: impede excluir um setor com equipamentos vinculados. O relacionamento também utiliza `DeleteBehavior.Restrict`.
2. `EquipamentoAppService.Validar`: impede cadastrar ou editar equipamentos com valor negativo. A validação também exige um setor existente.

## API REST

Base: `http://localhost:5080/api/equipamentos`.

| Método | Rota                   | Resposta esperada                         |
| ------ | ---------------------- | ----------------------------------------- |
| GET    | /api/equipamentos      | 200 OK                                    |
| GET    | /api/equipamentos/{id} | 200 OK ou 404 Not Found                   |
| POST   | /api/equipamentos      | 201 Created ou 400 Bad Request            |
| PUT    | /api/equipamentos/{id} | 200 OK, 400 Bad Request ou 404 Not Found  |
| DELETE | /api/equipamentos/{id} | 200 OK ou 404 Not Found                   |
| GET    | /api/setores           | 200 OK (consulta auxiliar para obter IDs) |

Use Postman ou `InventorySystem.http`. Para testar o POST e o PUT, cadastre um setor pela interface web e obtenha seu ID em `GET /api/setores`. Substitua o GUID ilustrativo nos exemplos pelo ID real.

**POST /api/equipamentos** — `Content-Type: application/json`

```json
{
  "nome": "Monitor Dell",
  "numeroPatrimonio": "PAT-00152",
  "valor": 850.5,
  "setorId": "11111111-1111-1111-1111-111111111111"
}
```

**PUT /api/equipamentos/{id}** — use o ID devolvido pelo POST.

```json
{
  "nome": "Monitor Dell 24 polegadas",
  "numeroPatrimonio": "PAT-00152",
  "valor": 900.0,
  "setorId": "11111111-1111-1111-1111-111111111111"
}
```

## Roteiro de verificação

1. Cadastre dois setores e um equipamento no primeiro setor.
2. Confira se a listagem mostra o nome do setor.
3. Tente excluir o setor que possui equipamento: a operação deve ser recusada.
4. Edite o equipamento, selecionando o segundo setor: a transferência deve ocorrer.
5. Tente editar o valor para -10: a operação deve ser recusada e o valor antigo deve permanecer.
6. Teste os cinco endpoints REST, incluindo um GUID inexistente e um POST com valor negativo.
7. Com o equipamento ainda cadastrado, execute `docker compose restart postgres web` no modo Docker. Consulte o mesmo ID e confira setor, patrimônio e valor.
8. Exclua o equipamento e, em seguida, os dois setores de teste.
