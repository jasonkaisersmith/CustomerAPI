using System.Threading.Tasks;

namespace CustomerAPI.Models.Repositories
{
    public interface IRepositoryCreateDelete<T>
    {
        Task<bool> Create(T entity);
        Task<bool> Delete(Guid id);
    }
}