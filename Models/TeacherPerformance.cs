using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OgretmenPerformansTakip.Models
{
    public class TeacherPerformance
    {
        [Key]
        public int PerformanceId { get; set; }

        public int TeacherId { get; set; }
        public int CriteriaId { get; set; }

        // Puan (0-100 arası)
        public int Score { get; set; }

        // İlişkiler
        [ForeignKey("TeacherId")]
        public virtual Teacher? Teacher { get; set; }

        [ForeignKey("CriteriaId")]
        public virtual PerformanceCriterion? Criteria { get; set; }
    }
}