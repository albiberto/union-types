using System;

namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== START WORKFLOW ===\n");

        Guid documentId = Guid.NewGuid();
        int tenantId = 10;

        // 1. Creazione (Stato iniziale: DraftState)
        var doc = Document.Create(documentId, tenantId, "Testo iniziale del documento...");
        StampaDocumento(doc);

        // 2. Transazione: Sposta in Revisione (Draft -> ReviewState)
        doc = doc.Apply(new SendToReview("Alberto Viezzi"));
        StampaDocumento(doc);

        // 3. Transazione: Il revisore rifiuta (ReviewState -> DraftState)
        Console.WriteLine("-> Il revisore rifiuta il documento...");
        doc = doc.Apply(new RejectDocument("Mancano le conclusioni"));
        StampaDocumento(doc);

        // 4. Transazione: Corretto e rimandato in Revisione (Draft -> ReviewState)
        doc = doc.Apply(new SendToReview("Domenico"));
        StampaDocumento(doc);

        // 5. Transazione finale: Approvazione e pubblicazione (ReviewState -> PublishedState)
        doc = doc.Apply(new ApproveAndPublish("https://safe.internal.it/docs/doc-final"));
        StampaDocumento(doc);
        
        Console.WriteLine("=== FINE WORKFLOW ===");
    }

    // Helper per leggere i dati dentro la Union usando il Pattern Matching di C# 15
    static void StampaDocumento(Document doc)
    {
        string info = doc.State switch
        {
            DraftState d     => $"[BOZZA] Content: {d.Content}",
            ReviewState r    => $"[IN REVISIONE] Revisore: {r.ReviewerName}",
            PublishedState p => $"[PUBBLICATO] URL: {p.PublicUrl} il {p.PublishedAt}",
            _                => "Stato Sconosciuto"
        };

        Console.WriteLine($"Doc ID: {doc.Id} | {info}\n");
    }
}