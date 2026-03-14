using EFProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Configrations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(a => a.Version)
                   .IsRowVersion();


            builder.Property(a => a.CancellationReason)
                   .HasMaxLength(500);

            builder.HasOne(a => a.Schedule)
                   .WithOne(s => s.Appointment)
                   .HasForeignKey<Appointment>(a => a.ScheduleId);

            builder.HasOne(a => a.Patient)
                   .WithMany(p => p.Appointments)
                   .HasForeignKey(a => a.PatientId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
