using System;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using renjibackend.Data;
using renjibackend.Models;
using Microsoft.EntityFrameworkCore.Storage;
using System.Text.Json;
using System.Runtime.Intrinsics.X86;


namespace renjibackend.Services
{
    public class ReferencePlansService
    {
        private readonly IrsdbContext _db;
        private readonly OllamaEmbeddingService _ollamaEmbeddingService;

        public ReferencePlansService(IrsdbContext db, OllamaEmbeddingService ollamaEmbeddingService)
        {
            this._db = db;
            this._ollamaEmbeddingService = ollamaEmbeddingService;
        }

        public string BuildEmbeddingText(ReferencePlan plan)
        {
            var text = new StringBuilder();

            text.AppendLine($"Accident Type: {plan.AccidentType.Name}");
            text.AppendLine($"Accident Subtype: {plan.AccidentSubtype?.Name}");
            text.AppendLine($"SOP Title: {plan.Title}");

            text.AppendLine();
            text.AppendLine("Hazards:");
            text.AppendLine(plan.Hazards);

            text.AppendLine();
            text.AppendLine("Procedures:");

            foreach (var step in plan.ReferencePlanSteps.OrderBy(s => s.StepNo))
            {
                text.AppendLine($"{step.StepNo}. {step.Description}");
            }

            return text.ToString();
        }


        public async Task StoreVectorInQdrant(CancellationToken cancellationToken)
        {

            var referencePlans = await _db.ReferencePlans.
                                           Include(n => n.AccidentType).
                                           Include(n => n.AccidentSubtype).
                                           Include(n => n.ReferencePlanSteps).
                                           Where(m => m.IsApproved == true).
                                           AsNoTracking().
                                           ToListAsync(cancellationToken);

            using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            try
            {   
                // Embedd all reference plans
                foreach (var plan in referencePlans)
                {
                    string finalText = BuildEmbeddingText(plan);
                    float[] vector = await _ollamaEmbeddingService.GenerateEmbeddingAsync(finalText, cancellationToken);


                    ReferencePlanEmbedding embeddedPlan = new ReferencePlanEmbedding
                    {
                        ReferencePlanId = plan.Id,
                        Embedding = JsonSerializer.Serialize<float[]>(vector),
                        ModelName = "nomic-embed-text",
                        CreatedAt = DateTime.Now
                    };


                    _db.ReferencePlanEmbeddings.Add(embeddedPlan);
                }

                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch(Exception err)
            {
                if(_db.Database.CurrentTransaction != null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                }

                throw new ArgumentException(err.Message);
            }


        }


    }
}
