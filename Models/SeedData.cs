using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Rating = "R",
                    Price = 7.99M
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Rating = "C",
                    Price = 8.99M
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Rating = "C",
                    Price = 9.99M
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Rating = "W",
                    Price = 3.99M
                }
                ,
                new Movie
                {
                    Title = "Cry no More",
                    ReleaseDate = DateTime.Parse("2000-9-15"),
                    Genre = "Action",
                    Rating = "A",
                    Price = 3.00M
                },
                new Movie
                {
                    Title = "Try It",
                    ReleaseDate = DateTime.Parse("2022-11-29"),
                    Genre = "Western",
                    Rating = "W",
                    Price = 1.99M
                },
                new Movie
                {
                    Title = "After One",
                    ReleaseDate = DateTime.Parse("1970-2-20"),
                    Genre = "Action",
                    Rating = "A",
                    Price = 5.09M
                },
                new Movie
                {
                    Title = "Kicking ",
                    ReleaseDate = DateTime.Parse("1988-4-17"),
                    Genre = "Action",
                    Rating = "A",
                    Price = 9.99M
                }
            );
            context.SaveChanges();
        }
    }
}