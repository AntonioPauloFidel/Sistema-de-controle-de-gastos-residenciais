using ExpenseControl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseControl.Api.Data;

/// <summary>
/// Contexto do Entity Framework Core responsável pelo acesso ao banco de dados SQLite.
/// O arquivo do banco (db_gastos.db, configurado em appsettings.json) é criado
/// automaticamente na primeira execução (ver Program.cs) e persiste em disco entre
/// reinicializações da aplicação — atendendo ao requisito de persistência dos dados.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Person> Pessoas => Set<Person>();
    public DbSet<Transaction> Transacoes => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).IsRequired().HasMaxLength(200);

            // Regra de negócio: ao deletar uma pessoa, todas as suas transações
            // devem ser deletadas em cascata. Isso é reforçado explicitamente também
            // no PersonService, para não depender apenas do comportamento do banco.
            entity.HasMany(p => p.Transactions)
                  .WithOne(t => t.Person)
                  .HasForeignKey(t => t.PersonId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Descricao).IsRequired().HasMaxLength(300);

            // Armazena o enum como texto (ex.: "Receita") no banco, o que facilita
            // a leitura direta das tabelas durante depuração.
            entity.Property(t => t.Tipo).HasConversion<string>().HasMaxLength(20);
        });
    }
}
