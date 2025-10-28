using System;
using System.Collections.Generic;

namespace Holoul.Models;

public partial class AisolutionImage
{
    public int Id { get; set; }

    public string? ImageBase64 { get; set; }

    public int AisolutionId { get; set; }

    public virtual Aisolution Aisolution { get; set; } = null!;
}
