
using Assignment2.Models;
using System.ComponentModel.DataAnnotations;

namespace Assignment2.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string CategoryName { get; set; } = "";

        public List<Product> Products { get; set; } = new();
    }
}
