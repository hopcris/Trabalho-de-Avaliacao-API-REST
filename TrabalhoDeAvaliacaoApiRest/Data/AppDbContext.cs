using Microsoft.EntityFrameworkCore;
using TrabalhoApi.Models;

namespace TrabalhoApi.Data;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var produto = modelBuilder.Entity<Produto>();
        var cliente = modelBuilder.Entity<Cliente>();
        var categoria = modelBuilder.Entity<Categoria>();

        produto
            .Property(p => p.Nome)
            .HasMaxLength(120)
            .IsRequired();

        produto
            .Property(p => p.Preco)
            .HasPrecision(18, 2);


        cliente
            .Property(c => c.Nome)
            .HasMaxLength(100)
            .IsRequired();

        cliente
            .Property(c => c.Email)
            .IsRequired();

        cliente
            .Property(c => c.Idade)
            .IsRequired();

        categoria
            .Property(c => c.Nome)
            .HasMaxLength(80)
            .IsRequired();

        categoria
            .Property(c => c.Descricao)
            .HasMaxLength(200);
    }

}

