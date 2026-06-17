using Microsoft.AspNetCore.Identity;
using MVC.Models;

namespace MVC.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roleNames = { "Admin", "User" };
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminUser = await userManager.FindByEmailAsync("admin@library.com");
            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = "admin@library.com",
                    Email = "admin@library.com",
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };

                var createPowerUser = await userManager.CreateAsync(user, "Admin123!");
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
            else
            {
                // Force reset password to ensure it works
                var token = await userManager.GeneratePasswordResetTokenAsync(adminUser);
                await userManager.ResetPasswordAsync(adminUser, token, "Admin123!");
                
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        public static async Task SeedDataAsync(ApplicationDbContext context)
        {
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Programming", Description = "Software development and coding" },
                    new Category { Name = "Science Fiction", Description = "Sci-Fi and futuristic concepts" },
                    new Category { Name = "History", Description = "Historical events and biographies" },
                    new Category { Name = "Fantasy", Description = "Magic and mythical worlds" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            var programmingId = context.Categories.FirstOrDefault(c => c.Name == "Programming")?.Id ?? 1;
            var sciFiId = context.Categories.FirstOrDefault(c => c.Name == "Science Fiction")?.Id ?? 2;
            var historyId = context.Categories.FirstOrDefault(c => c.Name == "History")?.Id ?? 3;
            var fantasyId = context.Categories.FirstOrDefault(c => c.Name == "Fantasy")?.Id ?? 4;

            var booksToSeed = new List<Book>
            {
                new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", PublishedDate = new DateTime(2008, 8, 1), Quantity = 5, CategoryId = programmingId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg", Price = 39.99m },
                new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "9780201616224", PublishedDate = new DateTime(1999, 10, 20), Quantity = 3, CategoryId = programmingId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780201616224-L.jpg", Price = 45.50m },
                new Book { Title = "Design Patterns", Author = "Erich Gamma", ISBN = "9780201633610", PublishedDate = new DateTime(1994, 10, 31), Quantity = 4, CategoryId = programmingId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780201633610-L.jpg", Price = 54.99m },
                new Book { Title = "Head First Design Patterns", Author = "Eric Freeman", ISBN = "9780596007126", PublishedDate = new DateTime(2004, 10, 1), Quantity = 6, CategoryId = programmingId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780596007126-L.jpg", Price = 29.99m },
                new Book { Title = "Dune", Author = "Frank Herbert", ISBN = "9780441172719", PublishedDate = new DateTime(1965, 8, 1), Quantity = 4, CategoryId = sciFiId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780441172719-L.jpg", Price = 19.99m },
                new Book { Title = "Foundation", Author = "Isaac Asimov", ISBN = "9780553293357", PublishedDate = new DateTime(1951, 5, 1), Quantity = 5, CategoryId = sciFiId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780553293357-L.jpg", Price = 14.99m },
                new Book { Title = "Neuromancer", Author = "William Gibson", ISBN = "9780441569595", PublishedDate = new DateTime(1984, 7, 1), Quantity = 3, CategoryId = sciFiId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780441569595-L.jpg", Price = 16.50m },
                new Book { Title = "Sapiens", Author = "Yuval Noah Harari", ISBN = "9780062316097", PublishedDate = new DateTime(2015, 2, 10), Quantity = 7, CategoryId = historyId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780062316097-L.jpg", Price = 24.99m },
                new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien", ISBN = "9780547928227", PublishedDate = new DateTime(1937, 9, 21), Quantity = 10, CategoryId = fantasyId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780547928227-L.jpg", Price = 12.99m },
                new Book { Title = "Harry Potter and the Sorcerer's Stone", Author = "J.K. Rowling", ISBN = "9780590353427", PublishedDate = new DateTime(1998, 9, 1), Quantity = 12, CategoryId = fantasyId, ImageUrl = "https://covers.openlibrary.org/b/isbn/9780590353427-L.jpg", Price = 10.99m }
            };

            foreach (var seedBook in booksToSeed)
            {
                var existingBook = context.Books.FirstOrDefault(b => b.ISBN == seedBook.ISBN);
                if (existingBook == null)
                {
                    context.Books.Add(seedBook);
                }
                else
                {
                    // Update image or price if it exists but missing data
                    bool needsUpdate = false;
                    if (string.IsNullOrEmpty(existingBook.ImageUrl) || existingBook.ImageUrl != seedBook.ImageUrl)
                    {
                        existingBook.ImageUrl = seedBook.ImageUrl;
                        needsUpdate = true;
                    }
                    if (existingBook.Price == 0)
                    {
                        existingBook.Price = seedBook.Price;
                        needsUpdate = true;
                    }
                    if (needsUpdate)
                    {
                        context.Books.Update(existingBook);
                    }
                }
            }
            await context.SaveChangesAsync();
        }
    }
}
