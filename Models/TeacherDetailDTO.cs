namespace OgretmenPerformansTakip.Models
{
    public class TeacherDetailDTO
    {
        public int TeacherId { get; set; }
        public string FullName { get; set; } = "";
        public string Branch { get; set; } = "";
        public string SicilNo { get; set; } = "";
        public double AverageScore { get; set; }

        // DETAY LİSTESİ: Hangi kriterden kaç almış?
        public List<ScoreDetail> Scores { get; set; } = new();
    }

    public class ScoreDetail
    {
        public string CriteriaName { get; set; } = "";
        public int Score { get; set; }
    }
}