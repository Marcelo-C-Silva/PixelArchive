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
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "PixelArchive.Web.dll"]
