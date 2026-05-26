using Microsoft.EntityFrameworkCore;

namespace NewsReaderApp.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<NewsSource> NewsSources { get; set; }
        public DbSet<NewsArticle> NewsArticles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NewsArticle>()
                .HasOne<NewsSource>()
                .WithMany()
                .HasForeignKey(a => a.SourceID);

            modelBuilder.Entity<Subscription>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(s => s.UserID);

            modelBuilder.Entity<Subscription>()
                .HasOne<NewsSource>()
                .WithMany()
                .HasForeignKey(s => s.SourceID);

            modelBuilder.Entity<Subscription>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(s => s.CategoryID);
        }
    }
}