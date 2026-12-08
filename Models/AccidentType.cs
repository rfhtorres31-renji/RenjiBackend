using System;
using System.Collections.Generic;

namespace renjibackend.Models;

public partial class AccidentType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AccidentSubType> AccidentSubTypes { get; set; } = new List<AccidentSubType>();

    public virtual ICollection<IncidentReport> IncidentReports { get; set; } = new List<IncidentReport>();

    public virtual ICollection<ReferencePlan> ReferencePlans { get; set; } = new List<ReferencePlan>();
}
