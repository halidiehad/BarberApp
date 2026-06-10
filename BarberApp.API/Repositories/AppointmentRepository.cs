using BarberApp.API.Data;
using BarberApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.API.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Barber)
                .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Barber)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Appointment>> GetByUserIdAsync(int userId)
        {
            return await _context.Appointments
                .Include(a => a.Barber)
                .Where(a => a.UserId == userId)
                .ToListAsync();
        }

        public async Task<Appointment> CreateAsync(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return appointment;
        }

        public async Task<Appointment?> UpdateAsync(int id, Appointment updated)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return null;

            appointment.AppointmentDate = updated.AppointmentDate;
            appointment.ServiceType = updated.ServiceType;
            appointment.Status = updated.Status;

            await _context.SaveChangesAsync();
            return appointment;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return false;

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HasConflictAsync(int barberId, DateTime date)
        {
            return await _context.Appointments.AnyAsync(a =>
                a.BarberId == barberId &&
                a.AppointmentDate == date &&
                a.Status != "Cancelled");
        }
    }
}
