namespace OgretmenPerformansTakip.Models
{
    public class TeacherParameter
    {
        public string? SearchText { get; set; }
        public string? Branch { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? OrderBy { get; set; }

    }
}