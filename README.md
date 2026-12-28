# PixelArchive

Museu digital de videogames: catálogo pesquisável de jogos, com capas, anos e plataformas vindos da [IGDB](https://www.igdb.com).

> MVP completo: busca, filtros por ano e plataforma, detalhes do jogo e consoles por geração. Também tem uma linha do tempo com os marcos da história dos videogames.

## Tecnologias

C# / .NET 10, Blazor Web App, PostgreSQL, Entity Framework Core e IGDB API.

## Como rodar

Requisitos: .NET 10 SDK, PostgreSQL e um aplicativo registrado no [console da Twitch](https://dev.twitch.tv/console).

1. Crie um usuário só para o site e um banco que pertença a ele (não use o `postgres` no site):

   ```sql
   CREATE ROLE pixelarchive_app LOGIN PASSWORD 'SENHA';
   CREATE DATABASE pixelarchive OWNER pixelarchive_app;
   ```

   Se precisar, ajuste o servidor e a porta em `src/PixelArchive.Web/appsettings.Development.json`.
2. Salve os segredos fora do código:

   ```sh
   dotnet user-secrets set "Database:Password" "SENHA" --project src/PixelArchive.Web
   dotnet user-secrets set "IGDB:ClientId" "CLIENT_ID" --project src/PixelArchive.Web
   dotnet user-secrets set "IGDB:ClientSecret" "CLIENT_SECRET" --project src/PixelArchive.Web
   ```

3. Crie as tabelas e inicie o site:

   ```sh
   dotnet tool restore
   dotnet ef database update -p src/PixelArchive.Infrastructure -s src/PixelArchive.Web
   dotnet run --project src/PixelArchive.Web
   ```

O catálogo fica em `http://localhost:5244/catalogo`.

No Windows, clone em uma pasta de caminho curto (por exemplo, `C:\dev`), para não passar do limite de 260 caracteres.

## Testes

```sh
dotnet test
```

## Créditos

Dados e capas fornecidos pela [IGDB](https://www.igdb.com).

Fontes: [IBM Plex Mono](https://github.com/IBM/plex) e [Playfair Display SC](https://github.com/clauseggers/Playfair-Display) (SIL OFL 1.1). O logo usa a [AmazDooM](https://www.dafont.com/amazdoom.font), de Amazingmax, sob [CC BY-NC 3.0](https://creativecommons.org/licenses/by-nc/3.0/): só uso não comercial.

GIFs de páginas antigas do GeoCities, via [GifCities](https://gifcities.org), do Internet Archive. A origem de cada um está em `src/PixelArchive.Web/wwwroot/gifs/ORIGEM.txt`.
