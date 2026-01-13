using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OgretmenPerformansTakip.Models
{
    [Table("Logs_Table")]
    public class LogEntry
    {
        [Key]
        public int LogId { get; set; }
        public string? ActionType { get; set; }
        public string? TableName { get; set; }
        public DateTime? LogDate { get; set; }
        public string? Description { get; set; }
        public int? RecordId { get; set; }
    }
}