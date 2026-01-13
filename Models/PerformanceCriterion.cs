using System.ComponentModel.DataAnnotations;

namespace OgretmenPerformansTakip.Models
{
    public class PerformanceCriterion
    {
        [Key]
        public int CriteriaId { get; set; }

        [Required(ErrorMessage = "Kriter adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Kriter adı en fazla 150 karakter olabilir.")]
        public string CriteriaName { get; set; } = "";

        // Bu kriterin kullanıldığı performans puanları (İlişki)
        public virtual ICollection<TeacherPerformance> TeacherPerformances { get; set; } = new List<TeacherPerformance>();
    }
}