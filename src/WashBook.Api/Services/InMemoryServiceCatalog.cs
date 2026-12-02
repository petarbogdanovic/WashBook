using WashBook.Api.Models;

namespace WashBook.Api.Services;

public class InMemoryServiceCatalog : IServiceCatalog
{
    private readonly object _sync = new();
    private readonly List<Service> services = new List<Service>
    {
        new Service { Id = 1, Name = "Car Wash", Price = 1000.00m, DurationMinutes = 30 },
        new Service { Id = 2, Name = "Interior Cleaning", Price = 750.00m, DurationMinutes = 60 },
        new Service { Id = 3, Name = "Waxing", Price = 2000.00m, DurationMinutes = 45 },
    };

    public Service Add(Service service)
    {
        lock (_sync)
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

            return newService;
        }
    }

    public IReadOnlyList<Service> GetAll()
    {
        lock (_sync)
        {
            return services.ToList();
        }
    }


    public Service? GetById(int id)
    {
        lock (_sync)
        {
            var service = services.FirstOrDefault(s => s.Id == id);
            return service;
        }
    }
}