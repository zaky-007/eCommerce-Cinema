using eTickes.Data;
using eTickes.Models;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Data.Services
{
    public class MoviesService : IMoviesService
    {

        private readonly AppDBContext dbContext;

        public MoviesService(AppDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Add(Movie movie)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Movie>> GetAll()
        {
            var allMovies = await dbContext.movies
            .Include(m => m.producer)  // Load producer
            .Include(m => m.cinema)    // Load cinema
            .Include(m => m.actor_Movies) // Load actor-movie relationships
            .ThenInclude(am => am.actor) // Load actors in the relation
            .ToListAsync();

            return allMovies;
        }

        public Movie GetById(int movieid)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Movie movie)
        {
            throw new NotImplementedException();
        }
    }
}
