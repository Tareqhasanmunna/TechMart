using System;
using System.Collections.Generic;
using System.Text;
using TechMart.BusinessLogic.Interfaces;
using TechMart.DataAccess.Interfaces;
using TechMart.DataAccess.Repositories;
using TechMart.Domain.Entities;

namespace TechMart.BusinessLogic.Services
{
    public class ProductService: IProductService
    {
        private readonly IProductRepo productRepo;
        public ProductService(IProductRepo productRepo)
        {
            this.productRepo = productRepo;
        }
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await productRepo.GetAllAsync();
        }
    }
}
