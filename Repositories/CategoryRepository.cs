using Entities.Models;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(RepositoryContext context) : base(context)
        {
        }

        public IEnumerable<Category> GetAllCategories(bool trackChanges)
        {
            return FindAll(trackChanges)
                .OrderBy(c => c.Name)
                .ToList();
        }

        public IEnumerable<Category> GetCategoriesWithProducts(bool trackChanges)
        {
            return FindAll(trackChanges)
                .Include(c => c.Products) // Kategori ile ilişkili ürünleri dahil eder
                .OrderBy(c => c.Name)
                .ToList();
        }

        public Category GetCategoryById(int categoryId, bool trackChanges)
        {
            return FindByCondition(c => c.CategoryId == categoryId, trackChanges)
                .FirstOrDefault();
        }

        public IEnumerable<Category> GetSubCategories(int parentId, bool trackChanges)
        {
            return FindByCondition(c => c.ParentId == parentId, trackChanges)
                .OrderBy(c => c.Name)
                .ToList();
        }
    }
}
