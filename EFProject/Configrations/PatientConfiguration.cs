using EFProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Configrations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.OwnsOne(p => p.Allergies, a =>
            {
                a.Property(x => x.Food).HasMaxLength(200);
                a.Property(x => x.Medicine).HasMaxLength(200);
            });

            builder.OwnsOne(p => p.ChronicConditions, c =>
            {
                c.Property(x => x.Diseases).HasMaxLength(300);
                c.Property(x => x.Notes).HasMaxLength(500);
            });
        }
    }
}
