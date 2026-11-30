using Microsoft.AspNetCore.Mvc;
using WashBook.Api.Models;

namespace WashBook.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private static readonly List<Service> services = new List<Service>
    {
        new Service { Id = 1, Name = "Car Wash", Price = 1000.00m, DurationMinutes = 30 },
        new Service { Id = 2, Name = "Interior Cleaning", Price = 750.00m, DurationMinutes = 60 },
        new Service { Id = 3, Name = "Waxing", Price = 2000.00m, DurationMinutes = 45 },
    };

    [HttpGet(Name = "GetServices")]
    public IEnumerable<Service> Get()
    {
        return services;
    }

    [HttpGet("{id:int}", Name = "GetServiceById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Service> GetById(int id)
    {
        var service = services.FirstOrDefault(s => s.Id == id);
        return service == null ? NotFound() : Ok(service);
        
    }

    [HttpPost(Name = "CreateService")]
    public ActionResult<Service> CreateService(Service service)
    {
        int maxId = services.Select(i => i.Id).DefaultIfEmpty(0).Max() + 1;
        service.Id = maxId;
        services.Add(service);
        return CreatedAtAction(nameof(GetById), new {id = service.Id}, service);
    }

}
