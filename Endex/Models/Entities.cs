using System;
using System.ComponentModel.DataAnnotations;

namespace ENDEX.School.Models
{
    public class SchoolConfig
    {
        [Key]
        public int Id { get; set; }
        public string SchoolUniqueId { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string DirectorName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = "2026-2027";
        public string SchoolLogoBase64 { get; set; } = string.Empty;
        public bool IsLocked { get; set; } = false;
        public string AdminPin { get; set; } = "2026";
        public string MinistryEndpoint { get; set; } = "https://api.endex-central.gouv.ht/v1/sync";
        public DateTime? LastSyncAt { get; set; }
    }

    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string SchoolUniqueId { get; set; } = string.Empty;
        public string Matricule { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string FullName => $"{LastName.ToUpper()} {FirstName}";
        public string Gender { get; set; } = "M";
        public string ClassName { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public string HealthNotes { get; set; } = string.Empty;
        public string GuardianPhone { get; set; } = string.Empty;
        public bool IsSyncedToMinistry { get; set; } = false;
    }

    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        public string SchoolUniqueId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsSyncedToMinistry { get; set; } = false;
    }

    public class SchoolClass
    {
        [Key]
        public int Id { get; set; }
        public string SchoolUniqueId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Cycle { get; set; } = "Fondamental";
        public int Capacity { get; set; } = 45;
        public bool IsSyncedToMinistry { get; set; } = false;
    }

    public class GradeAverage
    {
        [Key]
        public int Id { get; set; }
        public string SchoolUniqueId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string Period { get; set; } = "1er Contrôle";
        public double AverageScore { get; set; }
        public bool IsSyncedToMinistry { get; set; } = false;
    }

    public class PrivateSchoolPayment
    {
        [Key]
        public int Id { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal AmountHTG { get; set; }
        public DateTime PaidDate { get; set; } = DateTime.Now;
    }
}
