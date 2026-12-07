namespace WashBook.Api.Models;

public class Worker
{
    public int Id {get; set;}
    public required string FirstName {get; set;}
    public required string LastName {get; set;}
    public required DateOnly Birthday { get; set; }
    public required string PhoneNumber {get; set;}
    public required string Address {get; set;}
    public bool IsManager { get; set; }
    
}