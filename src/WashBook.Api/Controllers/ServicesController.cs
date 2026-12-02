using Microsoft.AspNetCore.Mvc;
using WashBook.Api.Models;
using WashBook.Api.Services;

namespace WashBook.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController(IServiceCatalog catalog) : ControllerBase
{

    [HttpGet(Name = "GetServices")]
    public IEnumerable<Service> Get()
    {
        return catalog.GetAll();
    }

    [HttpGet("{id:int}", Name = "GetServiceById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Service> GetById(int id)
    {
        Service? service = catalog.GetById(id);
        return service == null ? NotFound() : Ok(service);
    }

    [HttpPost(Name = "CreateService")]
    public ActionResult<Service> CreateService(Service service)
    {
        Service newService = catalog.Add(service);

        return CreatedAtAction(nameof(GetById), new {id = newService.Id}, newService);
    }

}
