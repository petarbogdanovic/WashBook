using Microsoft.EntityFrameworkCore;
using WashBook.Api.Models;
using WashBook.Api.Persistence;

namespace WashBook.Api.Services;

public class EfServiceCatalog(AppDbContext db) : IServiceCatalog
{

    public Service Add(Service service)
    {
        Service newService = new Service
        {
            Name = service.Name,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes
        };

        db.Services.Add(newService);
        db.SaveChanges();

        return newService;

    }

    public IReadOnlyList<Service> GetAll()
    {
        return db.Services.AsNoTracking().ToList();
    }

    public Service? GetById(int id)
    {
        return db.Services.Find(id);
    }

}