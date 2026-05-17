using Entities.Models;

namespace Repositories.Contracts
{
    public interface ICategoryRepository : IRepositoryBase<Category>
    {
        IEnumerable<Category> GetAllCategories(bool trackChanges);
        IEnumerable<Category> GetCategoriesWithProducts(bool trackChanges);
        Category GetCategoryById(int categoryId, bool trackChanges);
        IEnumerable<Category> GetSubCategories(int parentId, bool trackChanges);
    }
}
