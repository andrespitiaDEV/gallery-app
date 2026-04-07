using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using Gallery.Entities;

namespace Gallery.Data
{
    public class GalleryDbContext : DbContext
    {
        public GalleryDbContext(DbContextOptions<GalleryDbContext> options) : base(options) { }

        public DbSet<Category> Category { get; set; }
        public DbSet<Content> Content { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Favorite> Favorite { get; set; }
        public DbSet<SlideshowConfig> SlideshowConfig { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(e =>
            {
                e.ToTable("category");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired().HasMaxLength(100);
                e.Property(x => x.Description).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<Content>(e =>
            {
                e.ToTable("content");
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).IsRequired().HasMaxLength(150);
                e.Property(x => x.Type).IsRequired().HasMaxLength(10);

                e.HasOne(x => x.Category)
                 .WithMany()
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Cascade)
                 .IsRequired();
            });

            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("app_user");
                e.HasKey(x => x.Id);
                e.Property(x => x.Username).IsRequired();
                e.Property(x => x.Email).IsRequired();
            });

            modelBuilder.Entity<Favorite>(e =>
            {
                e.ToTable("favorite");
                e.HasKey(x => new { x.UserId, x.ContentId });

                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
                e.HasOne(x => x.Content).WithMany().HasForeignKey(x => x.ContentId);
            });

            modelBuilder.Entity<SlideshowConfig>(e =>
            {
                e.ToTable("slideshow_config");
                e.HasKey(x => x.Id);
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            });
        }
    }
}
