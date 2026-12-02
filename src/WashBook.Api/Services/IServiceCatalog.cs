using WashBook.Api.Models;

namespace WashBook.Api.Services;
public interface IServiceCatalog
{
    IReadOnlyList<Service> GetAll();
    Service? GetById(int id);
    Service Add(Service service);
}