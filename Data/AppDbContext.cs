using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E3_Barroc_Intens.Models;
using Microsoft.EntityFrameworkCore;

namespace E3_Barroc_Intens.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<StockMutation> StockMutations => Set<StockMutation>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<ContractLine> ContractLines => Set<ContractLine>();

        // Alleen actieve producten. Gebruik dit bij het kiezen van producten voor een nieuwe offerte.
        public IQueryable<Product> ActiveProducts => Products.Where(p => p.IsActive);

        private const string ConnectionString =
            "server=localhost;port=3306;database=e3_barroc_intens;user=root;password=";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                ConnectionString,
                new MySqlServerVersion(new Version(8, 0, 36)));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username).IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductCode).IsUnique();

            // MySQL allows multiple NULLs in a unique index → prospects without customer number are fine
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.CustomerNumber).IsUnique();

            // Store enums as text
            modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Product>().Property(p => p.Category).HasConversion<string>().HasMaxLength(30);
            modelBuilder.Entity<Contract>().Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

            // Relations with User: no cascade delete
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.BkrCheckedBy).WithMany()
                .HasForeignKey(c => c.BkrCheckedById)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Note>()
                .HasOne(n => n.User).WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockMutation>()
                .HasOne(s => s.User).WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.User).WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Don't delete a product that is used in a contract line or mutation
            modelBuilder.Entity<ContractLine>()
                .HasOne(l => l.Product).WithMany()
                .HasForeignKey(l => l.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockMutation>()
                .HasOne(s => s.Product).WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contract lines are deleted with the contract
            modelBuilder.Entity<ContractLine>()
                .HasOne(l => l.Contract).WithMany(c => c.Lines)
                .HasForeignKey(l => l.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            SeedData.Seed(modelBuilder);
        }
    }
}
