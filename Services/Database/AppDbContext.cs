using BTCN.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using ProfileModel = BTCN.Models.Profile;
using TemplateModel = BTCN.Models.Template;

namespace BTCN.Services.Database
{
    /// <summary>
    /// Entity Framework Core DbContext for the application
    /// </summary>
    public class AppDbContext : DbContext
    {
        public DbSet<ProfileModel> Profiles { get; set; }
        public DbSet<Canvas> Canvases { get; set; }
        public DbSet<Shape> Shapes { get; set; }
        public DbSet<TemplateModel> Templates { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "BTCN",
                    Helpers.Constants.DatabaseFilename);

                var directory = Path.GetDirectoryName(dbPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Profile entity
            modelBuilder.Entity<ProfileModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Theme).HasMaxLength(20);
                entity.HasIndex(e => e.IsActive);
            });

            // Configure Canvas entity
            modelBuilder.Entity<Canvas>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.HasOne(e => e.Profile)
                    .WithMany()
                    .HasForeignKey(e => e.ProfileId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Shapes)
                    .WithOne(s => s.Canvas)
                    .HasForeignKey(s => s.CanvasId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Shape entity
            modelBuilder.Entity<Shape>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
                entity.Property(e => e.GeometryData).IsRequired();
                entity.HasOne(e => e.Canvas)
                    .WithMany(c => c.Shapes)
                    .HasForeignKey(e => e.CanvasId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Template)
                    .WithMany(t => t.Shapes)
                    .HasForeignKey(e => e.TemplateId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Template entity
            modelBuilder.Entity<TemplateModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.HasOne(e => e.Profile)
                    .WithMany()
                    .HasForeignKey(e => e.ProfileId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Shapes)
                    .WithOne(s => s.Template)
                    .HasForeignKey(s => s.TemplateId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed default profile
            modelBuilder.Entity<ProfileModel>().HasData(
                new ProfileModel
                {
                    Id = 1,
                    Name = "Default Profile",
                    Theme = Helpers.Constants.Themes.System,
                    DefaultCanvasWidth = 1000,
                    DefaultCanvasHeight = 800,
                    DefaultCanvasBackground = "#FFFFFF",
                    DefaultStrokeColor = "#000000",
                    DefaultStrokeThickness = 2.0,
                    DefaultStrokeStyle = Helpers.Constants.StrokeStyles.Solid,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed sample profile
            modelBuilder.Entity<ProfileModel>().HasData(
                new ProfileModel
                {
                    Id = 2,
                    Name = "Dark Theme Profile",
                    Theme = Helpers.Constants.Themes.Dark,
                    DefaultCanvasWidth = 800,
                    DefaultCanvasHeight = 600,
                    DefaultCanvasBackground = "#1E1E1E",
                    DefaultStrokeColor = "#FFFFFF",
                    DefaultStrokeThickness = 3.0,
                    DefaultStrokeStyle = Helpers.Constants.StrokeStyles.Solid,
                    IsActive = false,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
