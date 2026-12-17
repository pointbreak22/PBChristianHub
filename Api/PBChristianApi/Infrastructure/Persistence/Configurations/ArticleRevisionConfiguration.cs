using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ArticleRevisionConfiguration : IEntityTypeConfiguration<ArticleRevision>
{
    public void Configure(EntityTypeBuilder<ArticleRevision> builder)
    {
        builder.ToTable("ArticleRevisions");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.ArticleId, x.CreatedAt });
        builder.Property(x => x.Note).IsRequired().HasMaxLength(500);
        builder.Property(x => x.SnapshotJson).IsRequired();

        // An article's history goes with it.
        builder.HasOne<Article>().WithMany().HasForeignKey(x => x.ArticleId).OnDelete(DeleteBehavior.Cascade);
    }
}
