using Microsoft.EntityFrameworkCore;
using ModulbankContest.Api.Entities;

namespace ModulbankContest.Api.Data;

public sealed class OperationsDbContext(DbContextOptions<OperationsDbContext> options) : DbContext(options)
{
    public DbSet<Operation> Operations => Set<Operation>();

    public DbSet<OperationEvent> OperationEvents => Set<OperationEvent>();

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
                .IsConcurrencyToken();

            entity.Property(operation => operation.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(operation => operation.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            entity.HasMany(operation => operation.Events)
                .WithOne(operationEvent => operationEvent.Operation)
                .HasForeignKey(operationEvent => operationEvent.OperationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OperationEvent>(entity =>
        {
            entity.ToTable("operation_history");
            entity.HasKey(operationEvent => operationEvent.EventId);

            entity.Property(operationEvent => operationEvent.EventId)
                .HasColumnName("event_id")
                .ValueGeneratedOnAdd();

            entity.Property(operationEvent => operationEvent.OperationId)
                .HasColumnName("operation_id")
                .HasMaxLength(128)
                .IsRequired();

            entity.Property(operationEvent => operationEvent.Type)
                .HasColumnName("type")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(operationEvent => operationEvent.FromStatus)
                .HasColumnName("from_status")
                .HasConversion<string>()
                .HasMaxLength(32);

            entity.Property(operationEvent => operationEvent.ToStatus)
                .HasColumnName("to_status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(operationEvent => operationEvent.Message)
                .HasColumnName("message")
                .HasMaxLength(1024)
                .IsRequired();

            entity.Property(operationEvent => operationEvent.OccuredAt)
                .HasColumnName("occured_at")
                .IsRequired();

            entity.HasIndex(operationEvent => operationEvent.OperationId);
        });
    }
}
