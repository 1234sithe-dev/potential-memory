using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace InvoiceMVC.Models
{
    public class InvoiceDto
    {
        [Required]
        public string Number { get; set; } = "";
        [Required]
        public string Status { get; set; } = ""; // Paid or Pending
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }

        // service details
        [Required] 
        public string Service { get; set; } = "";
        [Required,Display(Name =nameof(UnitPrice))]
        public decimal UnitPrice { get; set; }
        [Required]
        public int Quantity { get; set; }
        // client details
        [Required, Display(Name = "Client Name")]
        public string ClientName { get; set; } = "";
        [Required,EmailAddress]
        public string Email { get; set; } = "";
        [Required,Phone]
        public string Phone { get; set; } = "";
        [Required]
        public string? Address { get; set; } 
        //[Required]
        public string? CustomerName { get; set; } = "";
        //[Required]
        public object? Amount { get; set; }
        public DateTime? Date { get; set; }
    }
}
