using System.ComponentModel.DataAnnotations;

namespace WashBook.Api.Models;

public class Service
{
    public int Id { get; set; }
    [Required]
    public required string Name { get; set; }
    [Range(typeof(decimal),"500.00","4999.99")]
    public decimal Price { get; set; }
    [Range(30,300)]
    public int DurationMinutes { get; set; }
}