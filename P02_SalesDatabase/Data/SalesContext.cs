using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.Data
{
    public class SalesContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Store> Stores { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name)
                   .HasMaxLength(50)
                   .IsUnicode(true)
                   .IsRequired();

                entity.Property(p => p.Quantity)
                    .HasColumnType("float")
                    .IsRequired();

                entity.Property(p => p.Description)
                   .HasMaxLength(250)
                   .IsUnicode(true)
                   .HasDefaultValue("No description");



            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(c => c.Name)
                  .HasMaxLength(100)
                  .IsUnicode(true)
                  .IsRequired();

                entity.Property(c => c.Email)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .IsRequired();
            });

            modelBuilder.Entity<Store>(entity =>
            {

                entity.Property(s => s.Name)
                    .HasMaxLength(80)
                    .IsUnicode(true)
                    .IsRequired();
            });

            modelBuilder.Entity<Sale>()
                .Property(s => s.Date)
                .HasDefaultValueSql("GETDATE()") 
                .IsRequired();
        }
    }
}
