using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("Articles");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => new { x.IsPublished, x.PublishedAt });
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(100);
        builder.Property(x => x.TitleEn).IsRequired().HasMaxLength(300);
        builder.Property(x => x.TitleRu).IsRequired().HasMaxLength(300);
        builder.Property(x => x.SummaryEn).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.SummaryRu).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.BodyEn).IsRequired();
        builder.Property(x => x.BodyRu).IsRequired();
        builder.Property(x => x.SeoTitleEn).IsRequired().HasMaxLength(300);
        builder.Property(x => x.SeoTitleRu).IsRequired().HasMaxLength(300);
        builder.Property(x => x.SeoDescriptionEn).IsRequired().HasMaxLength(500);
        builder.Property(x => x.SeoDescriptionRu).IsRequired().HasMaxLength(500);
        builder.Property(x => x.VideoUrl).HasMaxLength(500);
        builder.Property(x => x.VideoUrlEn).HasMaxLength(500);
        builder.Property(x => x.CoverImageUrl).HasMaxLength(500);

        builder.Property(x => x.Tags)
            .HasConversion(JsonListConversion.Converter<string>())
            .Metadata.SetValueComparer(JsonListConversion.Comparer<string>());

        builder.OwnsMany(x => x.Links, link =>
        {
            link.ToTable("ArticleLinks");
            link.WithOwner().HasForeignKey("ArticleId");
            link.Property<int>("Id");
            link.HasKey("Id");
            link.Property(x => x.Url).IsRequired().HasMaxLength(1000);
            link.Property(x => x.TitleEn).IsRequired().HasMaxLength(300);
            link.Property(x => x.TitleRu).IsRequired().HasMaxLength(300);
            link.Property(x => x.NoteEn).IsRequired().HasMaxLength(500);
            link.Property(x => x.NoteRu).IsRequired().HasMaxLength(500);
        });
        builder.Navigation(x => x.Links).AutoInclude();

        builder.OwnsMany(x => x.Videos, video =>
        {
            video.ToTable("ArticleVideos");
            video.WithOwner().HasForeignKey("ArticleId");
            video.Property<int>("Id");
            video.HasKey("Id");
            video.Property(x => x.Url).IsRequired().HasMaxLength(500);
            video.Property(x => x.TitleEn).IsRequired().HasMaxLength(300);
            video.Property(x => x.TitleRu).IsRequired().HasMaxLength(300);
            video.Property(x => x.Language).IsRequired().HasMaxLength(5);
        });
        builder.Navigation(x => x.Videos).AutoInclude();

        builder.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
