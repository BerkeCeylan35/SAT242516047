using System;
using System.Collections.Generic;

namespace OgretmenPerformansTakip.Models;

public partial class VwTeacherPerformanceSummary
{
    public int TeacherId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Branch { get; set; }

    public string? SicilNo { get; set; }

    public double AverageScore { get; set; } 

    public int GradedCriteriaCount { get; set; }
}