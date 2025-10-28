using System;
using System.Collections.Generic;

namespace Holoul.Models;

public partial class Problem
{
    public int ProblemId { get; set; }

    public int UserId { get; set; }

    public int CategoryId { get; set; }

    public string ProblemImage { get; set; } = null!;

    public string ProblemDescription { get; set; } = null!;

    public DateTime ReportDate { get; set; }

    public string YouTubeVideoUrl { get; set; } = null!;

    public virtual ICollection<AisolutionStep> AisolutionSteps { get; set; } = new List<AisolutionStep>();

    public virtual Category Category { get; set; } = null!;
}
