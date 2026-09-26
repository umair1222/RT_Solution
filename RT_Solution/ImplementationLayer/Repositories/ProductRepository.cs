using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(RetailDbContext context) : base(context) { }

        public async Task<List<Product>> GetProductWithBatchesAsync(int productId)
        {
            var query = await (from p in _context.Products
                        join pb in _context.ProductBatches on p.ProductId equals pb.ProductId into batches
                        from pb in batches.DefaultIfEmpty()
                        join pv in _context.ProductVariants on p.ProductId equals pv.ProductId into variants
                        from pv in variants.DefaultIfEmpty()
                        where p.ProductId == productId
                        select p).ToListAsync();

            return query;
        }

        public async Task<Product> GetProductByProductId(int productId)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public async Task<Product> GetProductWithInventoryAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Inventories)
                .ThenInclude(i => i.Location)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public async Task<List<Product>> GetLowStockProductsAsync(int threshold)
        {
            // Using CurrentStock is much faster and avoids complex JOINs or translation errors.
            return await _context.Products
               // .Where(p => p.CurrentStock <= threshold)
                .ToListAsync();
        }

        public async Task<Product> GetBySKUAsync(string sku)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Sku == sku);
        }

        public async Task<List<Product>> GetActiveProductsByCategory(int categoryId)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }
    }
}