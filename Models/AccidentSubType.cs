using System;
using System.Collections.Generic;

namespace renjibackend.Models;

public partial class AccidentSubType
{
    public int Id { get; set; }

    public int AccidentTypeId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual AccidentType AccidentType { get; set; } = null!;

    public virtual ICollection<IncidentReport> IncidentReports { get; set; } = new List<IncidentReport>();

    public virtual ICollection<ReferencePlan> ReferencePlans { get; set; } = new List<ReferencePlan>();
}
