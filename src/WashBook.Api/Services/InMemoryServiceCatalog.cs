using WashBook.Api.Models;

namespace WashBook.Api.Services;

public class InMemoryServiceCatalog : IServiceCatalog
{
    private readonly List<Service> services = new List<Service>
    {
        new Service { Id = 1, Name = "Car Wash", Price = 1000.00m, DurationMinutes = 30 },
        new Service { Id = 2, Name = "Interior Cleaning", Price = 750.00m, DurationMinutes = 60 },
        new Service { Id = 3, Name = "Waxing", Price = 2000.00m, DurationMinutes = 45 },
    };

    public int Add(Service service)
    {
        int nextId = services.Select(s => s.Id).DefaultIfEmpty(0).Max() + 1;
        Service newService = new Service()
        {
            Id = nextId,
            Name = service.Name,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price
        };
        services.Add(newService);

        return newService.Id;
    }

    public IReadOnlyList<Service> GetAll() => services.AsReadOnly();


    public Service? GetById(int id)
    {
        var service = services.FirstOrDefault(s => s.Id == id);
        return service;
    }
}