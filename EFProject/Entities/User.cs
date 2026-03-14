using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Entities
{
    public abstract class User:BaseModel
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public Gender Gender { get; set; }
        public string NationalId { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string ProfileImage { get; set; }
    }
}
