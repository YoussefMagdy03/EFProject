using EFProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Configrations
{
    public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.HasKey(p => new { p.AppointmentId, p.MedicationId });

            builder.Property(p => p.Dosage)
                   .HasMaxLength(100);

            builder.Property(p => p.Frequency)
                   .HasMaxLength(100);

            builder.HasOne(p => p.Appointment)
                   .WithMany(a => a.Prescriptions)
                   .HasForeignKey(p => p.AppointmentId);

            builder.HasOne(p => p.Medication)
                   .WithMany(m => m.Prescriptions)
                   .HasForeignKey(p => p.MedicationId);
        }
    }
}
