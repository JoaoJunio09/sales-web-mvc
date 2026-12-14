using Microsoft.EntityFrameworkCore;
using SalesWebMvc.Models;

namespace SalesWebMvc.Services
{
    public class SalesRecordService
    {
        private readonly SalesWebMvcContext _context;

        public SalesRecordService(SalesWebMvcContext context) => _context = context;

        public async Task<List<SalesRecord>> findByDateAsync(DateTime? minDate, DateTime? maxDate)
        {
            var query = from obj in _context.SalesRecord select obj;
            if (minDate.HasValue)
            {
                query = query.Where(x => x.Date >= minDate.Value);
            }
            if (maxDate.HasValue)
            {
                query = query.Where(x => x.Date <= maxDate.Value);
            }
            return await query
                .Include(x => x.Seller) // join com Seller
                .Include(x => x.Seller.Department) // join com Department
                .OrderByDescending(x => x.Date)
                .ToListAsync();
        }

        public async Task<List<IGrouping<Department, SalesRecord>>> findByDateGroupingAsync(DateTime? minDate, DateTime? maxDate)
        {
            var query = from obj in _context.SalesRecord select obj;
            if (minDate.HasValue)
            {
                query = query.Where(x => x.Date >= minDate.Value);
            }
            if (maxDate.HasValue)
            {
                query = query.Where(x => x.Date <= maxDate.Value);
            }
            return await query
                .Include(x => x.Seller) // join com Seller
                .Include(x => x.Seller.Department) // join com Department
                .OrderByDescending(x => x.Date)
                .GroupBy(x => x.Seller.Department)
                .ToListAsync();
        }
    }
}
