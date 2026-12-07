
namespace WashBook.Api.Models;

public class WorkerCarWash
{
    public int WorkerId { get; set; }
    public int CarWashId { get; set; }
    public required Shift Shift { get; set; }
    public Worker Worker { get; set; } = null!;
    public CarWash CarWash { get; set; } = null!;
}
