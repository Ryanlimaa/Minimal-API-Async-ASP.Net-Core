using Microsoft.EntityFrameworkCore;
using CadastroUsuario.Models;
using CadastroUsuario.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DataBase");

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/cadastros", async (AppDbContext db) =>
    await db.Cadastrodb.ToListAsync());

app.MapGet("/cadastros/{id}", async (int id, AppDbContext db) =>
    await db.Cadastrodb.FindAsync(id) is Cadastro cad
    ? Results.Ok(cad)
    : Results.NotFound($"Cadastro com Id {id} não encontrado!")
);

app.MapPost("/cadastros", async (Cadastro cad, AppDbContext db) =>
{
    await db.Cadastrodb.AddAsync(cad);
    await db.SaveChangesAsync();
    return Results.Created($"/cadastros/{cad.Id}", cad);
});

app.MapPut("/cadastros/{id}", async (int id, Cadastro novoCad, AppDbContext db) =>
{
    var cad = await db.Cadastrodb.FindAsync(id);

    if (cad is null)
    {
        return Results.NotFound($"Cadastro com Id {id} não encontrado!");
    }

    cad.Id = novoCad.Id;
    cad.Nome = novoCad.Nome;
    cad.Email = novoCad.Email;
    cad.Telefone = novoCad.Telefone;
    cad.CPF = novoCad.CPF;

    await db.SaveChangesAsync();

    return Results.Ok("Cadastro alterado com sucesso");
});

app.MapDelete("/cadastros/{id}", async (int id, AppDbContext db) =>
{
    if (await db.Cadastrodb.FindAsync(id) is Cadastro cad)
    {
        db.Cadastrodb.Remove(cad);
        await db.SaveChangesAsync();
        return Results.Ok("Cadastro excluido com sucesso!");
    }

    return Results.NoContent();
});

app.Run();

