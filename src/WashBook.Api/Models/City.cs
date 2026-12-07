using System.ComponentModel.DataAnnotations;

namespace WashBook.Api.Models;

public class City
{
    public int Id {get; set;}
    public required string Name {get; set;}
}