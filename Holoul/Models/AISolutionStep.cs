using System;
using System.Collections.Generic;

namespace Holoul.Models;

public partial class AisolutionStep
{
    public int StepId { get; set; }

    public int ProblemId { get; set; }

    public int StepNumber { get; set; }

    public string StepText { get; set; } = null!;

    public string StepImage { get; set; } = null!;

    public virtual Problem Problem { get; set; } = null!;
}
