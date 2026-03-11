using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System;

namespace KonyvtarApp
{
    
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Price { get; set; }
    }

    
    public class KonyvtarContext : DbContext
    {
        public KonyvtarContext() { }

        public KonyvtarContext(DbContextOptions<KonyvtarContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

                optionsBuilder.UseMySql(
     "server=localhost;database=konyvtar;user=root;password=;"
     
                );
                
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Book>(entity =>
            {
                entity.ToTable("books");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Title)
                    .HasColumnName("title")
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Author)
                    .HasColumnName("author")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.Year)
                    .HasColumnName("year");

                entity.Property(e => e.Price)
                    .HasColumnName("price");
            });
        }
    }
}