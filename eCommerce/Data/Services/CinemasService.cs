using eTickes.Data;
using eTickes.Models;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Data.Services
{
    public class CinemasService : ICinemasService
    {
        private readonly AppDBContext dbContext;

        public CinemasService(AppDBContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void Add(Cinema cinema)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Cinema>> GetAll()
        {
            return await dbContext.cinemas.ToListAsync();
        }

        public Cinema GetById(int cinemaid)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Cinema cinema)
        {
            throw new NotImplementedException();
        }
    }
}
