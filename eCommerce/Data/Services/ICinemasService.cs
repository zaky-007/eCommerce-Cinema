using eTickes.Models;

namespace eCommerce.Data.Services
{
    public interface ICinemasService
    {
        Task<IEnumerable<Cinema>> GetAll();
        Cinema GetById(int cinemaid);
        void Add(Cinema cinema);
        void Update(int id, Cinema cinema);
        void Delete(int id);
    }
}
