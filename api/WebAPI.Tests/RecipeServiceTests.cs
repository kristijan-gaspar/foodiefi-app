using Microsoft.EntityFrameworkCore;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Tests
{
    public class RecipeServiceTests
    {
        private FoodieFiDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<FoodieFiDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // svaki put nova baza
                .Options;

            return new FoodieFiDbContext(options);
        }

        [Fact]
        public async Task CreateRecipeAsync_CreatesRecipeSuccessfully() // Test for creating a recipe
        {


            using var context = GetInMemoryDbContext(); // using statement for context to ensure disposal 

            var user = new User
            {
                Id = 1,
                Username = "TestUser",
                Email = "test@example.com",
                Name = "Test Ime",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123",
            };
            context.Users.Add(user);
            context.SaveChanges();

            var dto = new CreateRecipeDto
            {
                Title = "Nova Pizza",
                Instructions = "Ispeci i serviraj",
                CategoryIds = new List<int>(),
                Ingredients = new List<RecipeIngredientDto>
        {
            new RecipeIngredientDto
            {
                Name = "Sir",
                Unit = "g",
                Quantity = 200,
                Serving = 1,
                CaloriesPerServing = 300
            }
        }
            };

            var service = new RecipeService(context);
            var result = await service.CreateRecipeAsync(1, dto);

            Assert.Equal("Nova Pizza", result.Title);
            Assert.Single(context.Recipes.ToList());
            Assert.Single(context.Ingredients.ToList());
            Assert.Single(context.RecipeIngredients.ToList());
        }

        [Fact]
        public async Task UpdateRecipeAsync_ReplacesIngredientsCorrectly() // Test for updating a recipe's ingredients
        {
            using var context = GetInMemoryDbContext(); // using statement for context to ensure disposal

            var user = new User
            {
                Id = 1,
                Username = "ana",
                Email = "ana@example.com",
                Name = "Ana",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123"
            };

            var oldIngredient = new Ingredient
            {
                Id = 1,
                Name = "Sir",
                Unit = "g",
                Serving = 1,
                CaloriesPerServing = 300
            };

            var recipe = new Recipe
            {
                Id = 1,
                Title = "Pizza",
                Instructions = "Stavi sir",
                UserId = 1,
                User = user,
                RecipeIngredients = new List<RecipeIngredient> 
                     {
                            new RecipeIngredient
                            {
                                Ingredient = oldIngredient,
                                Quantity = 100
                            }
                        },
                Categories = new List<Category>()
            };

            context.Users.Add(user);
            context.Ingredients.Add(oldIngredient);
            context.Recipes.Add(recipe);
            context.SaveChanges();

            var dto = new UpdateRecipeDto
            {
                Ingredients = new List<RecipeIngredientDto>
                {
                    new RecipeIngredientDto
                        {
                            Name = "Šunka",
                            Unit = "g",
                            Quantity = 150,
                            Serving = 1,
                            CaloriesPerServing = 250
                        }
                }
            };

            var service = new RecipeService(context);
            var result = await service.UpdateRecipeAsync(1, dto);

            var updatedRecipe = context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .First();

            Assert.True(result);
            Assert.Single(updatedRecipe.RecipeIngredients);
            Assert.Equal("Šunka", updatedRecipe.RecipeIngredients.First().Ingredient.Name);
            Assert.Equal(150, updatedRecipe.RecipeIngredients.First().Quantity);
        }


        [Fact]
        public async Task GetMyRecipesAsync_ReturnsUserRecipes() // Test for retrieving user's recipes
        {
            using var context = GetInMemoryDbContext();

            var user = new User
            {
                Id = 1,
                Username = "TestUser",
                Email = "test@example.com",
                Name = "Test Ime",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123",
            };
            context.Users.Add(user);
            context.SaveChanges();

            var recipe = new Recipe
            {
                Id = 1,
                Title = "Test Recept",
                UserId = 1,
                User = user,
                CreatedAt = DateTime.Now
            };
            context.Recipes.Add(recipe);
            context.SaveChanges();

            var service = new RecipeService(context);
            var result = await service.GetMyRecipesAsync(user.Id);

            Assert.Single(result);
            Assert.Equal("Test Recept", result.First().Title);
        }


        [Fact]
        public async Task LikeRecipeAsync_AddsLikeSuccessfully() // Test for liking a recipe
        {
            using var context = GetInMemoryDbContext();

            var user = new User
            {
                Id = 1,
                Username = "TestUser",
                Email = "test@example.com",
                Name = "Test Ime",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123",
            };
            var recipe = new Recipe { Id = 1, Title = "Pizza", UserId = 1 };

            context.Users.Add(user);
            context.Recipes.Add(recipe);
            context.SaveChanges();

            var service = new RecipeService(context);
            var result = await service.LikeRecipeAsync(1, 1);

            Assert.Equal(1, result); // 1 like dodan
            Assert.Single(context.Likes.ToList());
        }


        [Fact]
        public async Task RateRecipeAsync_AddsNewRating() // Test for rating a recipe
        {
            using var context = GetInMemoryDbContext();

            var user = new User
            {
                Id = 1,
                Username = "TestUser",
                Email = "test@example.com",
                Name = "Test Ime",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123",
            };

            var recipe = new Recipe
            {
                Id = 1,
                Title = "Salata",
                UserId = 1,
            };

            context.Users.Add(user);
            context.Recipes.Add(recipe);
            context.SaveChanges();

            var service = new RecipeService(context);
            var dto = new RatingDto { Score = 4 };

            var result = await service.RateRecipeAsync(1, 1, dto);

            Assert.True(result);
            Assert.Single(context.Ratings.ToList());
            Assert.Equal(4, context.Ratings.First().Score);
            Assert.Equal(4, context.Recipes.First().AverageRating);
        }

    }
}
