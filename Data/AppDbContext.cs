using Microsoft.EntityFrameworkCore;
using TeamApi.Models;
using System;

namespace TeamApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TeamMember> TeamMembers { get; set; } = null!;
        public DbSet<Hobby> Hobbies { get; set; } = null!;
        public DbSet<Breakfast> Breakfasts { get; set; } = null!;
        public DbSet<Book> Books { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TeamMember>().HasData(
                new TeamMember {
                    TeamMemberId = 1,
                    FullName = "Alice Example",
                    Birthdate = new DateTime(2001, 6, 15),
                    CollegeProgram = "Computer Science",
                    YearInProgram = "Senior",
                    Email = "alice@example.edu"
                },
                new TeamMember {
                    TeamMemberId = 2,
                    FullName = "Bob Student",
                    Birthdate = new DateTime(2003, 2, 20),
                    CollegeProgram = "Information Systems",
                    YearInProgram = "Junior",
                    Email = "bob@example.edu"
                }
            );

            modelBuilder.Entity<Hobby>().HasData(
                new Hobby { HobbyId = 1, Name = "Hiking", Category = "Outdoor", YearsPracticed = 5, SkillLevel = "Intermediate", TypicalLocation = "Trails" },
                new Hobby { HobbyId = 2, Name = "Photography", Category = "Creative", YearsPracticed = 3, SkillLevel = "Beginner", TypicalLocation = "City" }
            );

            modelBuilder.Entity<Breakfast>().HasData(
                new Breakfast { BreakfastId = 1, Dish = "Pancakes", IsVegan = false, Calories = 520, Cuisine = "American", TypicalDrink = "Coffee" },
                new Breakfast { BreakfastId = 2, Dish = "Avocado Toast", IsVegan = true, Calories = 320, Cuisine = "American", TypicalDrink = "Tea" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "1984", Author = "George Orwell", Pages = 328, Genre = "Dystopian", PublicationYear = 1949 },
                new Book { BookId = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien", Pages = 310, Genre = "Fantasy", PublicationYear = 1937 }
            );
        }
    }
}
