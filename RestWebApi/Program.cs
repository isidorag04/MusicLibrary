using Application;
using Domain;
using Infrastructure;
using Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<BibliotekaContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Baza")));
builder.Services.AddSingleton<KesKataloga>();
builder.Services.AddValidatorsFromAssemblyContaining<Pravila>();
builder.Services.AddMediatR(c => c.RegisterServicesFromAssemblyContaining<Pretraga>());
builder.Services.AddIdentityCore<Korisnik>().AddRoles<IdentityRole<int>>().AddEntityFrameworkStores<BibliotekaContext>();
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddSingleton(key);
builder.Services.AddScoped<IJwtService, JwtTokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
    o.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = key,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "MusicLibrary",
        ValidAudience = "Katalog",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
    await Seed.Pokreni(scope.ServiceProvider);
app.UseExceptionHandler();
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (Exception ex) when (ex is ValidationException or ArgumentException or KeyNotFoundException)
    {
        var poruka = ex is ValidationException v ? string.Join(" ", v.Errors.Select(e => e.ErrorMessage)) : ex.Message;
        await Results.Problem(title: poruka, statusCode: ex is KeyNotFoundException ? 404 : 400).ExecuteAsync(ctx);
    }
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapOpenApi();
app.Run();
