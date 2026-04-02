# Avanade E-Commerce Microservices

Solução completa do desafio técnico de microserviços para e-commerce, com foco em:

- **AuthService** para autenticação com JWT
- **InventoryService** para catálogo e controle de estoque
- **SalesService** para criação e consulta de pedidos
- **API Gateway** com YARP
- **RabbitMQ** para comunicação assíncrona
- **SQL Server** com Entity Framework Core
- **Testes unitários** com xUnit
- **Logs** com console logging e tratamento global de exceções

## Arquitetura

```text
Cliente
   |
   v
API Gateway (YARP)
   |--------------------> AuthService
   |--------------------> InventoryService
   |--------------------> SalesService
                                     |
                                     v
                                  RabbitMQ
                                     |
                                     v
                              InventoryService
```

## Tecnologias

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- RabbitMQ
- JWT Bearer Authentication
- YARP Reverse Proxy
- xUnit

## Estrutura

```text
AvanadeECommerceChallenge/
  src/
    Shared/
    AuthService/
    InventoryService/
    SalesService/
    ApiGateway/
  tests/
    InventoryService.Tests/
    SalesService.Tests/
  docker-compose.yml
  AvanadeECommerceChallenge.sln
```

## Como executar com Docker

```bash
docker compose up --build
```

Serviços:

- Gateway: `http://localhost:5000`
- AuthService: `http://localhost:5001/swagger`
- InventoryService: `http://localhost:5002/swagger`
- SalesService: `http://localhost:5003/swagger`
- RabbitMQ Management: `http://localhost:15672`

## Credenciais padrão

### Usuários
- **admin / admin123** → role `Admin`
- **seller / seller123** → role `Seller`

### RabbitMQ
- **guest / guest**

### SQL Server
- **sa / Your_password123**

## Fluxo de uso

### 1. Fazer login

`POST /auth/api/auth/login`

```json
{
  "userName": "admin",
  "password": "admin123"
}
```

### 2. Criar produto

`POST /inventory/api/products`

Header:
```text
Authorization: Bearer SEU_TOKEN
```

Body:
```json
{
  "name": "Teclado Mecânico",
  "description": "Teclado switch blue",
  "price": 399.90,
  "stockQuantity": 15
}
```

### 3. Listar produtos

`GET /inventory/api/products`

### 4. Criar pedido

`POST /sales/api/orders`

```json
{
  "items": [
    {
      "productId": "GUID_DO_PRODUTO",
      "productName": "Teclado Mecânico",
      "unitPrice": 399.90,
      "quantity": 2
    }
  ]
}
```

Quando o pedido é confirmado:

1. O `SalesService` valida disponibilidade via HTTP no `InventoryService`
2. O pedido é persistido
3. Um evento é publicado no RabbitMQ
4. O `InventoryService` consome o evento e dá baixa no estoque

## Rodando sem Docker

Ajuste os `appsettings.json` para usar `localhost` em vez de nomes dos containers e execute:

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AuthService/AuthService.csproj
dotnet run --project src/InventoryService/InventoryService.csproj
dotnet run --project src/SalesService/SalesService.csproj
dotnet run --project src/ApiGateway/ApiGateway.csproj
```

## Observações de projeto

- O login foi mantido em memória para simplificar a entrega do desafio.
- O código usa **SDK Web**, evitando o erro `WebApplication` não existe no contexto atual.
- O banco é criado automaticamente com `EnsureCreated()` para facilitar a execução.
- A comunicação assíncrona está implementada com **RabbitMQ real**.
- O código está organizado em camadas simples e limpas para facilitar manutenção e leitura.

## Melhorias futuras

- Persistir usuários e senhas com hash
- Outbox Pattern
- Health Checks
- Serilog + sinks externos
- Observabilidade com OpenTelemetry
- CI/CD com GitHub Actions
- 