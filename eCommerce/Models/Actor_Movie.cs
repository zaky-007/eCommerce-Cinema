using eTickes.Models;

namespace WebApplication3.Models
{
    public class Actor_Movie
    {
        public int ActorId { get; set; }
        public Actor actor { get; set; }

        public int MovieId { get; set; }
        public Movie movie { get; set; }
    }
}
