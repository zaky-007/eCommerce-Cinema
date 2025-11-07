using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebApplication3.Models;

namespace eTickes.Models
{
    public class Actor : Artest
    {
        [Key]
        public int ActorId { get; set; }

        public List<Actor_Movie> actor_Movies { get; set; }
    }
}
