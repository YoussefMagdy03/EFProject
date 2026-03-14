using Microsoft.EntityFrameworkCore;
using EFProject.Entities;
namespace EFProject
{
    public class Program
    {
        static void Main(string[] args)
        {

            using var dbContext01 = new MedCoreDbContext();

            #region Cocnurency
            var schedule = dbContext01.DoctorSchedules
    .FirstOrDefault(s => s.Id == 1);

            if (schedule.IsBooked)
            {
                Console.WriteLine("Schedule is already booked!");
                return;
            }
            else
            {

                schedule.IsBooked = true;

                dbContext01.SaveChanges();

                Console.WriteLine("Appointment booked successfully!");
            }

            #endregion
            int doctorId = 1;

            var schedules = AvailableSchedulesQuery(dbContext01, doctorId);

            foreach (var s in schedules)
            {
                Console.WriteLine($"Schedule ID: {s.Id}");
            }
        }


        #region CancelAppointment

        public static async Task CancelAppointment(int appointmentId)
        {
            using var dbContext01 = new MedCoreDbContext();

            using var transaction = await dbContext01.Database.BeginTransactionAsync();

            var appointment = await dbContext01.Appointments
                .Include(a => a.Schedule)
                .FirstAsync(a => a.Id == appointmentId);

            appointment.Status = AppointmentStatus.Cancelled;

            appointment.Schedule.IsBooked = false;

            await dbContext01.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        #endregion


        #region Performnace

        public static readonly Func<MedCoreDbContext, int, IEnumerable<DoctorSchedule>>
               AvailableSchedulesQuery =
               EF.CompileQuery((MedCoreDbContext context, int doctorId) =>
                   context.DoctorSchedules
                       .AsNoTracking()
                       .Where(s => s.DoctorId == doctorId && !s.IsBooked));
        #endregion

       

}
}
