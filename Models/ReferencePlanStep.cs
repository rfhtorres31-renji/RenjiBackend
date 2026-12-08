using System;
using System.Collections.Generic;

namespace renjibackend.Models;

public partial class ReferencePlanStep
{
    public int Id { get; set; }

    public int ReferencePlanId { get; set; }

    public int StepNo { get; set; }

    public string Description { get; set; } = null!;

    public virtual ReferencePlan ReferencePlan { get; set; } = null!;
}
