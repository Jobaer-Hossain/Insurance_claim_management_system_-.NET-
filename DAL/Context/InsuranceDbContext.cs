using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Context
{
    public class InsuranceDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimApproval> ClaimApprovals { get; set; }
        public DbSet<ClaimDocument> ClaimDocuments { get; set; }
        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Policies → Customers
            modelBuilder.Entity<Policy>()
                .HasRequired(p => p.Customer)
                .WithMany(c => c.Policies)
                .HasForeignKey(p => p.CustomerId)
                .WillCascadeOnDelete(false);  

            // Claims → Customers
            modelBuilder.Entity<Claim>()
                .HasRequired(c => c.Customer)
                .WithMany(cu => cu.Claims)
                .HasForeignKey(c => c.CustomerId)
                .WillCascadeOnDelete(false); 

            // Claims → Policies
            modelBuilder.Entity<Claim>()
                .HasRequired(c => c.Policy)
                .WithMany(p => p.Claims)
                .HasForeignKey(c => c.PolicyId)
                .WillCascadeOnDelete(false); 

            // ClaimApprovals → Claims
            modelBuilder.Entity<ClaimApproval>()
                .HasRequired(ca => ca.Claim)
                .WithMany(c => c.ClaimApprovals)
                .HasForeignKey(ca => ca.ClaimId)
                .WillCascadeOnDelete(true);  

            // ClaimDocuments → Claims
            modelBuilder.Entity<ClaimDocument>()
                .HasRequired(cd => cd.Claim)
                .WithMany(c => c.ClaimDocuments)
                .HasForeignKey(cd => cd.ClaimId)
                .WillCascadeOnDelete(true);  
        }


    }
}
