namespace ConsoleApp1;

public record DraftState(Guid DocumentId, int TenantId, string Content);
public record ReviewState(Guid DocumentId, int TenantId, string Content, string ReviewerName);
public record PublishedState(Guid DocumentId, int TenantId, string FinalContent, string PublicUrl, DateTime PublishedAt);

public union State(DraftState, ReviewState, PublishedState);