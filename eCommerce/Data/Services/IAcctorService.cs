using eTickes.Models;

namespace eCommerce.Data.Services
{
    public interface IAcctorService
    {
        Task<IEnumerable<Actor>> GetAll();
        Actor GetById(int actorId);
        void Add (Actor actor);
        void Update (int id,  Actor actor);
        void Delete (int id);
    }
}
