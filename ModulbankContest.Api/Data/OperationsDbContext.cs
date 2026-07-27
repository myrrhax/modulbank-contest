using Microsoft.EntityFrameworkCore;
using ModulbankContest.Api.Entities;

namespace ModulbankContest.Api.Data;

public sealed class OperationsDbContext(DbContextOptions<OperationsDbContext> options) : DbContext(options)
{
    public DbSet<Operation> Operations => Set<Operation>();

    public DbSet<OperationHistory> OperationHistory => Set<OperationHistory>();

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

            entity.HasMany(operation => operation.HistoryEvents)
                .WithOne(history => history.Operation)
                .HasForeignKey(history => history.OperationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OperationHistory>(entity =>
        {
            entity.ToTable("operation_history");
            entity.HasKey(history => history.EventId);

            entity.Property(history => history.EventId)
                .HasColumnName("event_id")
                .ValueGeneratedOnAdd();

            entity.Property(history => history.OperationId)
                .HasColumnName("operation_id")
                .HasMaxLength(128)
                .IsRequired();

            entity.Property(history => history.Type)
                .HasColumnName("type")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(history => history.FromStatus)
                .HasColumnName("from_status")
                .HasConversion<string>()
                .HasMaxLength(32);

            entity.Property(history => history.ToStatus)
                .HasColumnName("to_status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(history => history.Message)
                .HasColumnName("message")
                .HasMaxLength(1024)
                .IsRequired();

            entity.Property(history => history.OccuredAt)
                .HasColumnName("occured_at")
                .IsRequired();

            entity.HasIndex(history => history.OperationId);
        });
    }
}
