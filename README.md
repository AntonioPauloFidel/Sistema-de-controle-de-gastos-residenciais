# Controle de Gastos Residenciais

Sistema de controle de gastos residenciais.

- **Back-end:** .NET 8 (ASP.NET Core Web API) + Entity Framework Core + SQLite
- **Front-end:** React + TypeScript (Vite)
- **Persistência:** banco de dados SQLite em arquivo (`db_gastos.db`).

```
.
├── backend/
│   └── ExpenseControl.Api/     # API .NET (Controllers, Services, DTOs, Models, Data)

└── frontend/                   # Aplicação React + TypeScript (Vite)
```

## Regras de negócio do projeto 

- **Pessoas:** criação, listagem e remoção. Identificador (`Guid`) gerado
  automaticamente. Ao remover uma pessoa, **todas as suas transações são
  removidas em cascata**.
- **Transações:** criação e listagem (sem edição/remoção, conforme
  especificação). Identificador gerado automaticamente. A pessoa informada
  precisa existir previamente no cadastro.
- **Regra do menor de idade:** se a pessoa vinculada à transação tiver menos
  de 18 anos, **apenas despesas** podem ser cadastradas para ela — uma
  tentativa de cadastrar receita para um menor é rejeitada pela API
  (HTTP 400), independentemente do que o front-end enviar.
- **Totais:** para cada pessoa, soma de receitas, soma de despesas e saldo
  (receitas − despesas). Ao final, total geral somando todas as pessoas.

## Como executar

### Pré-requisitos

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

### 1. Back-end (API)

```bash
cd backend/ExpenseControl.Api
dotnet restore
dotnet run
```

A API sobe por padrão em `http://localhost:5000` (ver
`Properties/launchSettings.json`), com Swagger disponível em
`http://localhost:5000/swagger` no ambiente de desenvolvimento.

O arquivo `db_gastos.db` (SQLite) é criado automaticamente na primeira
execução, na pasta do projeto, e os dados persistem entre execuções seguintes.

### 2. Front-end

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

A aplicação sobe por padrão em `http://localhost:5173`.

para consumir a API em `http://localhost:5000/api`. 

Caso a API rode em outra seja redirecionada para outra porta/host, copie `frontend/.env.example` para `frontend/.env` e ajuste a variável `VITE_API_URL` do frotend.

## Endpoints da API

| Método | Rota                | Descrição                                              |
|--------|---------------------|---------------------------------------------------------|
| GET    | `/api/pessoas`      | Lista todas as pessoas                                  |
| POST   | `/api/pessoas`      | Cadastra uma pessoa (`nome`, `idade`)                   |
| DELETE | `/api/pessoas/{id}` | Remove uma pessoa e suas transações (cascata)           |
| GET    | `/api/transacoes`   | Lista todas as transações                               |
| POST   | `/api/transacoes`   | Cadastra uma transação (`descricao`, `valor`, `tipo`, `pessoaId`) |
| GET    | `/api/resumo`       | Totais por pessoa + total geral                         |


