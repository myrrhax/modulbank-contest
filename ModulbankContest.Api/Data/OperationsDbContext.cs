using Microsoft.EntityFrameworkCore;
using ModulbankContest.Api.Entities;

namespace ModulbankContest.Api.Data;

public sealed class OperationsDbContext(DbContextOptions<OperationsDbContext> options) : DbContext(options)
{
    public DbSet<Operation> Operations => Set<Operation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Operation>(entity =>
        {
            entity.ToTable("operations");
            entity.HasKey(operation => operation.OperationId);

            entity.Property(operation => operation.OperationId)
                .HasColumnName("operation_id")
                .HasMaxLength(128);

            entity.Property(operation => operation.Amount)
                .HasColumnName("amount")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(operation => operation.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .IsRequired();

            entity.Property(operation => operation.Description)
                .HasColumnName("description")
                .HasMaxLength(1024);

            entity.Property(operation => operation.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(operation => operation.ProviderPaymentId)
                .HasColumnName("provider_payment_id")
                .HasMaxLength(128);

            entity.Property(operation => operation.Version)
                .HasColumnName("version")
                .IsRowVersion();

            entity.Property(operation => operation.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(operation => operation.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();
        });
    }
}
