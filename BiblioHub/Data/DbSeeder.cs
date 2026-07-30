using BiblioHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BiblioHub.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in Roles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            const string adminEmail = "admin@bibliohub.local";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Library Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, Roles.Admin);
                }
            }

            if (!await context.Books.AnyAsync())
            {
                var books = new List<Book>
                {
                    new Book
                    {
                        Title = "The Pragmatic Programmer",
                        Author = "David Thomas & Andrew Hunt",
                        ISBN = "9780135957059",
                        Genre = "Technology",
                        Publisher = "Addison-Wesley",
                        PublishedYear = 2019,
                        TotalCopies = 4,
                        AvailableCopies = 4,
                        Description = "A guide to becoming a more effective and pragmatic software developer."
                    },
                    new Book
                    {
                        Title = "Clean Code",
                        Author = "Robert C. Martin",
                        ISBN = "9780132350884",
                        Genre = "Technology",
                        Publisher = "Prentice Hall",
                        PublishedYear = 2008,
                        TotalCopies = 3,
                        AvailableCopies = 3,
                        Description = "A handbook of agile software craftsmanship."
                    },
                    new Book
                    {
                        Title = "1984",
                        Author = "George Orwell",
                        ISBN = "9780451524935",
                        Genre = "Fiction",
                        Publisher = "Signet Classic",
                        PublishedYear = 1949,
                        TotalCopies = 5,
                        AvailableCopies = 5,
                        Description = "A dystopian social science fiction novel."
                    },
                    new Book
                    {
                        Title = "Sapiens: A Brief History of Humankind",
                        Author = "Yuval Noah Harari",
                        ISBN = "9780062316097",
                        Genre = "Non-Fiction",
                        Publisher = "Harper",
                        PublishedYear = 2015,
                        TotalCopies = 3,
                        AvailableCopies = 3,
                        Description = "An exploration of the history and impact of Homo sapiens."
                    },
                    new Book
                    {
                        Title = "The Hobbit",
                        Author = "J.R.R. Tolkien",
                        ISBN = "9780547928227",
                        Genre = "Fantasy",
                        Publisher = "Houghton Mifflin",
                        PublishedYear = 1937,
                        TotalCopies = 4,
                        AvailableCopies = 4,
                        Description = "A fantasy novel about the adventures of Bilbo Baggins."
                    },
                    new Book
                    {
                        Title = "A Brief History of Time",
                        Author = "Stephen Hawking",
                        ISBN = "9780553380163",
                        Genre = "Science",
                        Publisher = "Bantam",
                        PublishedYear = 1988,
                        TotalCopies = 2,
                        AvailableCopies = 2,
                        Description = "A landmark exploration of cosmology for the general reader."
                    }
                };

                context.Books.AddRange(books);
                await context.SaveChangesAsync();
            }
        }
    }
}
