using System;
using System.Collections.Generic;

namespace OgretmenPerformansTakip.Models;

public partial class LogsTable
{
    public int LogId { get; set; }

    public string? TableName { get; set; }

    public string? ActionType { get; set; }

    public int? RecordId { get; set; }

    public DateTime? LogDate { get; set; }

    public string? Description { get; set; }
}
