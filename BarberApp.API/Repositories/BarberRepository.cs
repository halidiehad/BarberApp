using BarberApp.API.Data;
using BarberApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.API.Repositories
{
    public class BarberRepository : IBarberRepository
    {
        private readonly AppDbContext _context;

        public BarberRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Barber>> GetAllAsync()
        {
            return await _context.Barbers.ToListAsync();
        }

        public async Task<Barber?> GetByIdAsync(int id)
        {
            return await _context.Barbers.FindAsync(id);
        }

        public async Task<Barber> CreateAsync(Barber barber)
        {
            _context.Barbers.Add(barber);
            await _context.SaveChangesAsync();
            return barber;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var barber = await _context.Barbers.FindAsync(id);
            if (barber == null) return false;

            _context.Barbers.Remove(barber);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
