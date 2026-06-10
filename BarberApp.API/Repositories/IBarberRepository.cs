using BarberApp.API.Models;

namespace BarberApp.API.Repositories
{
    public interface IBarberRepository
    {
        Task<List<Barber>> GetAllAsync();
        Task<Barber?> GetByIdAsync(int id);
        Task<Barber> CreateAsync(Barber barber);
        Task<bool> DeleteAsync(int id);
    }
}
