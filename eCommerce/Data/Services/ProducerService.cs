using eTickes.Data;
using eTickes.Models;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Data.Services
{
    public class ProducerService : IProducerService
    {
        private readonly AppDBContext dbContext;
        public ProducerService(AppDBContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void Add(Producer producer)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Producer>> GetAll()
        {
            return await dbContext.producers.ToListAsync();

        }

        public Producer GetById(int producerId)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Producer producer)
        {
            throw new NotImplementedException();
        }
    }
}
