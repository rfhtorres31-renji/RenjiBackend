using System;
using System.Collections.Generic;

namespace renjibackend.Models;

public partial class ReferencePlanEmbedding
{
    public int Id { get; set; }

    public int ReferencePlanId { get; set; }

    public string Embedding { get; set; } = null!;

    public string ModelName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ReferencePlan ReferencePlan { get; set; } = null!;
}
