using BarberApp.API.DTOs;
using BarberApp.API.Models;
using BarberApp.API.Repositories;

namespace BarberApp.API.Services
{
    public class AppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IBarberRepository _barberRepo;

        public AppointmentService(IAppointmentRepository appointmentRepo, IBarberRepository barberRepo)
        {
            _appointmentRepo = appointmentRepo;
            _barberRepo = barberRepo;
        }

        public async Task<List<AppointmentResponseDTO>> GetAllAsync()
        {
            var appointments = await _appointmentRepo.GetAllAsync();
            return appointments.Select(MapToDTO).ToList();
        }

        public async Task<AppointmentResponseDTO?> GetByIdAsync(int id)
        {
            var appointment = await _appointmentRepo.GetByIdAsync(id);
            return appointment == null ? null : MapToDTO(appointment);
        }

        public async Task<List<AppointmentResponseDTO>> GetMyAppointmentsAsync(int userId)
        {
            var appointments = await _appointmentRepo.GetByUserIdAsync(userId);
            return appointments.Select(MapToDTO).ToList();
        }

        public async Task<(AppointmentResponseDTO? result, string? error)> CreateAsync(CreateAppointmentDTO dto, int userId)
        {
            // Business logic: check working hours (9am - 6pm)
            if (dto.AppointmentDate.Hour < 9 || dto.AppointmentDate.Hour >= 18)
                return (null, "Appointments are only available between 09:00 and 18:00.");

            // Business logic: no past appointments
            if (dto.AppointmentDate < DateTime.Now)
                return (null, "Cannot book an appointment in the past.");

            // Business logic: check for conflicts
            var hasConflict = await _appointmentRepo.HasConflictAsync(dto.BarberId, dto.AppointmentDate);
            if (hasConflict)
                return (null, "This barber is already booked at that time.");

            var barber = await _barberRepo.GetByIdAsync(dto.BarberId);
            if (barber == null)
                return (null, "Barber not found.");

            var appointment = new Appointment
            {
                UserId = userId,
                BarberId = dto.BarberId,
                AppointmentDate = dto.AppointmentDate,
                ServiceType = dto.ServiceType,
                Status = "Pending"
            };

            var created = await _appointmentRepo.CreateAsync(appointment);
            var full = await _appointmentRepo.GetByIdAsync(created.Id);
            return (MapToDTO(full!), null);
        }

        public async Task<(AppointmentResponseDTO? result, string? error)> UpdateAsync(int id, UpdateAppointmentDTO dto, int userId, string role)
        {
            var existing = await _appointmentRepo.GetByIdAsync(id);
            if (existing == null) return (null, "Appointment not found.");

            // Only owner or admin can update
            if (existing.UserId != userId && role != "Admin")
                return (null, "Unauthorized.");

            existing.AppointmentDate = dto.AppointmentDate;
            existing.ServiceType = dto.ServiceType;
            existing.Status = dto.Status;

            var updated = await _appointmentRepo.UpdateAsync(id, existing);
            return (MapToDTO(updated!), null);
        }

        public async Task<(bool success, string? error)> DeleteAsync(int id, int userId, string role)
        {
            var existing = await _appointmentRepo.GetByIdAsync(id);
            if (existing == null) return (false, "Appointment not found.");

            if (existing.UserId != userId && role != "Admin")
                return (false, "Unauthorized.");

            await _appointmentRepo.DeleteAsync(id);
            return (true, null);
        }

        private AppointmentResponseDTO MapToDTO(Appointment a) => new AppointmentResponseDTO
        {
            Id = a.Id,
            UserId = a.UserId,
            UserName = a.User?.FullName ?? "",
            BarberId = a.BarberId,
            BarberName = a.Barber?.FullName ?? "",
            AppointmentDate = a.AppointmentDate,
            Status = a.Status,
            ServiceType = a.ServiceType
        };
    }
}
