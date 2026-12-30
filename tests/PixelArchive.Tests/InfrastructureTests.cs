using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using PixelArchive.Domain.Entities;
using PixelArchive.Infrastructure;
using PixelArchive.Infrastructure.Data;

namespace PixelArchive.Tests;

public class InfrastructureTests
{
    private static IConfiguration Config(params (string Key, string? Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.ToDictionary(v => v.Key, v => v.Value))
            .Build();

    [Fact]
    public void Senha_separada_entra_na_connection_string()
    {
        var result = DependencyInjection.BuildConnectionString(Config(
            ("ConnectionStrings:PixelArchive", "Host=localhost;Database=teste"),
            ("Database:Password", "a;b=c")));

        var parsed = new NpgsqlConnectionStringBuilder(result);
        Assert.Equal("a;b=c", parsed.Password);
        Assert.Equal("teste", parsed.Database);
    }

    [Fact]
    public void Endereco_da_hospedagem_vira_connection_string()
    {
        var parsed = new NpgsqlConnectionStringBuilder(DependencyInjection.BuildConnectionString(Config(
            ("DATABASE_URL", "postgresql://dono:a%40b%3Ac@servidor.exemplo/banco?sslmode=require&channel_binding=require"))));

        Assert.Equal("servidor.exemplo", parsed.Host);
        Assert.Equal(5432, parsed.Port);
        Assert.Equal("banco", parsed.Database);
        Assert.Equal("dono", parsed.Username);
        Assert.Equal("a@b:c", parsed.Password);
        Assert.Equal(SslMode.Require, parsed.SslMode);
    }

    [Fact]
    public void Connection_string_vale_mais_que_o_endereco_da_hospedagem()
    {
        var result = DependencyInjection.BuildConnectionString(Config(
            ("ConnectionStrings:PixelArchive", "Host=localhost;Database=teste"),
            ("DATABASE_URL", "postgresql://dono:senha@servidor.exemplo/banco")));

        Assert.Equal("localhost", new NpgsqlConnectionStringBuilder(result).Host);
    }

    [Fact]
    public void Sem_connection_string_gera_erro_claro() =>
        Assert.Throws<InvalidOperationException>(() => DependencyInjection.BuildConnectionString(Config()));

    [Theory]
    [InlineData(typeof(Game))]
    [InlineData(typeof(Platform))]
    public void IgdbId_e_unico(Type entity)
    {
        var options = new DbContextOptionsBuilder<PixelArchiveDbContext>().UseNpgsql("Host=localhost").Options;
        using var db = new PixelArchiveDbContext(options);

        var index = db.Model.FindEntityType(entity)!.GetIndexes()
            .Single(i => i.Properties.Single().Name == "IgdbId");
        Assert.True(index.IsUnique);
    }
}
