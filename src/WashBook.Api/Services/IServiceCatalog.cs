using WashBook.Api.Models;

namespace WashBook.Api.Services;
public interface IServiceCatalog
{
    IReadOnlyList<Service> GetAll();
    Service? GetById(int id);
    int Add(Service service);
}