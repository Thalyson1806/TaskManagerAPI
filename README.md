# TaskManager API

API REST completa para gerenciamento de tarefas com autenticação JWT, desenvolvida em C# .NET 8.

## Sobre o Projeto

TaskManager API é uma aplicação backend robusta que demonstra a implementação de conceitos fundamentais de desenvolvimento de APIs modernas, incluindo autenticação, autorização, CRUD completo e arquitetura em camadas.

## Tecnologias Utilizadas

- **C# .NET 8** - Framework principal
- **ASP.NET Core Web API** - Criação da API REST
- **Entity Framework Core** - ORM para acesso a dados
- **MySQL** - Banco de dados relacional
- **JWT (JSON Web Token)** - Autenticação e autorização
- **BCrypt** - Hash seguro de senhas
- **Swagger/OpenAPI** - Documentação interativa da API
- **Git/GitHub** - Controle de versão

## Funcionalidades

### Autenticação
- Registro de novos usuários
- Login com geração de token JWT
- Hash seguro de senhas com BCrypt
- Sistema de Roles (Admin/User)

### Gerenciamento de Tarefas
- Criar novas tarefas
- Listar todas as tarefas do usuário autenticado
- Buscar tarefa específica por ID
- Atualizar tarefa (título, descrição, status)
- Deletar tarefa
- Isolamento de dados por usuário (cada usuário só acessa suas próprias tarefas)

## Arquitetura

O projeto segue uma arquitetura em camadas bem definida:

```
TaskManagerAPI/
├── Controllers/       # Endpoints da API (camada de apresentação)
├── Services/          # Lógica de negócio
├── Models/            # Entidades do banco de dados
├── DTOs/              # Objetos de transferência de dados
├── Data/              # Configuração do Entity Framework
└── Middlewares/       # Interceptadores de requisições
```

## Endpoints da API

### Autenticação

#### Registrar usuário
```http
POST /api/auth/register
Content-Type: application/json

{
  "name": "Seu Nome",
  "email": "email@exemplo.com",
  "password": "senha123"
}
```

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "email@exemplo.com",
  "password": "senha123"
}
```

### Tarefas (Requer Autenticação)

#### Listar todas as tarefas
```http
GET /api/tasks
Authorization: Bearer {token}
```

#### Buscar tarefa específica
```http
GET /api/tasks/{id}
Authorization: Bearer {token}
```

#### Criar nova tarefa
```http
POST /api/tasks
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Título da tarefa",
  "description": "Descrição detalhada"
}
```

#### Atualizar tarefa
```http
PUT /api/tasks/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Novo título",
  "description": "Nova descrição",
  "isCompleted": true
}
```

#### Deletar tarefa
```http
DELETE /api/tasks/{id}
Authorization: Bearer {token}
```

## Como Executar o Projeto

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MySQL 8.0+](https://dev.mysql.com/downloads/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [Visual Studio Code](https://code.visualstudio.com/)

### Passo a passo

1. **Clone o repositório**
```bash
git clone https://github.com/Thalyson1806/TaskManagerAPI.git
cd TaskManagerAPI
```

2. **Configure a connection string**

Edite o arquivo `appsettings.json` e ajuste a connection string do MySQL:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=TaskManagerDB;User=root;Password=SUA_SENHA;"
  }
}
```

3. **Execute as migrations**

No Visual Studio, abra o **Package Manager Console** e execute:
```powershell
Update-Database
```

Ou via CLI:
```bash
dotnet ef database update
```

4. **Execute a aplicação**

No Visual Studio:
- Pressione `F5` ou clique no botão de play

Ou via CLI:
```bash
dotnet run
```

5. **Acesse a documentação Swagger**

Abra o navegador em: `https://localhost:XXXX/swagger`

## Banco de Dados

### Modelo de Dados

**Users**
- Id (PK)
- Name
- Email (único)
- PasswordHash
- RoleId (FK)
- CreatedAt
- UpdatedAt

**Roles**
- Id (PK)
- Name (Admin/User)

**TaskItems**
- Id (PK)
- Title
- Description
- IsCompleted
- UserId (FK)
- CreatedAt
- UpdatedAt

### Relacionamentos
- Role 1:N Users (um papel tem vários usuários)
- User 1:N TaskItems (um usuário tem várias tarefas)

## Segurança

- Senhas armazenadas com hash BCrypt (nunca em texto puro)
- Autenticação JWT stateless
- Tokens com expiração configurável
- Validação de propriedade de recursos (usuário só acessa suas tarefas)
- Validação de dados com Data Annotations

## Aprendizados e Conceitos Aplicados

- RESTful API design
- Arquitetura em camadas (separation of concerns)
- Dependency Injection
- Entity Framework Core (Code First)
- Migrations
- DTOs (Data Transfer Objects)
- Authentication vs Authorization
- Hashing de senhas
- Token-based authentication
- CRUD operations
- Git flow e Conventional Commits


Desenvolvido como projeto de portfólio para demonstração de habilidades em desenvolvimento backend com .NET
