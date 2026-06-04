namespace ConsoleApp1;

public record Document
{
    public Guid Id { get; init; }
    public State State { get; init; }

    // Costruttore statico per far nascere il documento sempre come "Draft"
    public static Document Create(Guid id, int tenantId, string content) => new()
    {
        Id = id,
        State = new DraftState(id, tenantId, content)
    };

    // Applica il comando, ottiene il nuovo stato dal Workflow e restituisce un NUOVO Document
    public Document Apply(IDocumentCommand command)
    {
        State nextState = DocumentWorkflow.Handle(this.State, command);
        return this with { State = nextState };
    }
}