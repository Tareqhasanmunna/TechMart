using System;
using System.Collections.Generic;
using System.Text;
using TechMart.DataAccess.Interfaces;
using TechMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using TechMart.DataAccess.Context;

namespace TechMart.DataAccess.Repositories
{
    public class ProductRepo: IProductRepo
    {
        private readonly TechMartDbContext _context;
        
        public ProductRepo(TechMartDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }
        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

    }
}
