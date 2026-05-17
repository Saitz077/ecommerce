using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;

namespace Services
{
    /// <summary>
    /// Kategori iş mantığını yöneten sınıf.
    /// </summary>
    public class CategoryManager : ICategoryService
    {
        private readonly IRepositoryManager _repository;

        /// <summary>
        /// Repository bağımlılığını alır.
        /// </summary>
        /// <param name="repository">Repository yöneticisi.</param>
        public CategoryManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        /// <summary>
        /// Tüm kategorileri getirir.
        /// </summary>
        public IEnumerable<Category> GetAllCategories(bool trackChanges)
        {
            return _repository.CategoryRepository.GetAllCategories(trackChanges);
        }

        /// <summary>
        /// Belirtilen ID'ye sahip kategoriyi getirir.
        /// </summary>
        public Category? GetCategoryById(int id, bool trackChanges)
        {
            if (id <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(id));

            return _repository.CategoryRepository.GetCategoryById(id, trackChanges);
        }

        /// <summary>
        /// Yeni bir kategori oluşturur.
        /// </summary>
        public void CreateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category), "Kategori null olamaz.");

            _repository.CategoryRepository.Create(category);
            _repository.Save();
        }

        /// <summary>
        /// Var olan bir kategoriyi günceller.
        /// </summary>
        public void UpdateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category), "Kategori null olamaz.");

            _repository.CategoryRepository.Update(category);
            _repository.Save();
        }

        /// <summary>
        /// Belirtilen kategoriyi siler.
        /// </summary>
        public void DeleteCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category), "Kategori null olamaz.");

            _repository.CategoryRepository.Delete(category);
            _repository.Save();
        }
    }
}
