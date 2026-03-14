using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject
{
    public enum Gender
    {
        Male,
        Female
    }

    public enum BloodType
    {
        APos, ANeg,
        BPos, BNeg,
        ABPos, ABNeg,
        OPos, ONeg
    }

    public enum AppointmentStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled
    }
}
