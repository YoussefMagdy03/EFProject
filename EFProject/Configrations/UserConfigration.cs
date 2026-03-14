using System;
using System.Collections.Generic;
using System.Text;
using EFProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace EFProject.Configrations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasIndex(u => u.NationalId)
                   .IsUnique();

            builder.Property(u => u.NationalId)
                   .IsRequired()
                   .HasMaxLength(14);

            builder.Property(u => u.FullName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(u => u.Version)
                   .IsRowVersion();


            builder.HasCheckConstraint(
                "CK_User_DOB",
                "DateOfBirth < GETDATE()");
        }
    }
}
