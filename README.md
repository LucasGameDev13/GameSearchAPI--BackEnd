# Level Up - Processo Seletivo: Desafio Técnico Back-End

**Participante:** Lucas Gomes de Carvalho

## Projeto: GameSearchAPI

### Descrição

Esta API permite que usuários recebam recomendações de jogos gratuitos, consultando a **Free-To-Play Games Database API**. Após recomendar um jogo, ele é salvo em um banco de dados para consultas futuras.

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

### Tecnologias Utilizadas

- Visual Studio 2022
- .NET 8
- C#
- Entity Framework Core (`Microsoft.EntityFrameworkCore` 8.0.0)
- Entity Framework Core Design (`Microsoft.EntityFrameworkCore.Design` 8.0.0)
- Entity Framework Core Tools (`Microsoft.EntityFrameworkCore.Tools` 8.0.0)
- Npgsql (driver PostgreSQL, 8.0.3)
- Npgsql.EntityFrameworkCore.PostgreSQL (8.0.0)
- Swashbuckle.AspNetCore (Swagger/OpenAPI, 6.6.2)

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

## Instalação

Siga os passos abaixo para baixar, configurar e executar a API localmente:

1. Abra o terminal do Git na sua máquina (**Git Bash**).

2. Clone o repositório do projeto com o comando:

   ```bash
   git clone https://github.com/LucasGameDev13/GameSearchAPI--BackEnd.git

   ```

3. Acesse a pasta do projeto com o comando: cd ~/Desktop/GameSearchAPI
   Esse comando é necessário caso queira executar comandos do terminal, como commit, branch ou pull.

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

### Abrindo o Projeto na Máquina

1. Abra o **Visual Studio 2022**.

2. Clique em **"Open a local folder" / "Abrir uma pasta local"**.

3. Navegue até a pasta clonada e clique em **Ok**.

4. O projeto será carregado no Visual Studio.

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

## Visualizando e Preparando os Pacotes da Aplicação

Com o projeto aberto, verifique se o **Target Framework** está definido como **.NET 8**:

1. Clique em **Solution Explorer**.

2. Clique no nome da aplicação (**GameSearchAPI**) e verifique se está configurado corretamente.

 <PropertyGroup>
 <TargetFramework>net8.0</TargetFramework> 
 <Nullable>enable</Nullable>
 <ImplicitUsings>enable</ImplicitUsings>
 </PropertyGroup>

Caso não esteja, siga os passos abaixo:

1. Clique com o botão direito no projeto → **Properties** → **Target Framework** → selecione **.NET 8.0**.

   > Importante: para escolher **.NET 8.0**, é necessário ter o SDK do .NET 8 instalado.  
   > Caso não apareça, instale pelo site oficial:
   > [https://dotnet.microsoft.com/pt-br/download/dotnet/8.0](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0)

2. Restaure os pacotes NuGet:
   - Clique em **Tools** → **NuGet Package Manager** → **Manage NuGet Packages for Solution** → **Restore**

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

## Preparando o Banco de Dados

1. Certifique-se de que o **PostgreSQL** está instalado e rodando.

2. Crie um banco de dados chamado **gamerepository** (ou outro nome de sua preferência).

   > Importante: as configurações do PostgreSQL em sua máquina (**Host/Port/User Id/Password/Database**) devem corresponder às definidas no arquivo `appsettings.Development.json`.

3. Configure a string de conexão no arquivo `appsettings.Development.json`:

"DefaultConnection": "Host=localhost;Port=5432;UserId=postgres;Password=SuaSenha;Database=gamerepository"

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

## Rodando a Migration para Conectar a Aplicação ao Banco de Dados

1. Clique em **Tools** → **NuGet Package Manager** → **Package Manager Console**.

2. No console, execute o comando:  
   Update-Database

Observações

- Após aplicar a migration, a aplicação estará conectada ao banco e pronta para uso.
- A pasta **Migrations** já está incluída no projeto e deve permanecer no repositório, garantindo que qualquer pessoa que clone o projeto consiga rodar `Update-Database` sem recriar as migrations.
- Para conferir as tabelas criadas, abra o gerenciador do **PostgreSQL** e verifique o banco configurado.

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

## Rodando a Aplicação

1. Clique no botão **Play** no Visual Studio.

2. A aplicação abrirá automaticamente no navegador através do **Swagger**, permitindo testar os endpoints diretamente.

## Endpoints

A API possui dois controladores principais:

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

### GameExternalController

Responsável por buscar jogos na **API externa** de forma aleatória ou por filtros.

**Modo de uso:**

- **GET** `/api/GameExternal/Recommend` (Forma Aleatória)

**No Swagger:**

1. Clique em **Try it Out** →
2. Clique em **Execute**

**Server Response:**

- **Code:** 200
- **Description:** OK

**Exemplo de resposta:**
{
"title": "Lost Light",
"genre": "Shooter",
"platform": "PC (Windows)",
"gameUrl": "https://www.freetogame.com/open/lost-light",
"ramMemory": 0,
"recommendationDate": "2025-09-14T22:56:46.2584979Z"
}

**Possíveis erros:**

- 500 – Server Not Found

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

**POST** `/api/GameExternal/Search` (Forma Por Filtros)

**No Swagger:**

1. Clique em **Try it Out** e preencha os campos:

   - **Genres** (obrigatório) – Lista de gêneros desejados
   - **Platform** (opcional) – `"PC"`, `"Browser"` ou ambos
   - **RamMemory** (opcional) – Memória RAM disponível

**Exemplo do corpo da requisição:**

{
"genres": ["shooter"],
"platform": "pc",
"ramMemory": 0
}

2. Clique em **Execute**

**Server Response:**

- **Code:** 200
- **Description:** OK

**Exemplo de resposta:**
{
"title": "Darwin Project",
"genre": "Shooter",
"platform": "PC (Windows)",
"gameUrl": "https://www.freetogame.com/open/darwin-project",
"ramMemory": 0,
"recommendationDate": "2025-09-14T23:02:34.5457157Z"
}

**Possíveis erros:**

- 400 – Please enter at least one valid game genre!!!
- 404 – No games found for the given filters!!!
- 500 – Server Not Found

//////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////

### GameDatabaseController

Responsável por buscar todos os jogos salvos no **banco de dados**.

**Modo de uso:**

- **GET** `/api/GameDatabase` (Forma de Busca no Banco de Dados)

**No Swagger:**

1. Clique em **Try it Out** →

2. Clique em **Execute**

**Server Response:**

- **Code:** 200
- **Description:** OK

**Response Body – Exemplo de resposta:**

[
{
"title": "Lost Light",
"genre": "Shooter",
"platform": "PC (Windows)",
"gameUrl": "https://www.freetogame.com/open/lost-light",
"ramMemory": 0,
"recommendationDate": "2025-09-14T22:56:46.258497Z"
},
{
"title": "Darwin Project",
"genre": "Shooter",
"platform": "PC (Windows)",
"gameUrl": "https://www.freetogame.com/open/darwin-project",
"ramMemory": 0,
"recommendationDate": "2025-09-14T23:02:34.545715Z"
}
]

**Possíveis erros:**

- 204 – No Content
