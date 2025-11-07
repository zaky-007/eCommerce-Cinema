using eTickes.Data;
using eTickes.Models;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Data.Services
{
    public class ActorsService : IAcctorService
    {
        private readonly AppDBContext dbContext;
        public ActorsService(AppDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Add(Actor actor)
        {
            dbContext.actors.Add(actor);
            dbContext.SaveChanges();
        }
        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Actor>> GetAll()
        {
            return await dbContext.actors.ToListAsync();
        }

        public Actor GetById(int actorId)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Actor actor)
        {
            throw new NotImplementedException();
        }

        
    }
}
