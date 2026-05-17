using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class ReturnManager : IReturnService
    {
        private readonly IRepositoryManager _repository;

        public ReturnManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<Return> GetReturnsByOrderId(int orderId, bool trackChanges)
        {
            return _repository.ReturnRepository.GetReturnsByOrderId(orderId, trackChanges);
        }

        public Return? GetReturnById(int returnId, bool trackChanges)
        {
            if (returnId <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(returnId));

            return _repository.ReturnRepository.GetById(returnId, trackChanges);
        }

        public void CreateReturn(Return returnObj)
        {
            if (returnObj == null)
                throw new ArgumentNullException(nameof(returnObj), "Iade null olamaz.");

            _repository.ReturnRepository.Create(returnObj);
            _repository.Save();
        }

        public void UpdateReturn(Return returnObj)
        {
            if (returnObj == null)
                throw new ArgumentNullException(nameof(returnObj), "Iade null olamaz.");

            _repository.ReturnRepository.Update(returnObj);
            _repository.Save();
        }

        public void DeleteReturn(Return returnObj)
        {
            if (returnObj == null)
                throw new ArgumentNullException(nameof(returnObj), "Iade null olamaz.");

            _repository.ReturnRepository.Delete(returnObj);
            _repository.Save();
        }
    }
}
