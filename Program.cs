using Microsoft.EntityFrameworkCore;
using TarefasApi.Data;
using TarefasApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TarefaContext>(options =>
    options.UseInMemoryDatabase("TarefaList"));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/tarefas", async (TarefaContext db) => 
    await db.TB_TAREFAS.ToListAsync());

app.MapGet("/tarefas/{id}", async (int id, TarefaContext db) =>
{
    var tarefa = await db.TB_TAREFAS.FindAsync(id);
    return tarefa is not null ? Results.Ok(tarefa) : Results.NotFound();
});

app.MapPost("/tarefas", async (Tarefa tarefa, TarefaContext db) =>
{
    // Validação básica
    if (string.IsNullOrWhiteSpace(tarefa.Nome))
        return Results.BadRequest("Nome da tarefa é obrigatório");

    db.TB_TAREFAS.Add(tarefa);
    await db.SaveChangesAsync();
 
    return Results.Created($"/tarefas/{tarefa.Id}", tarefa);
});

app.MapPut("/tarefas/{id}", async (int id, Tarefa updatedTarefa, TarefaContext db) =>
{
    var tarefa = await db.TB_TAREFAS.FindAsync(id);
 
    if (tarefa is null) 
        return Results.NotFound();

    // Validação básica
    if (string.IsNullOrWhiteSpace(updatedTarefa.Nome))
        return Results.BadRequest("Nome da tarefa é obrigatório");
 
    tarefa.Nome = updatedTarefa.Nome;
    tarefa.FoiConcluida = updatedTarefa.FoiConcluida;
 
    await db.SaveChangesAsync();
 
    return Results.NoContent();
});

app.MapDelete("/tarefas/{id}", async (int id, TarefaContext db) =>
{
    var tarefa = await db.TB_TAREFAS.FindAsync(id);
    
    if (tarefa is null)
        return Results.NotFound();

    db.TB_TAREFAS.Remove(tarefa);
    await db.SaveChangesAsync();
    
    return Results.Ok(tarefa);
});


app.MapGet("/", () => "API de Tarefas está funcionando!");

app.Run();