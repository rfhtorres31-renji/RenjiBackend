using System;


namespace renjibackend.DTO
{
    public class TriageResult
    {   
        public bool IsSuccessful { get; set; }
        public string Details { get; set; }
        public string severity { get; set;}
        public List<string> hazards { get; set;}
        public List<string> resources_needed { get; set;}
        public string location {get; set;}
    }
}
