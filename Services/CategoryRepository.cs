using GraphQlProject.Interfaces;
using GraphQlProject.Models;
using Microsoft.EntityFrameworkCore;
using GraphQlProject.Data;

namespace GraphQlProject.Services
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly GraphQLDbContext dbContext;

        public CategoryRepository(GraphQLDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Category> GetCategories()
        {
            return dbContext.Categories.ToList();
        }

        public Category AddCategory(Category category)
        {
            dbContext.Categories.Add(category);
            dbContext.SaveChanges();
            return category;
        }

        public Category UpdateCategory(int id, Category category)
        {
            var existingCategory = dbContext.Categories.Find(id);
            if (existingCategory == null)
                throw new InvalidOperationException($"Category with ID {id} not found.");
            existingCategory.Name = category.Name;
            existingCategory.ImageUrl = category.ImageUrl;

            dbContext.SaveChanges();
            return existingCategory;
        }

        public void DeleteCategory(int id)
        {
            var category = dbContext.Categories.Find(id);
            if (category != null)
            {
                dbContext.Categories.Remove(category);
                dbContext.SaveChanges();
            }
        }
    }
}