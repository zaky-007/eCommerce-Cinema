using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eTickes.Models
{
    public class Producer : Artest
    {
        [Key]
        public int ProducerId { get; set; }

        //Relationships
        public List<Movie> movies { get; set; }
    }
}
