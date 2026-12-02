using System;
using System.Collections.Generic;

namespace renjibackend.Models;

public partial class Airesult
{
    public int Severity { get; set; }

    public string Hazards { get; set; } = null!;

    public string ResourcesNeeded { get; set; } = null!;

    public int IncidentReportId { get; set; }

    public DateTime LastUpdated { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Location { get; set; } = null!;

    public int Id { get; set; }

    public virtual IncidentReport IncidentReport { get; set; } = null!;
}
