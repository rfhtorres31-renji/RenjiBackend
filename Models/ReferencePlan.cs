using System;
using System.Collections.Generic;

namespace renjibackend.Models;

public partial class ReferencePlan
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int AccidentTypeId { get; set; }

    public int? AccidentSubtypeId { get; set; }

    public string? Hazards { get; set; }

    public string Source { get; set; } = null!;

    public bool IsApproved { get; set; }

    public int Version { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual AccidentSubType? AccidentSubtype { get; set; }

    public virtual AccidentType AccidentType { get; set; } = null!;

    public virtual ICollection<ActionPlan> ActionPlans { get; set; } = new List<ActionPlan>();

    public virtual ICollection<ReferencePlanEmbedding> ReferencePlanEmbeddings { get; set; } = new List<ReferencePlanEmbedding>();

    public virtual ICollection<ReferencePlanStep> ReferencePlanSteps { get; set; } = new List<ReferencePlanStep>();
}
