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
