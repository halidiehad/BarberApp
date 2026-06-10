using BarberApp.API.Data;
using BarberApp.API.DTOs;
using BarberApp.API.Repositories;
using BarberApp.API.Services;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BarberApp.Tests
{
    public class AppointmentServiceTests
    {
        private AppDbContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateAppointment_ShouldFail_WhenOutsideWorkingHours()
        {
            var context = GetInMemoryContext();
            var appointmentRepo = new AppointmentRepository(context);
            var barberRepo = new BarberRepository(context);
            var service = new AppointmentService(appointmentRepo, barberRepo);

            var dto = new CreateAppointmentDTO
            {
                BarberId = 1,
                ServiceType = "Haircut",
                AppointmentDate = DateTime.Today.AddDays(1).AddHours(20) // 8 PM - outside hours
            };

            var (result, error) = await service.CreateAsync(dto, 1);

            Assert.Null(result);
            Assert.Equal("Appointments are only available between 09:00 and 18:00.", error);
        }

        [Fact]
        public async Task CreateAppointment_ShouldFail_WhenDateIsInPast()
        {
            var context = GetInMemoryContext();
            var appointmentRepo = new AppointmentRepository(context);
            var barberRepo = new BarberRepository(context);
            var service = new AppointmentService(appointmentRepo, barberRepo);

            var dto = new CreateAppointmentDTO
            {
                BarberId = 1,
                ServiceType = "Haircut",
                AppointmentDate = DateTime.Now.AddDays(-1) // yesterday
            };

            var (result, error) = await service.CreateAsync(dto, 1);

            Assert.Null(result);
            Assert.Equal("Cannot book an appointment in the past.", error);
        }

        [Fact]
        public async Task GetAllBarbers_ShouldReturnEmpty_WhenNoBarbersExist()
        {
            var context = GetInMemoryContext();
            var barberRepo = new BarberRepository(context);
            var service = new BarberService(barberRepo);

            var result = await service.GetAllAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task CreateBarber_ShouldReturnBarber_WhenValid()
        {
            var context = GetInMemoryContext();
            var barberRepo = new BarberRepository(context);
            var service = new BarberService(barberRepo);

            var dto = new CreateBarberDTO
            {
                FullName = "Test Barber",
                Specialization = "Fades"
            };

            var result = await service.CreateAsync(dto);

            Assert.NotNull(result);
            Assert.Equal("Test Barber", result.FullName);
        }

        [Fact]
        public async Task DeleteBarber_ShouldReturnFalse_WhenBarberNotFound()
        {
            var context = GetInMemoryContext();
            var barberRepo = new BarberRepository(context);
            var service = new BarberService(barberRepo);

            var result = await service.DeleteAsync(999);

            Assert.False(result);
        }
    }
}