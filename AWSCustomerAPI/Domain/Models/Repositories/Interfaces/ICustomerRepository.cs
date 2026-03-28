using CustomerAPI.Domain.Models.Repositories.Interfaces;
using CustomerAPI.Models.Repositories;

namespace CustomerAPI.Models.Repositories
{
    public interface ICustomerRepository :
        IRepositoryCreateDelete<Customer>,
        IRepositoryUpdate<Customer>,
        IRepositoryGetById<Customer>
    {

    }
}
