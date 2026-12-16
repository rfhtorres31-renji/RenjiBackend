using System;
using System.Collections.Generic;

namespace renjibackend.Models;

public partial class IncidentReport
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime ReportedDate { get; set; }

    public int ReportedBy { get; set; }

    public string Location { get; set; } = null!;

    public string? AttachmentPath { get; set; }

    public DateTime LastUpdated { get; set; }

    public DateTime CreatedAt { get; set; }

    public int AccidentId { get; set; }

    public int Status { get; set; }

    public int DepartmentId { get; set; }

    public int? ActionPlanId { get; set; }

    public int? SeverityId { get; set; }

    public int? AccidentSubtypeId { get; set; }

    public virtual AccidentType Accident { get; set; } = null!;

    public virtual AccidentSubType? AccidentSubtype { get; set; }

    public virtual ActionPlan? ActionPlan { get; set; }

    public virtual ICollection<Airesult> Airesults { get; set; } = new List<Airesult>();

    public virtual Department Department { get; set; } = null!;

    public virtual User ReportedByNavigation { get; set; } = null!;

    public virtual Severity? Severity { get; set; }
}
