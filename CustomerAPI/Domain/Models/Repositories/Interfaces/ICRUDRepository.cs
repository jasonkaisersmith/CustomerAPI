using CustomerAPI.Domain.Models.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerAPI.Models.Repositories
{
    public interface ICRUDRepository<T> :
        IRepositoryCreateDelete<T>,
        IRepositoryUpdate<T>,
        IRepositoryGetById<T>
    {
        Task<IEnumerable<T>> GetAll();

    }
}
