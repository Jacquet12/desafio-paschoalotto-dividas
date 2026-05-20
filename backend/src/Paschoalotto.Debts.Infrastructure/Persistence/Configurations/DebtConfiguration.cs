using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paschoalotto.Debts.Infrastructure.Persistence.Entities;

namespace Paschoalotto.Debts.Infrastructure.Persistence.Configurations;

public class DebtConfiguration : IEntityTypeConfiguration<DebtEntity>
{
    public void Configure(EntityTypeBuilder<DebtEntity> builder)
    {
        builder.ToTable("debts");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.CustomerId).HasColumnName("customer_id").IsRequired();
        builder.Property(x => x.ProductName).HasColumnName("product_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.InstallmentNumber).HasColumnName("installment_number").IsRequired();
        builder.Property(x => x.OriginalAmount).HasColumnName("original_amount").HasColumnType("numeric(18,2)").IsRequired();
        builder.Property(x => x.DueDate).HasColumnName("due_date").IsRequired();
        builder.Property(x => x.AdministrativeFee).HasColumnName("administrative_fee").HasColumnType("numeric(18,2)").IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.DueDate);

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Debts)
            .HasForeignKey(x => x.CustomerId)
            .HasConstraintName("fk_debts_customers_customer_id");
    }
}
