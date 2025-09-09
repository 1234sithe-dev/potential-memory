using InvoiceMVC.Models;
using InvoiceMVC.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvoiceMVC.Services
{
    public class ApplicationDBContext :DbContext 
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Invoice> Invoices { get; set; } = null!;
        //public object Invoice { get; internal set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            // Additional configuration if needed
        }
    }
}
