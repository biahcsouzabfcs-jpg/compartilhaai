# Compartilhaaí Reversa API — ESG (.NET 8)

API RESTful desenvolvida em **ASP.NET Core 8** para gestão de logística reversa de equipamentos eletrônicos, alinhada aos pilares de sustentabilidade (**ESG**).

## Arquitetura e Padrões Aplicados
* **Padrão MVVM:** Separação estrita entre `Models` (entidades de domínio), `ViewModels` (contratos de entrada/saída com validação via DataAnnotations e metadados de paginação) e `Controllers`/`Services`.
* **Camadas Desacopladas:** `Controllers` -> `Services` -> `Repositories` -> `DatabaseContext` (Entity Framework Core 8 + Oracle).
* **Otimização e Paginação:** Consultas de leitura otimizadas com `.AsNoTracking()`, `.Include()` (Eager Loading) e paginação via `.Skip()` e `.Take()`.
* **Segurança (JWT + RBAC):** Autenticação via Bearer Token e controle de acesso baseado em perfis (`operador`, `analista`, `gerente`).
* **Tratamento Global de Exceções:** Padronização de respostas de erro HTTP (`400`, `404`, `500`) com `IExceptionHandler`.
* **Testes Automatizados:** Projeto `Compartilhaai.Tests` com **xUnit** validando o retorno `StatusCode 200` em todos os controllers.

## Como Executar

### 1. Configurar Banco de Dados (Oracle FIAP)
Preencha `User ID` e `Password` na chave `DatabaseConnection` em `src/Compartilhaai.Api/appsettings.json` e aplique as migrations:
\`\`\`bash
dotnet ef database update --project src/Compartilhaai.Api
\`\`\`

### 2. Iniciar a API
\`\`\`bash
dotnet run --project src/Compartilhaai.Api
\`\`\`
Acesse a documentação interativa em `http://localhost:<porta>/swagger`.

### 3. Autenticação (JWT)
Endpoint `POST /api/Auth/login`:
* **Gerente (acesso total):** `username`: `gerente01` | `password`: `password123`
* **Analista:** `username`: `analista01` | `password`: `password123`
* **Operador:** `username`: `operador01` | `password`: `password123`

### 4. Executar Testes Unitários (xUnit)
\`\`\`bash
dotnet test
\`\`\`