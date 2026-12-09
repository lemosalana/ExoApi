using ExoApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Infrastructure.Data;

public class ExoApiContext : DbContext
{
    public ExoApiContext(DbContextOptions<ExoApiContext> options) : base(options)
    {
    }

    public DbSet<Livro> Livros { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Livro>(entity =>
        {
            entity.ToTable("Livros");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Titulo).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Senha).HasMaxLength(120).IsRequired();
        });
    }
}
