using eTickes.Models;

namespace eCommerce.Data.Services
{
    public interface IMoviesService
    {
        Task<IEnumerable<Movie>> GetAll();
        Movie GetById(int movieid);
        void Add(Movie movie);
        void Update(int id, Movie movie);
        void Delete(int id);
    }
}
