# Compila o site com o SDK completo.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY global.json ./
# Copie o código todo antes do restore: só com os .csproj, o .NET não vê os
# arquivos .razor e publica o site sem o blazor.web.js.
COPY src/ src/
RUN dotnet publish src/PixelArchive.Web -c Release -o /publish

# A imagem final leva só o site pronto, sem o SDK nem o código.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish .

# O jogo do dia muda à meia-noite de Brasília.
ENV TZ=America/Sao_Paulo

# Usa a porta da variável PORT, se a hospedagem definir uma; senão, a 80 (padrão da Vercel).
# Roda como root porque algumas hospedagens só deixam o root abrir a porta 80.
EXPOSE 80
ENTRYPOINT ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-80} exec dotnet PixelArchive.Web.dll"]
