using System;
using System.Collections.Generic;
using System.Text;
using BikeServicePOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BikeServicePOS.Application.Contracts.Persistence;
using BikeServicePOS.Persistence.Context;

namespace BikeServicePOS.Persistence.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .AsNoTracking()
                .OrderBy(customer => customer.Name)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(customer => customer.Id == id);
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var customer =
                await _context.Customers.FindAsync(id);

            if (customer == null)
                return;

            customer.IsDeleted = true;

            await _context.SaveChangesAsync();
        }
    }
}
