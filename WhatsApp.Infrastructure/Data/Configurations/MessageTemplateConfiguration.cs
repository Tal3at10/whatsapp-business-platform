using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatsApp.Domain.Entities;

namespace WhatsApp.Infrastructure.Data.Configurations;

public class MessageTemplateConfiguration : IEntityTypeConfiguration<MessageTemplate>
{
    public void Configure(EntityTypeBuilder<MessageTemplate> builder)
    {
        builder.ToTable("MessageTemplates");

        builder.HasKey(mt => mt.Id);

        builder.Property(mt => mt.Id)
            .ValueGeneratedOnAdd();

        builder.Property(mt => mt.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(mt => mt.Name)
            .IsUnique();

        builder.Property(mt => mt.Content)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(mt => mt.Language)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(mt => mt.IsApproved)
            .IsRequired();

        builder.Property(mt => mt.CreatedAt)
            .IsRequired();
    }
}
