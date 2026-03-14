using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Entities
{
    [Owned]
    public class Allergies
    {
        public string Food { get; set; }
        public string Medicine { get; set; }
    }
}
