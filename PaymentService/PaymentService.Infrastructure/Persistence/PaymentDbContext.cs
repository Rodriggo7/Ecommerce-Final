// Archivo: Persistence/PaymentDbContext.cs
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;

namespace PaymentService.Infrastructure.Persistence;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
    {
    }

    public DbSet<PaymentRecord> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PaymentRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            // Le decimos a EF Core que 'Amount' es un Value Object.
            // Al quitar HasColumnName, el In-Memory provider deja de quejarse.
            entity.OwnsOne(e => e.Amount);
        });
    }
}