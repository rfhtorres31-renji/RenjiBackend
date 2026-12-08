using System;
using System.Threading.Tasks;
using System.Text.Json;
using RestSharp;
using renjibackend.Data;
using renjibackend.DTO;


namespace renjibackend.Services
{
    public class LlmClient
    {
        private readonly RestClient client = new RestClient(
                new RestClientOptions("http://localhost:11434") 
                {
                    Timeout = TimeSpan.FromSeconds(60)
                }
            );

        public LlmClient()
        {
        }


       public async Task<TriageResult> Prompt(string report, List<string> severities)
       {    
            TriageResult result = new TriageResult();  

            try
            {     
                string systemPrompt = "You are an incident triage assistant. Reply with JSON only, " +
                                        "using exactly these fields: " + $"severity ({string.Join(", ", severities)})," +
                                        "hazards (array of strings), " +
                                        "resources_needed (array of: ambulance, fire_truck, rescue_team, police). " +
                                        "location (where does the incident happen). " +
                                        "The report may be in Taglish.";


                var request = new RestRequest("/api/chat", Method.Post);
                request.AddJsonBody(new
                {
                    model = "llama3.2",
                    stream = false,
                    format = "json",
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user",   content = report }
                    }
                });

                RestResponse response = await client.ExecuteAsync(request);

                // Return error if unsuccessful prompt
                if(!response.IsSuccessful) throw new ArgumentException("Error on prompting"); 

                // Return AI response if successfully prompt
                OllamaResponse ollamaResponse = JsonSerializer.Deserialize<OllamaResponse>(response.Content);
                IncidentReportContent content = JsonSerializer.Deserialize<IncidentReportContent>(
                                ollamaResponse.Message.Content
                            );

                result.IsSuccessful = true;
                result.severity = content.Severity;
                result.hazards = content.Hazards;
                result.resources_needed = content.ResourcesNeeded;
                result.location = content.Location;
                
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex}");
                result.IsSuccessful=false;
                result.Details = ex.Message;       
            }

            return result;
     
       }

    }
}
