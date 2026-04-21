using G_Net_34_EF04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_EF04
{
    internal class ApplicationDbContext :DbContext 
    {
       
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;DataBase=G_Net_34_EF04;Trusted_Connection=true;TrustServerCertificate=true");
        }
        #region Data Sets
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AccountCustomer> AccountCustomers { get; set; }
        #endregion

        #region FluentAPIS
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // AccountCustomer (M:M)
            modelBuilder.Entity<AccountCustomer>()
                .HasKey(ac => new { ac.AccountNumber, ac.CustomerId });

            modelBuilder.Entity<AccountCustomer>()
                .HasOne(ac => ac.Account)
                .WithMany(a => a.AccountCustomers)
                .HasForeignKey(ac => ac.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AccountCustomer>()
                .HasOne(ac => ac.Customer)
                .WithMany(c => c.AccountCustomers)
                .HasForeignKey(ac => ac.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AccountCustomer>()
                .Property(ac => ac.OwnershipType)
                .IsRequired();

            modelBuilder.Entity<AccountCustomer>()
                .Property(ac => ac.AccountStatus)
                .IsRequired();

            // Branch ↔ Manager (1:1)
            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Manager>(m => m.BranchId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Manager>()
                .HasIndex(m => m.BranchId)
                .IsUnique();

            // Branch  Accounts (1:M)
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // Account  Transactions (1:M)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);

            // Required Fields
            modelBuilder.Entity<Branch>()
                .Property(b => b.Name)
                .IsRequired();

            modelBuilder.Entity<Branch>()
                .Property(b => b.Address)
                .IsRequired();

            modelBuilder.Entity<Branch>()
                .Property(b => b.PhoneNumber)
                .IsRequired()
                .HasMaxLength(11);

            modelBuilder.Entity<Customer>()
                .Property(c => c.FullName)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(c => c.PhoneNumber)
                .IsRequired()
                .HasMaxLength(11);

            modelBuilder.Entity<Customer>()
                .Property(c => c.Address)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(c => c.NationalId)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(c => c.CustomerType)
                .IsRequired();

            modelBuilder.Entity<Manager>()
                .Property(m => m.FullName)
                .IsRequired();

            modelBuilder.Entity<Manager>()
                .Property(m => m.Email)
                .IsRequired();

            modelBuilder.Entity<Manager>()
                .Property(m => m.PhoneNumber)
                .IsRequired()
                .HasMaxLength(11);

            modelBuilder.Entity<Account>()
                .Property(a => a.AccountNumber)
                .HasMaxLength(20);

            modelBuilder.Entity<Account>()
                .Property(a => a.AccountType)
                .IsRequired();

            modelBuilder.Entity<Transaction>()
                .Property(t => t.TransactionType)
                .IsRequired();

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Note)
                .IsRequired();

            
            // Unique Constraints
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Manager>()
                .HasIndex(m => m.Email)
                .IsUnique();

            // Decimal Precision
            
            modelBuilder.Entity<Account>()
                .Property(a => a.CurrentBalance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");
        }
    
        #endregion
    }
}
