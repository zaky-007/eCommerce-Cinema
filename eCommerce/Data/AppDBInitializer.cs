using eTickes.Data;
using eTickes.Models;
using Microsoft.Extensions.DependencyInjection;
using Movies_eTeckits.Data.Enums;
using WebApplication3.Models;

namespace eCommerce.Data
{
    public class AppDBInitializer
    {
        public static void Seed(IApplicationBuilder applicationBuilder)
        {

            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<AppDBContext>();
                context.Database.EnsureCreated();

                // Cinemas
                if (!context.cinemas.Any())
                {
                    context.cinemas.AddRange(new List<Cinema>()
        {
            new Cinema()
            {
                Name = "IMAX Cinema",
                Logo = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTFhheMVLqu96dPvzwH7fPJkT7U_TevBdIafg&s",
                Description = "A world-class IMAX cinema experience."
            },
            new Cinema()
            {
                Name = "Sea Cinema Arabella",
                Logo = "https://media0070.elcinema.com/uploads/_320x_772384a9e4a3fbbd5b5012b74b357c958c9db0397d454169a8ecb78f376cc986.jpg",
                Description = "Sea Cinema"
            },
            new Cinema()
            {
                Name = "Cineworld",
                Logo = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRX8lGatD-4uzrBY865KhTC4Zdw36bY1LuSPA&s",
                Description = "Popular cinema chain with latest movies."
            }
        });
                    context.SaveChanges();
                }

                // Producers
                if (!context.producers.Any())
                {
                    context.producers.AddRange(new List<Producer>()
        {
            new Producer()
            {
                Name = "Steven Spielberg",
                Pictutre = "https://resizing.flixster.com/zejwuVUbHnm2tZHKNUzZfjlBPxE=/fit-in/352x330/v2/https://resizing.flixster.com/-XZAfHZM39UwaGJIFWKAE8fS0ak=/v3/t/assets/1672_v9_bc.jpg",
                Bio = "Legendary Hollywood director and producer.",
                BornDate = new DateTime(1946, 12, 18)
            },
            new Producer()
            {
                Name = "Christopher Nolan",
                Pictutre = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/95/Christopher_Nolan_Cannes_2018.jpg/640px-Christopher_Nolan_Cannes_2018.jpg",
                Bio = "Director and producer known for mind-bending films.",
                BornDate = new DateTime(1970, 7, 30)
            },
            new Producer()
            {
                Name = "Quentin Tarantino",
                Pictutre = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ9XK3hTuKNDnxcrZXcqhK2Rdj5tZWOSnr32w&s",
                Bio = "Acclaimed director known for Pulp Fiction, Django.",
                BornDate = new DateTime(1963, 3, 27)
            }
        });
                    context.SaveChanges();
                }

                // Actors
                if (!context.actors.Any())
                {
                    context.actors.AddRange(new List<Actor>()
        {
            new Actor()
            {
                Name = "Leonardo DiCaprio",
                Pictutre = "https://cdn.britannica.com/65/227665-050-D74A477E/American-actor-Leonardo-DiCaprio-2016.jpg",
                Bio = "Oscar-winning actor known for Titanic, Inception.",
                BornDate = new DateTime(1974, 11, 11)
            },
            new Actor()
            {
                Name = "Tom Hanks",
                Pictutre = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQSbHEKNWZpffEacnHDeuysiqLk6qAhoDxNtA&s",
                Bio = "Actor known for Forrest Gump, Cast Away.",
                BornDate = new DateTime(1956, 7, 9)
            },
            new Actor()
            {
                Name = "Scarlett Johansson",
                Pictutre = "https://m.media-amazon.com/images/M/MV5BMTM3OTUwMDYwNl5BMl5BanBnXkFtZTcwNTUyNzc3Nw@@._V1_.jpg",
                Bio = "Famous actress known for Black Widow, Lucy.",
                BornDate = new DateTime(1984, 11, 22)
            }
        });
                    context.SaveChanges();
                }

                // Movies
                if (!context.movies.Any())
                {
                    context.movies.AddRange(new List<Movie>()
        {
            new Movie()
            {
                Name = "Inception",
                Logo = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSmkq35zEZtIgZWAHKWdGD_IRMUx-c9EOgrcQ&s",
                Description = "A thief who enters the dreams of others.",
                Price = 12.99,
                StartDate = DateTime.Now.AddDays(-10),
                EndDate = DateTime.Now.AddDays(20),
                Category = Category.SciFi,
                CinemaId = 1, // IMAX Cinema
                ProducerId = 2 // Christopher Nolan
            },
            new Movie()
            {
                Name = "Saving Private Ryan",
                Logo = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQfmO0jCNmsmQa83Jvs9CjKighnY7N6Ps0e_w&s",
                Description = "WWII story of a mission to save a soldier.",
                Price = 10.99,
                StartDate = DateTime.Now.AddDays(-15),
                EndDate = DateTime.Now.AddDays(10),
                Category = Category.War,
                CinemaId = 2, // Sea Cinema
                ProducerId = 1 // Steven Spielberg
            },
            new Movie()
            {
                Name = "Pulp Fiction",
                Logo = "https://upload.wikimedia.org/wikipedia/en/3/3b/Pulp_Fiction_%281994%29_poster.jpg",
                Description = "Crime thriller by Quentin Tarantino.",
                Price = 9.99,
                StartDate = DateTime.Now.AddDays(-5),
                EndDate = DateTime.Now.AddDays(25),
                Category = Category.Thriller,
                CinemaId = 3, // Cineworld
                ProducerId = 3 // Quentin Tarantino
            }
        });
                    context.SaveChanges();
                }

                // Actor_Movie (Relationships)
                if (!context.actor_Movies.Any())
                {
                    context.actor_Movies.AddRange(new List<Actor_Movie>()
        {
            new Actor_Movie()
            {
                ActorId = 1, // Leonardo DiCaprio
                MovieId = 1  // Inception
            },
            new Actor_Movie()
            {
                ActorId = 2, // Tom Hanks
                MovieId = 2  // Saving Private Ryan
            },
            new Actor_Movie()
            {
                ActorId = 3, // Scarlett Johansson
                MovieId = 3  // Pulp Fiction
            }
        });
                    context.SaveChanges();
                }
            }

        }
    }
}
