using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;


namespace WebAPI.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly FoodieFiDbContext _context;

        public RecipeService(FoodieFiDbContext context)
        {
            _context = context;
        }

        // Osnovne operacije nad receptima
        public async Task<IEnumerable<RecipeDto>> GetAllRecipesAsync(int? userId = null, RecipeFilterParams? filter = null)
        {
            var query = _context.Recipes
                .Include(r => r.User)
                .Include(r => r.Categories)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Ratings)
                .Include(r => r.Comments)
                    .ThenInclude(c => c.User)
                .Include(r => r.Likes)
                .AsQueryable();

            if (filter != null)
            {
                // Filtriranje po kategoriji
                if (!string.IsNullOrEmpty(filter.Category))
                {
                    query = query.Where(r => r.Categories.Any(c => c.Name == filter.Category));
                }

                // Sortiranje
                if (filter.SortBy == "rating")
                {
                    query = query.OrderByDescending(r => r.AverageRating);
                }
                else if (filter.SortBy == "like")
                {
                    query = query.OrderByDescending(r => r.Likes.Count());
                }
                else
                {
                    query = query.OrderByDescending(r => r.Id); // Default sort by Id
                }

            }
            var recipes = await query.ToListAsync(); // Izvršavanje upita

            // Filtriranje po kalorijama
            if (filter?.MinCalories.HasValue == true || filter?.MaxCalories.HasValue == true)
            {
                recipes = recipes.Where(r =>
                {
                    var totalCalories = CalculateTotalCalories(r.RecipeIngredients.ToList());
                    return totalCalories >= (filter.MinCalories ?? 0) &&
                           totalCalories <= (filter.MaxCalories ?? double.MaxValue);

                }).ToList();

            }

            if (!recipes.Any())
            {
                return Enumerable.Empty<RecipeDto>();
            }
            return recipes.Select(r => MapToRecipeDto(r, userId));
        }

        public async Task<RecipeDto?> GetRecipeByIdAsync(int recipeId, int? userId)
        {
            var recipe = await _context.Recipes
                .Include(r => r.User)
                .Include(r => r.Categories)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Ratings)
                .Include(r => r.Comments)
                    .ThenInclude(c => c.User)
                 .Include(r => r.Likes)
                .FirstOrDefaultAsync(r => r.Id == recipeId) ?? throw new ArgumentException("Recipe not found");
            return MapToRecipeDto(recipe, userId);
        }

        public async Task<IEnumerable<RecipeDto>> GetRecipesByUserIdAsync(int userId)
        {
            var recipes = await _context.Recipes
                .Where(r => r.UserId == userId)
                .Include(r => r.User)
                .Include(r => r.Categories)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Ratings)
                .Include(r => r.Comments)
                    .ThenInclude(c => c.User)
                .Include(r => r.Likes)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            if (!recipes.Any())
            {
                return Enumerable.Empty<RecipeDto>();
            }
            return recipes.Select(r => MapToRecipeDto(r, userId));
        }

        public async Task<IEnumerable<RecipeDto>> GetMyRecipesAsync(int userId)
        {
            var recipes = await _context.Recipes
                .Where(r => r.UserId == userId)
                .Include(r => r.User)
                .Include(r => r.Categories)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Ratings)
                .Include(r => r.Comments)
                    .ThenInclude(c => c.User)
                .Include(r => r.Likes)
                .ToListAsync();

            if (!recipes.Any())
            {
                return Enumerable.Empty<RecipeDto>();
            }
            return recipes.Select(r => MapToRecipeDto(r, userId));
        }


        public async Task<RecipeDto> CreateRecipeAsync(int userId, CreateRecipeDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new ArgumentException("User not found");
            }
            var recipe = new Recipe
            {
                Title = dto.Title,
                Instructions = dto.Instructions,
                UserId = userId
            };

            // Dodavanje kategorija
            if (dto.CategoryIds != null && dto.CategoryIds.Any())
            {
                recipe.Categories = await GetCategoriesByIdsAsync(dto.CategoryIds);
            }

            // Dodavanje sastojaka
            if (dto.Ingredients != null && dto.Ingredients.Any())
            {
                foreach (var recipeIngredientDto in dto.Ingredients)
                {
                    var ingredient = await LoadOrCreateIngredientAsync(recipeIngredientDto);

                    var recipeIngredient = new RecipeIngredient
                    {
                        Ingredient = ingredient,
                        Quantity = recipeIngredientDto.Quantity,

                    };
                    recipe.RecipeIngredients.Add(recipeIngredient);
                }
            }
            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
            return MapToRecipeDto(recipe);
        }

        private async Task<List<Category>> GetCategoriesByIdsAsync(List<int> ids)
        {
            return await _context.Categories
                     .Where(c => ids.Contains(c.Id))
                     .ToListAsync();
        }

        private async Task<Ingredient> LoadOrCreateIngredientAsync(RecipeIngredientDto dto)
        {
            var existingIngredient = await GetIngredientAsync(dto);
            if (existingIngredient != null)
                return existingIngredient;

            var newIngredient = new Ingredient
            {
                Name = dto.Name,
                Unit = dto.Unit,
                Serving = dto.Serving,
                CaloriesPerServing = dto.CaloriesPerServing
            };

            _context.Ingredients.Add(newIngredient);
            await _context.SaveChangesAsync();

            return newIngredient;
        }

        public async Task<bool> UpdateRecipeAsync(int recipeId, UpdateRecipeDto dto)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Categories)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == recipeId);
            if (recipe == null)
            {
                return false;
            }

            // Ažuriranje naslova recepta
            if (dto.Title != null && recipe.Title != dto.Title)
            {
                recipe.Title = dto.Title;
            }

            // Ažuriranje uputstva
            if (dto.Instructions != null && recipe.Instructions != dto.Instructions)
            {
                recipe.Instructions = dto.Instructions;
            }

            // Ažuriranje kategorija
            if (dto.CategoryIds != null && dto.CategoryIds.Any())
            {
                var newCategories = dto.CategoryIds.OrderBy(id => id).ToList();
                var existingCategoryIds = recipe.Categories.Select(c => c.Id).OrderBy(id => id).ToList();

                if (!newCategories.SequenceEqual(existingCategoryIds))
                {
                    recipe.Categories.Clear();
                    recipe.Categories = await GetCategoriesByIdsAsync(dto.CategoryIds);
                }
            }

            // Ažuriranje sastojaka
            if (dto.Ingredients != null && dto.Ingredients.Any())
            {
                await UpdateRecipeIngredientsAsync(recipe, dto.Ingredients);
            }

            await _context.SaveChangesAsync();
            return true;

        }

        private async Task UpdateRecipeIngredientsAsync(Recipe recipe, List<RecipeIngredientDto> newDtos)
        {
            // Briši stare koji više nisu u DTO-u
            var toRemove = recipe.RecipeIngredients
                .Where(r => !newDtos.Any(dto => dto.Name.ToLower() == r.Ingredient.Name.ToLower().Trim()
                                              && dto.Unit.ToLower() == r.Ingredient.Unit.ToLower().Trim()
                                              && dto.Serving == r.Ingredient.Serving
                                              && dto.CaloriesPerServing == r.Ingredient.CaloriesPerServing))
                .ToList();

            toRemove.ForEach(r => r.Ingredient.RecipeIngredients.Remove(r));
            _context.RecipeIngredients.RemoveRange(toRemove);

            // Dodaj ili ažuriraj
            foreach (var dto in newDtos)
            {
                var ingredient = await LoadOrCreateIngredientAsync(dto);

                var existing = recipe.RecipeIngredients.FirstOrDefault(ri =>
                    ri.IngredientId == ingredient.Id);

                if (existing != null)
                {
                    if (existing.Quantity != dto.Quantity)
                    {
                        existing.Quantity = dto.Quantity;
                    }
                }
                else
                {
                    recipe.RecipeIngredients.Add(new RecipeIngredient
                    {
                        Ingredient = ingredient,
                        Quantity = dto.Quantity
                    });
                }
            }

        }

        private async Task<Ingredient?> GetIngredientAsync(RecipeIngredientDto dto)
        {
            return await _context.Ingredients.FirstOrDefaultAsync(i =>
                  i.Name.ToLower() == dto.Name.ToLower().Trim() &&
                  i.Unit.ToLower() == dto.Unit.ToLower().Trim() &&
                  i.Serving == dto.Serving &&
                  i.CaloriesPerServing == dto.CaloriesPerServing);
        }

        public async Task<bool> DeleteRecipeAsync(int recipeId)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Comments)
                .Include(r => r.Likes)
                .Include(r => r.Ratings)
                .Include(r => r.RecipeIngredients)
                .Include(r => r.Categories)
                .FirstOrDefaultAsync(r => r.Id == recipeId);

            if (recipe == null)
            {
                return false;
            }

            if (recipe.ImageUrl != null)
            {
                DeletePictureFromDisk(recipe.ImageUrl); // Ukloni sliku sa diska ako postoji
            }

            // Uklanjanje svih povezanih entiteta
            _context.Comments.RemoveRange(recipe.Comments);
            _context.Likes.RemoveRange(recipe.Likes);
            _context.Ratings.RemoveRange(recipe.Ratings);
            _context.RecipeIngredients.RemoveRange(recipe.RecipeIngredients);
            recipe.Categories.Clear();

            // Uklanjanje recepta
            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();
            return true;

        }


        // Recepti koje je korisnik lajkao ili od praćenih korisnika

        public async Task<IEnumerable<RecipeDto>> GetFollowedUsersRecipesAsync(int userId)
        {
            var followedUsersIds = await _context.Users
                .Include(u => u.Followeds)
                .Where(u => u.Id == userId)
                .SelectMany(u => u.Followeds.Select(f => f.Id))
                .ToListAsync();

            if (!followedUsersIds.Any())
            {
                return Enumerable.Empty<RecipeDto>();
            }
            var recipes = await _context.Recipes
                .Where(r => followedUsersIds.Contains(r.UserId)) // Filtriranje po ID-evima korisnika koje korisnik prati
                .Include(r => r.User)
                .Include(r => r.Categories)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Include(r => r.Ratings)
                .Include(r => r.Comments)
                    .ThenInclude(c => c.User)
                .Include(r => r.Likes)
                .ToListAsync();

            if (!recipes.Any())
            {
                return Enumerable.Empty<RecipeDto>();
            }
            return recipes.Select(r => MapToRecipeDto(r, userId));
        }

        public async Task<IEnumerable<RecipeDto>> GetLikedRecipesAsync(int userId)
        {
            var likedRecipes = await _context.Recipes
                    .Where(r => r.Likes.Any(l => l.UserId == userId))
                    .Include(r => r.User)
                    .Include(r => r.Categories)
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Ingredient)
                    .Include(r => r.Ratings)
                    .Include(r => r.Comments)
                        .ThenInclude(c => c.User)
                    .Include(r => r.Likes)
                    .ToListAsync();

            if (!likedRecipes.Any())
            {
                return Enumerable.Empty<RecipeDto>();
            }
            return likedRecipes.Select(r => MapToRecipeDto(r, userId));
        }


        // Interakcije korisnika

        public async Task<bool> AddCommentAsync(int recipeId, int userId, CommentCreateDto dto)
        {
            var recipe = await _context.Recipes.AnyAsync(r => r.Id == recipeId);
            if (!recipe)
            {
                return false; // Recept nije pronađen
            }
            var user = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!user)
            {
                return false;
            }

            var comment = new Comment
            {
                RecipeId = recipeId,
                UserId = userId,
                Text = dto.Text,
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> DeleteCommentAsync(int commentId, int userId)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.Id == commentId && c.UserId == userId);
            if (comment == null)
            {
                throw new ArgumentException("Comment not found or you do not have permission to delete it");
            }
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> LikeRecipeAsync(int recipeId, int userId)
        {
            var recipe = await _context.Recipes.AnyAsync(r => r.Id == recipeId);
            if (!recipe)
            {
                throw new ArgumentException("Recipe not found");
            }
            var user = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!user)
            {
                throw new ArgumentException("User not found");
            }
            // Provjeri da li je recept već lajkan
            var alreadyLiked = await _context.Likes
                .AnyAsync(l => l.RecipeId == recipeId && l.UserId == userId);

            var numberOfLikes = await _context.Likes.CountAsync(l => l.RecipeId == recipeId);

            if (alreadyLiked)
            {
                return numberOfLikes; // Recept je već lajkan
            }
            var like = new Like
            {
                RecipeId = recipeId,
                UserId = userId,
            };
            _context.Likes.Add(like);
            await _context.SaveChangesAsync();
            return numberOfLikes + 1;
        }

        public async Task<int> DislikeRecipeAsync(int recipeId, int userId)
        {
            var like = await _context.Likes
                .FirstOrDefaultAsync(l => l.RecipeId == recipeId && l.UserId == userId);

            var numberOfLikes = await _context.Likes.CountAsync(l => l.RecipeId == recipeId);

            if (like == null)
            {
                return numberOfLikes; // Recept nije lajkan od strane korisnika
            }
            _context.Likes.Remove(like);
            await _context.SaveChangesAsync();
            return numberOfLikes - 1;
        }

        public async Task<double> RateRecipeAsync(int recipeId, int userId, RatingDto dto)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Ratings)
                .FirstOrDefaultAsync(r => r.Id == recipeId);
            if (recipe == null)
            {
                throw new ArgumentException("Recipe not found");
            }
            var user = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!user)
            {
                throw new ArgumentException("User not found");
            }
            // Provjeri da li je korisnik već ocijenio recept
            var existingRating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.RecipeId == recipeId && r.UserId == userId);
            if (existingRating != null)
            {
                existingRating.Score = dto.Score; // Ažuriram ocjenu
            }
            else
            {
                var rating = new Rating
                {
                    RecipeId = recipeId,
                    UserId = userId,
                    Score = dto.Score,
                };
                _context.Ratings.Add(rating);
            }

            // Ažuriranje prosječne ocjene recepta
            recipe.AverageRating = recipe.Ratings.Any() ? recipe.Ratings.Average(r => r.Score) : 0;

            await _context.SaveChangesAsync();
            return recipe.AverageRating ?? 0;
        }


        // Pomoćne metode za UI
        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            return categories.Select(MapToCategoryDto).ToList() ?? new List<CategoryDto>();
        }

        public async Task<List<string>> GetAllIngredientsAsync()
        {
            var ingredients = await _context.Ingredients
                .Select(i => i.Name)
                .Distinct()
                .ToListAsync();
            return ingredients ?? new List<string>();
        }

        // Upload i uklanjanje slika profila recepta
        public async Task<string> UploadRecipeImageAsync(int recipeId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File cannot be null or empty.", nameof(file));
            }
            var recipe = await _context.Recipes.FindAsync(recipeId) ?? throw new ArgumentException("Recipe not found");

            // Provjeri da li je slika već postavljena
            if (!string.IsNullOrEmpty(recipe.ImageUrl))
            {
                DeletePictureFromDisk(recipe.ImageUrl); // Ukloni staru sliku sa diska
            }

            var imageUrl = await SaveFileAsync(file);
            recipe.ImageUrl = imageUrl;
            _context.Recipes.Update(recipe);
            await _context.SaveChangesAsync();
            return imageUrl ?? throw new ArgumentException("Failed to save the image.");
        }

        public async Task<bool> RemoveRecipeImageAsync(int recipeId)
        {
            var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == recipeId);
            if (recipe == null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(recipe.ImageUrl))
            {
                return false;
            }
            DeletePictureFromDisk(recipe.ImageUrl); // Ukloni sliku sa diska
            recipe.ImageUrl = null; // Postavi ImageUrl na null
            _context.Recipes.Update(recipe);
            await _context.SaveChangesAsync();
            return true;
        }

        private static async Task<string?> SaveFileAsync(IFormFile file)
        {
            var fileExtension = Path.GetExtension(file.FileName); // e.g. .jpg, .png
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            if (!allowedExtensions.Contains(fileExtension.ToLower()))
            {
                throw new ArgumentException("Unsupported file type.");
            }

            var newFileName = $"{Guid.NewGuid()}{fileExtension}"; // Generate a unique file name 
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads"); // C:\path\to\your\project\wwwroot\uploads - directory for uploads

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var filePath = Path.Combine(dir, newFileName); // wwwroot/uploads/{newFileName}

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream); // Copy the file to the server 
            }
            return $"/uploads/{newFileName}";  // Return the relative path to the file

        }

        private static void DeletePictureFromDisk(string relativePath)
        {
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath.TrimStart('/'));
            if (File.Exists(oldFilePath))
            {
                File.Delete(oldFilePath);
            }
        }


        private static double CalculateTotalCalories(List<RecipeIngredient> recipeIngredients)
        {
            double totalCalories = 0;
            recipeIngredients.ForEach(ri =>
            {
                if (ri.Ingredient != null)
                {
                    totalCalories += ((double)ri.Ingredient.Serving) * (double)ri.Ingredient.CaloriesPerServing;
                }
            });

            return totalCalories;

        }

        private RecipeDto MapToRecipeDto(Recipe recipe, int? userId = null)
        {
            return new RecipeDto
            {
                Id = recipe.Id,
                Title = recipe.Title,
                ImageUrl = recipe.ImageUrl,
                Instructions = recipe.Instructions,
                AuthorUsername = recipe.User.Username,
                AuthorId = recipe.User.Id,
                AverageRating = recipe.AverageRating,
                CreatedAt = recipe.CreatedAt,
                Categories = recipe.Categories.Select(MapToCategoryDto).ToList(),
                Ingredients = recipe.RecipeIngredients.Select(MapToRecipeIngredientDto).ToList(),
                Comments = recipe.Comments.Select(MapToCommentDto).ToList(),
                IsLikedByUser = userId.HasValue && recipe.Likes.Any(l => l.UserId == userId),
                NumberOfLikes = recipe.Likes.Count,
                TotalCalories = CalculateTotalCalories(recipe.RecipeIngredients.ToList())
            };
        }

        private CommentDto MapToCommentDto(Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                Text = comment.Text,
                AuthorId = comment.UserId,
                CreatedAt = comment.CreatedAt,
                AuthorUsername = comment.User.Username,
            };
        }

        private RecipeIngredientDto MapToRecipeIngredientDto(RecipeIngredient ingredient)
        {
            return new RecipeIngredientDto
            {

                Name = ingredient.Ingredient.Name,
                Quantity = ingredient.Quantity,
                Unit = ingredient.Ingredient.Unit,
                Serving = ingredient.Ingredient.Serving,
                CaloriesPerServing = ingredient.Ingredient.CaloriesPerServing

            };
        }

        private CategoryDto MapToCategoryDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }


    }

}
