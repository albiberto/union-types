namespace ConsoleApp1;

public static class DocumentWorkflow
{
    public static State Handle(State currentState, IDocumentCommand command) =>
        (currentState, command) switch
        {
            // Da Draft a Review
            (DraftState d, SendToReview cmd) => 
                new ReviewState(d.DocumentId, d.TenantId, d.Content, cmd.ReviewerName),

            // Da Review a Published
            (ReviewState r, ApproveAndPublish cmd) => 
                new PublishedState(r.DocumentId, r.TenantId, r.Content, cmd.PublicUrl, DateTime.UtcNow),

            // Da Review torna a Draft (Rifiutato)
            (ReviewState r, RejectDocument cmd) => 
                new DraftState(r.DocumentId, r.TenantId, r.Content),

            _ => throw new InvalidOperationException("Transazione di stato non valida")
        };
}

// Interfaccia e comandi rimangono identici
public interface IDocumentCommand;
public record SendToReview(string ReviewerName) : IDocumentCommand;
public record ApproveAndPublish(string PublicUrl) : IDocumentCommand;
public record RejectDocument(string Reason) : IDocumentCommand;