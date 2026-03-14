using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Entities
{
    [Owned]
    public class ChronicConditions
    {
        public string Diseases { get; set; }
        public string Notes { get; set; }
    }
}
