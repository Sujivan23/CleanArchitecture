using System;
using System.Collections.Generic;
using System.Text;
using BikeServicePOS.Domain.Entities;

namespace BikeServicePOS.Application.Contracts.Persistence
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(Guid id);
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(Guid id);
    }
}
