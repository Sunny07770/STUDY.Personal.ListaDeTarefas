using Microsoft.EntityFrameworkCore;

public class ListaDeTarefasContext(DbContextOptions<ListaDeTarefasContext> options) : DbContext(options)
{
    public DbSet<ListaDeTarefas.Models.Tarefa> Tarefa { get; set; } = default!;
}
