using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Context
{
    public class TransportionDbContext : DbContext
    {
        public TransportionDbContext(
            DbContextOptions<TransportionDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Personnel> Personnels { get; set; }

        // Location
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<PostalCode> PostalCodes { get; set; }

        // Customer
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerAddress> CustomerAddresses { get; set; }

        // Company
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyAddress> CompanyAddresses { get; set; }

        // Catalog
        public DbSet<ItemCategory> ItemCategories { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Service> Services { get; set; }

        // Pricing Parameters
        public DbSet<PricingParameter> PricingParameters { get; set; }
        public DbSet<AddressPricingParameter> AddressPricingParameters { get; set; }

        // Transport
        public DbSet<Transport> Transports { get; set; }
        public DbSet<TransportAddress> TransportAddresses { get; set; }
        public DbSet<TransportItem> TransportItems { get; set; }

        // Assignment and Cart
        public DbSet<TransportAssignment> TransportAssignments { get; set; }
        public DbSet<TransportCartItem> TransportCartItems { get; set; }

        // Price and Offer History
        public DbSet<PriceCalculation> PriceCalculations { get; set; }
        public DbSet<TransportOfferHistory> TransportOfferHistories { get; set; }
        // Authentication & Authorization

        public DbSet<PersonnelRole> PersonnelRoles { get; set; }

        public DbSet<Permission> Permissions { get; set; }

        public DbSet<RolePermission> RolePermissions { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<SeedHistory> SeedHistories { get; set; }
        // Offer Documents & Emails

        public DbSet<TransportOfferDocument> TransportOfferDocuments
        { get; set; }

        public DbSet<TransportOfferEmail> TransportOfferEmails
        { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(TransportionDbContext).Assembly
            );
        }
    }
}
