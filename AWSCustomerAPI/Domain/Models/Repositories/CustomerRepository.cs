using System.Collections.Concurrent;

namespace AWSCustomerAPI.Models.Repositories
{
    /// <summary>
    /// In-memory implementation of ICustomerRepository.
    /// Replaces the original DynamoDB-backed repository.
    /// Data is stored in a thread-safe ConcurrentDictionary and lives
    /// only for the lifetime of the process.
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private static readonly ConcurrentDictionary<Guid, Customer> _store = new();

        public Task<bool> Create(Customer entity)
        {
            _store[new Guid(entity.Id)] = entity;
            return Task.FromResult(true);
        }

        public Task<bool> Delete(Guid id)
        {
            var removed = _store.TryRemove(id, out _);
            return Task.FromResult(removed);
        }

        public Task<Customer?> GetById(Guid id)
        {
            _store.TryGetValue(id, out var customer);
            return Task.FromResult(customer);
        }

        public Task<bool> Update(Customer entity)
        {
            return Create(entity);
        }
    }
}
