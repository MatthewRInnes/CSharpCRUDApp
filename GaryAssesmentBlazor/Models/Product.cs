using System;
using System.ComponentModel.DataAnnotations;

namespace GaryAssesmentBlazor.Models
{
    // This class represents one product in our system.
    // Each property below becomes a column in the database table.
    public class Product
    {
        // This is the unique ID for each product (primary key).
        public int Id { get; set; }

        // This is the product name. It is required and has a maximum length.
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        public string Name { get; set; }

        // This is an optional description to explain the product in more detail.
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        // This is the price of the product. It must be a positive value.
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999,999.99.")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        // This is the type or group the product belongs to, for example 'Food' or 'Electronics'.
        public string? Category { get; set; }

        // This is how many of this product we currently have in stock.
        [Display(Name = "Stock Quantity")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
        public int StockQuantity { get; set; }

        // This is the date when the product was first added to the system.
        [Display(Name = "Created Date")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

