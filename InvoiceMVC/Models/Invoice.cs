using System.ComponentModel.DataAnnotations.Schema;
using System;
using Microsoft.EntityFrameworkCore;


namespace InvoiceMVC.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public string Number { get; set; } = "";
        public string Status { get; set; } = ""; // Paid / Pending
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string ClientName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
       
       

        // Calculated property, not stored in DB
        [NotMapped]
        public decimal Amount => Quantity * UnitPrice;

        public string Service { get; set; } = "";
        [Precision(16,2)]
        public string Email { get; internal set; }
        public string Phone { get; set; }
        public string Address { get; set; }

    }
}