# PixelArchive

Museu digital de videogames: catálogo pesquisável de jogos, com capas, anos e plataformas vindos da [IGDB](https://www.igdb.com).

## Sumário

- [O que tem no site](#o-que-tem-no-site)
- [Tecnologias](#tecnologias)
- [Como rodar](#como-rodar)
  - [1. Instale os requisitos](#1-instale-os-requisitos)
  - [2. Baixe o projeto](#2-baixe-o-projeto)
  - [3. Pegue as credenciais da IGDB](#3-pegue-as-credenciais-da-igdb)
  - [4. Crie o banco de dados](#4-crie-o-banco-de-dados)
  - [5. Salve os segredos](#5-salve-os-segredos)
  - [6. Crie as tabelas e inicie o site](#6-crie-as-tabelas-e-inicie-o-site)
- [Configurações](#configurações)
- [Problemas comuns](#problemas-comuns)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Testes](#testes)
- [Créditos](#créditos)

## O que tem no site

| Página | Endereço | O que faz |
| --- | --- | --- |
| Início | `/` | Jogo do dia, busca rápida e destaques do acervo |
| Catálogo | `/catalogo` | Busca de jogos, com filtros por ano e plataforma |
| Jogo | `/jogo/{id}` | Capa, resumo, lançamento, empresas, gêneros, plataformas e imagens |
| Consoles | `/consoles` | Consoles de mesa e portáteis, separados por geração |
| Linha do tempo | `/linha-do-tempo` | Marcos da história dos videogames, por década |

Todas as páginas têm um player com músicas no clima dos anos 2000 (drum and bass, breakbeat, trip hop, eletrônica sombria), que começa sozinho, em ordem aleatória, e continua tocando ao navegar pelo site. Quando o navegador bloqueia o som automático, a música começa no primeiro clique ou tecla. Quem clica em parar não ouve de novo até clicar em tocar. Para trocar as faixas, coloque os arquivos em `src/PixelArchive.Web/wwwroot/music` e edite `src/PixelArchive.Web/Components/Shared/Playlist.cs`.

A coluna da esquerda mostra o total de visitantes, contando um por aparelho: na primeira visita, o navegador recebe um cookie sem nenhuma identificação, e recarregar a página não conta de novo. Outro navegador, uma janela anônima ou a limpeza dos cookies contam como visitante novo. O total fica no PostgreSQL; sem o banco, o contador não aparece e o resto do site funciona.

Os resumos dos jogos aparecem em inglês, como vêm da IGDB.

## Tecnologias

C# / .NET 10, Blazor Web App, PostgreSQL, Entity Framework Core e IGDB API.

## Como rodar

### 1. Instale os requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), versão 10.0.404 ou mais recente da linha 10.0. Confira com `dotnet --version`.
- [PostgreSQL](https://www.postgresql.org/download/). Anote a porta e a senha do usuário `postgres` escolhidas na instalação.
- [Git](https://git-scm.com/downloads).
- Uma conta na [Twitch](https://www.twitch.tv), usada no passo 3.

### 2. Baixe o projeto

```sh
git clone https://github.com/Marcelo-C-Silva/PixelArchive.git
cd PixelArchive
```

No Windows, clone em uma pasta de caminho curto (por exemplo, `C:\dev`), para não passar do limite de 260 caracteres.

Rode os comandos dos próximos passos dentro da pasta `PixelArchive`.

### 3. Pegue as credenciais da IGDB

A IGDB pertence à Twitch, então o acesso à API é criado no site da Twitch. É gratuito para uso não comercial.

Você só precisa de dois códigos: o **Client ID** e o **Client Secret**. O token de acesso em si **não precisa ser gerado à mão**: o PixelArchive usa os dois códigos para pedir o token à Twitch e o renova sozinho.

1. **Entre na sua conta** em [twitch.tv](https://www.twitch.tv), ou crie uma, e confirme o e-mail.
2. **Ative a verificação em duas etapas (2FA)** em [Configurações → Segurança e privacidade](https://www.twitch.tv/settings/security). Ela é exigida para registrar aplicativos.
3. **Abra a página de registro** em [dev.twitch.tv/console/apps/create](https://dev.twitch.tv/console/apps/create), usando a mesma conta. Se ela já estava aberta quando você ativou o 2FA, recarregue.
4. **Preencha o formulário:**

   | Campo | O que colocar |
   | --- | --- |
   | Nome (*Name*) | Um nome que ninguém usou na Twitch, como `pixelarchive-seunome` |
   | URLs de redirecionamento OAuth (*OAuth Redirect URLs*) | `http://localhost`, e clique em **Adicionar** (*Add*). A IGDB não usa este campo, mas ele é obrigatório |
   | Categoria (*Category*) | A que mais combinar com o seu uso; não afeta o PixelArchive |
   | Tipo de cliente (*Client Type*) | **Confidencial** (*Confidential*). Sem isso, não dá para gerar o Client Secret |

5. **Marque "Não sou um robô"** e clique em **Criar** (*Create*).
6. **Abra o aplicativo:** na [lista de aplicativos](https://dev.twitch.tv/console/apps), clique em **Gerenciar** (*Manage*) ao lado do que você criou.
7. **Copie o Client ID** (*ID do cliente*), que aparece nessa página.
8. **Gere o Client Secret:** clique em **Novo segredo** (*New Secret*), confirme e copie o código na hora para um lugar seguro.

Os nomes dos botões podem variar um pouco conforme o idioma da sua conta.

> [!WARNING]
> O Client Secret funciona como uma senha: não publique, não mande para ninguém e não coloque em arquivos do projeto. Se ele vazar, ou se você o perder, clique em **Novo segredo** outra vez. O anterior deixa de funcionar, e você precisa salvar o novo no passo 5.

### 4. Crie o banco de dados

Crie um usuário só para o site e um banco que pertença a ele (não use o `postgres` no site).

1. Abra o **pgAdmin** ou o **SQL Shell (psql)**, instalados junto com o PostgreSQL no Windows, e entre com o usuário `postgres`.
2. Troque `SENHA` por uma senha sua e execute **um comando de cada vez**:

   ```sql
   CREATE ROLE pixelarchive_app LOGIN PASSWORD 'SENHA';
   ```

   ```sql
   CREATE DATABASE pixelarchive OWNER pixelarchive_app;
   ```

3. **Confira a porta.** O projeto procura o PostgreSQL na porta **5433**, mas a porta padrão dele é a **5432**. Se a sua não for a 5433, informe a certa:

   ```sh
   dotnet user-secrets set "ConnectionStrings:PixelArchive" "Host=localhost;Port=5432;Database=pixelarchive;Username=pixelarchive_app" --project src/PixelArchive.Web
   ```

### 5. Salve os segredos

Os segredos ficam no *User Secrets* do .NET: uma pasta do seu usuário, fora do projeto, que não vai para o Git.

Troque `SENHA` pela senha do passo 4, e `CLIENT_ID` e `CLIENT_SECRET` pelos códigos do passo 3. Mantenha as aspas.

```sh
dotnet user-secrets set "Database:Password" "SENHA" --project src/PixelArchive.Web
dotnet user-secrets set "IGDB:ClientId" "CLIENT_ID" --project src/PixelArchive.Web
dotnet user-secrets set "IGDB:ClientSecret" "CLIENT_SECRET" --project src/PixelArchive.Web
```

Para conferir o que foi salvo (o comando mostra os segredos na tela):

```sh
dotnet user-secrets list --project src/PixelArchive.Web
```

### 6. Crie as tabelas e inicie o site

```sh
dotnet tool restore
dotnet ef database update -p src/PixelArchive.Infrastructure -s src/PixelArchive.Web
dotnet run --project src/PixelArchive.Web
```

Abra e confira:

- **IGDB:** `http://localhost:5244/catalogo` deve mostrar jogos com capa.
- **Banco:** `http://localhost:5244/health/db` deve responder `PostgreSQL conectado`.

Para parar o site, aperte `Ctrl+C` no terminal. Nas próximas vezes, basta o `dotnet run`.

## Configurações

| Chave | Para que serve | Onde fica |
| --- | --- | --- |
| `ConnectionStrings:PixelArchive` | Servidor, porta, banco e usuário, sem a senha | `appsettings.Development.json`, ou User Secrets para mudar só na sua máquina |
| `Database:Password` | Senha do usuário do banco | User Secrets |
| `IGDB:ClientId` | Client ID da Twitch | User Secrets |
| `IGDB:ClientSecret` | Client Secret da Twitch | User Secrets |

O User Secrets só é lido em desenvolvimento. Fora dele, use variáveis de ambiente, trocando `:` por `__` (dois sublinhados), como em `IGDB__ClientId`. O endereço do banco vem de `ConnectionStrings__PixelArchive` ou, se ela não existir, de `DATABASE_URL`, no formato `postgresql://usuario:senha@servidor/banco`. Hospedagens como a Vercel criam a `DATABASE_URL` sozinhas ao conectar um banco ao projeto. As tabelas são criadas na primeira visita.

## Problemas comuns

Quando algo falha na consulta aos jogos, a página mostra só um aviso genérico. O motivo aparece no terminal em que o site está rodando.

| Mensagem ou sintoma | O que fazer |
| --- | --- |
| `Configure IGDB:ClientId e IGDB:ClientSecret.` | Falta salvar um dos dois códigos. Refaça o passo 5 e reinicie o site. |
| `A Twitch recusou a autenticação (HTTP 400)` ou `(HTTP 403)` | O Client ID ou o Client Secret está errado ou foi substituído. Copie os dois de novo e reinicie o site. |
| `A IGDB respondeu HTTP 429.` | Consultas demais (o limite é de 4 por segundo). Espere um pouco e tente de novo. |
| `Não foi possível falar com a IGDB.` | Verifique a internet, o firewall ou o proxy. |
| Não aparece o botão para gerar o Client Secret | Confira se o tipo de cliente do aplicativo está como **Confidencial**. |
| A Twitch não deixa registrar o aplicativo | Confirme o e-mail, ative o 2FA e recarregue a página. Se o problema for o nome, tente outro. |
| Conexão recusada pelo PostgreSQL | Veja se ele está em execução e se a porta está certa (passo 4). |
| `password authentication failed` | A senha em `Database:Password` não é a do usuário `pixelarchive_app`. |
| `CREATE DATABASE cannot run inside a transaction block` | Execute os dois comandos SQL separadamente. |
| O .NET diz que não achou um SDK compatível | Instale o .NET 10 SDK na versão indicada no passo 1. |

## Estrutura do projeto

```text
src/
  PixelArchive.Domain/          Entidades (jogo e plataforma)
  PixelArchive.Application/     Regras do catálogo, consoles e linha do tempo
  PixelArchive.Infrastructure/  Cliente da IGDB, banco de dados e migrations
  PixelArchive.Web/             Site em Blazor: páginas, layout e estilos
tests/
  PixelArchive.Tests/           Testes automatizados
```

As páginas consultam a IGDB direto e guardam as respostas em memória: 10 minutos para jogos e 24 horas para plataformas e consoles. No PostgreSQL, só o contador de visitantes está em uso; as tabelas de jogos e plataformas já existem, mas as páginas ainda não as usam.

## Testes

```sh
dotnet test
```

Os testes não precisam do banco nem das credenciais da IGDB.

## Créditos

Dados e capas fornecidos pela [IGDB](https://www.igdb.com).

Fontes: [IBM Plex Mono](https://github.com/IBM/plex) e [Playfair Display SC](https://github.com/clauseggers/Playfair-Display) (SIL OFL 1.1). O logo usa a [AmazDooM](https://www.dafont.com/amazdoom.font), de Amazingmax, sob [CC BY-NC 3.0](https://creativecommons.org/licenses/by-nc/3.0/): só uso não comercial.

GIFs de páginas antigas do GeoCities, via [GifCities](https://gifcities.org), do Internet Archive. A origem de cada um está em `src/PixelArchive.Web/wwwroot/gifs/ORIGEM.txt`.

Selos 88x31 da [The 88x31 GIF Collection](https://cyber.dabamos.de/88x31/), que permite copiar os botões. As marcas e os personagens são dos seus donos.

Músicas do [OpenGameArt](https://opengameart.org), sob CC0, CC BY 3.0 ou CC BY 4.0. O autor, a origem e a licença de cada uma estão em `src/PixelArchive.Web/Components/Shared/Playlist.cs` e aparecem no rodapé do site.
