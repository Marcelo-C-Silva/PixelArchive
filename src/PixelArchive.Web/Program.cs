using Microsoft.EntityFrameworkCore;
using PixelArchive.Application.Interfaces;
using PixelArchive.Infrastructure;
using PixelArchive.Infrastructure.Data;
using PixelArchive.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Conta um visitante por navegador: quem já tem o cookie não conta de novo. O cookie não identifica ninguém.
// Quem chama é o js/visitantes.js, e não a página, para os robôs de busca não entrarem na conta.
app.MapPost("/visitantes", async (HttpContext http, IVisitorCounter counter) =>
{
    const string cookie = "visitante";
    // Sem o token de cancelamento: fechar a página no meio não pode somar sem gravar o cookie.
    if (await counter.GetTotalAsync(isNew: !http.Request.Cookies.ContainsKey(cookie)) is not { } total)
        return Results.Problem("Contador indisponível", statusCode: 503);

    http.Response.Headers.CacheControl = "no-store";
    http.Response.Cookies.Append(cookie, "1", new CookieOptions
    {
        // 400 dias é o máximo que os navegadores aceitam; cada visita renova o prazo.
        MaxAge = TimeSpan.FromDays(400),
        HttpOnly = true,
        SameSite = SameSiteMode.Lax,
        Secure = !app.Environment.IsDevelopment(),
    });
    return Results.Ok(total);
});

if (app.Environment.IsDevelopment())
{
    app.MapGet("/health/db", async (IDbContextFactory<PixelArchiveDbContext> factory, CancellationToken ct) =>
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Database.CanConnectAsync(ct)
            ? Results.Ok("PostgreSQL conectado")
            : Results.Problem("Sem conexão com o PostgreSQL", statusCode: 503);
    });
}

app.Run();
