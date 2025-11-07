using eTickes.Models;

namespace eCommerce.Data.Services
{
    public interface IProducerService
    {
        Task<IEnumerable<Producer>> GetAll();
        Producer GetById(int producerId);
        void Add(Producer producer);
        void Update(int id, Producer producer);
        void Delete(int id);
    }
}
