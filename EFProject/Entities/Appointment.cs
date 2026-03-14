using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Entities
{
    public class Appointment : BaseModel
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public int ScheduleId { get; set; }

        public AppointmentStatus Status { get; set; }

        public string CancellationReason { get; set; }

        public Patient Patient { get; set; }

        public DoctorSchedule Schedule { get; set; }

        public ICollection<Prescription> Prescriptions { get; set; }
    }
}
