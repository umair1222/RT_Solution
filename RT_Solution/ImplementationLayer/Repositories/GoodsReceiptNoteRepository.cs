using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class GoodsReceiptNoteRepository : Repository<GoodsReceiptNote>, IGoodsReceiptNoteRepository
    {
        public GoodsReceiptNoteRepository(RetailDbContext context) : base(context) { }

        public async Task<GoodsReceiptNote> GetGrnWithDetailsAsync(int grnId)
        {
            return await _context.GoodsReceiptNotes
                .Include(g => g.GrnDetails)
                .ThenInclude(gd => gd.Product)
                .Include(g => g.PurchaseOrder)
                .FirstOrDefaultAsync(g => g.GrnId == grnId);
        }

        public async Task<List<GoodsReceiptNote>> GetGrnByPurchaseOrderAsync(int purchaseOrderId)
        {
            return await _context.GoodsReceiptNotes
                .Where(g => g.PurchaseOrderId == purchaseOrderId)
                .OrderByDescending(g => g.ReceiptDate)
                .ToListAsync();
        }

        public async Task<List<GoodsReceiptNote>> GetPendingGrnsAsync()
        {
            return await _context.GoodsReceiptNotes
                .Where(g => g.Status == "Pending" || g.Status == "Partial")
                .OrderByDescending(g => g.ReceiptDate)
                .ToListAsync();
        }
    }
}