using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using renjibackend.Data;
using renjibackend.DTO;
using renjibackend.Models;

// Producer - Consumer Architecture
namespace renjibackend.Services
{   
    
    //==== BackgroundWorker Service running in parallel with the Main Thread ====//
    public class AIPromptWorker : BackgroundService
    {
          private readonly Channel<int> _queue;
          private readonly IServiceScopeFactory _scopeFactory;
          private readonly ILogger<AIPromptWorker> _logger;

          public AIPromptWorker(
             Channel<int> queue,
             IServiceScopeFactory scopeFactory,
             ILogger<AIPromptWorker> logger)
           {
             _queue = queue;
             _scopeFactory = scopeFactory;
             _logger = logger;
           }

            protected override async Task ExecuteAsync(CancellationToken stoppingToken)
            {
                // Waits asynchronously until an incident ID is added to the channel
                await foreach (int incidentId in _queue.Reader.ReadAllAsync(stoppingToken))
                {
                    try
                    {
                        // Create a fresh DI scope so DbContext isn't disposed
                        using var scope = _scopeFactory.CreateScope();
                        var db = scope.ServiceProvider.GetRequiredService<IrsdbContext>();
                        var llmClient = scope.ServiceProvider.GetRequiredService<LlmClient>();


                        string incidentReport = await db.IncidentReports.Where(u => u.Id == incidentId).Select(n => n.Description).FirstOrDefaultAsync();
                        List<string> severities = await db.Severities.Select(n => n.Name).ToListAsync();
                        
                        TriageResult result = await llmClient.Prompt(incidentReport, severities);

                        
                        if(!result.IsSuccessful) throw new ArgumentException(result.Details);

                        var newAIReport = new Airesult
                        {
                           Severity = result.severity.Trim().ToLower() == "low" ? 10 :
                                       result.severity.Trim().ToLower() == "medium" ? 20 :
                                       result.severity.Trim().ToLower() == "high" ? 30 :
                                       result.severity.Trim().ToLower() == "critical" ? 40 : 0,

                           Hazards = result.hazards.Count > 0 ? string.Join(", ", result.hazards) : string.Empty, 
                           ResourcesNeeded = result.resources_needed.Count > 0 ? string.Join(", ", result.resources_needed) : string.Empty,
                           IncidentReportId = incidentId,
                           Location = result.location != null ? result.location : "",
                           LastUpdated = DateTime.Now,
                           CreatedAt = DateTime.Now,
                        };

                        db.Airesults.Add(newAIReport);
                        await db.SaveChangesAsync(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process AI analysis for Incident {IncidentId}", incidentId);
                    }
                }
            }
    }
}
