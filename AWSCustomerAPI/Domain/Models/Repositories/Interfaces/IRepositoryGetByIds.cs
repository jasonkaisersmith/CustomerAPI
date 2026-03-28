using System.Collections.Generic;
using System.Threading.Tasks;

namespace CustomerAPI.Models.Repositories
{
    public interface IRepositoryGetByIds<T>
    {
        Task<IEnumerable<T>> GetByIds(IEnumerable<long> idList);
    }
}