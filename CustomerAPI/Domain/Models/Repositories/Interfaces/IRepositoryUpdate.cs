using System.Threading.Tasks;

namespace CustomerAPI.Models.Repositories
{
    public interface IRepositoryUpdate<T>
    {
        Task<bool> Update(T entity);
    }
}