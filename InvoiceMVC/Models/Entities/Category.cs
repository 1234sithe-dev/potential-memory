using System.ComponentModel.DataAnnotations;

namespace InvoiceMVC.Models.Entities
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
