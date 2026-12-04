using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ListaDeTarefas.Models;

public static class TarefasExtensions
{
    public static void MapTarefaEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Tarefa").WithTags(nameof(Tarefa));

        group.MapGet("/", async (ListaDeTarefasContext db) =>
        {
            return await db.Tarefa.ToListAsync();
        })
        .WithName("GetAllTarefas");

        group.MapGet("/{id}", async Task<Results<Ok<Tarefa>, NotFound>> (int id, ListaDeTarefasContext db) =>
        {
            return await db.Tarefa.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is Tarefa model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetTarefaById");

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Tarefa tarefa, ListaDeTarefasContext db) =>
        {
            var affected = await db.Tarefa
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(m => m.Id, tarefa.Id)
                .SetProperty(m => m.Titulo, tarefa.Titulo)
                .SetProperty(m => m.Prazo, tarefa.Prazo)
                .SetProperty(m => m.Concluido, tarefa.Concluido)
        );

            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateTarefa");

        group.MapPost("/", async (Tarefa tarefa, ListaDeTarefasContext db) =>
        {
            db.Tarefa.Add(tarefa);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Tarefa/{tarefa.Id}",tarefa);
        })
        .WithName("CreateTarefa");

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, ListaDeTarefasContext db) =>
        {
            var affected = await db.Tarefa
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();

            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteTarefa");
    }
}
