using System.ComponentModel.DataAnnotations;

namespace OgretmenPerformansTakip.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Branch { get; set; } = "";
        public string SicilNo { get; set; } = "";
        public bool? IsActive { get; set; }

        // Sadece bu ikisi olacak:
        public string UserId { get; set; } = "";
        public virtual ICollection<TeacherPerformance> TeacherPerformances { get; set; } = new List<TeacherPerformance>();
    }
}