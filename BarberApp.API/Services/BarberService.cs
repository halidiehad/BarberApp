using BarberApp.API.DTOs;
using BarberApp.API.Models;
using BarberApp.API.Repositories;

namespace BarberApp.API.Services
{
    public class BarberService
    {
        private readonly IBarberRepository _barberRepo;

        public BarberService(IBarberRepository barberRepo)
        {
            _barberRepo = barberRepo;
        }

        public async Task<List<BarberResponseDTO>> GetAllAsync()
        {
            var barbers = await _barberRepo.GetAllAsync();
            return barbers.Select(b => new BarberResponseDTO
            {
                Id = b.Id,
                FullName = b.FullName,
                Specialization = b.Specialization
            }).ToList();
        }

        public async Task<BarberResponseDTO?> GetByIdAsync(int id)
        {
            var barber = await _barberRepo.GetByIdAsync(id);
            if (barber == null) return null;
            return new BarberResponseDTO
            {
                Id = barber.Id,
                FullName = barber.FullName,
                Specialization = barber.Specialization
            };
        }

        public async Task<BarberResponseDTO> CreateAsync(CreateBarberDTO dto)
        {
            var barber = new Barber
            {
                FullName = dto.FullName,
                Specialization = dto.Specialization
            };

            var created = await _barberRepo.CreateAsync(barber);
            return new BarberResponseDTO
            {
                Id = created.Id,
                FullName = created.FullName,
                Specialization = created.Specialization
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _barberRepo.DeleteAsync(id);
        }
    }
}
