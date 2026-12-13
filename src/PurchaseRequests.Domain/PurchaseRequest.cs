namespace PurchaseRequests.Domain;

public sealed record LineInput(string Description, int Quantity, decimal UnitPrice);
public sealed class RuleViolation(string message) : Exception(message);
public sealed class PurchaseLine
{
    public int Id { get; private set; }
    public string Description { get; private set; } = "";
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Amount => Quantity * UnitPrice;
    private PurchaseLine() { }
    internal PurchaseLine(LineInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Description) || input.Description.Length > 200 ||
            input.Quantity is < 1 or > 10000 || input.UnitPrice is <= 0 or > 1000000 ||
            decimal.Round(input.UnitPrice, 2) != input.UnitPrice)
            throw new RuleViolation("Each line needs a description (1–200), quantity (1–10000), and positive price with at most two decimals (max 1000000).");
        Description = input.Description.Trim(); Quantity = input.Quantity; UnitPrice = input.UnitPrice;
    }
}
public sealed class HistoryEntry
{
    public int Id { get; private set; }
    public string Actor { get; private set; } = "";
    public string Action { get; private set; } = "";
    public string Reason { get; private set; } = "";
    public DateTimeOffset At { get; private set; }
    private HistoryEntry() { }
    internal HistoryEntry(string actor, string action, string reason)
    { Actor = actor; Action = action; Reason = reason; At = DateTimeOffset.UtcNow; }
}
public sealed class PurchaseRequest
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string RequesterId { get; private set; } = "";
    public string Title { get; private set; } = "";
    public string Status { get; private set; } = "Draft";
    public Guid Version { get; private set; } = Guid.NewGuid();
    private readonly List<PurchaseLine> _lines = [];
    private readonly List<HistoryEntry> _history = [];
    public IReadOnlyCollection<PurchaseLine> Lines => _lines.AsReadOnly();
    public IReadOnlyCollection<HistoryEntry> History => _history.AsReadOnly();
    public decimal Total => _lines.Sum(x => x.Amount);
    private PurchaseRequest() { }
    public static PurchaseRequest Create(string actor, string? title, IReadOnlyList<LineInput>? lines)
    {
        if (string.IsNullOrWhiteSpace(actor) || string.IsNullOrWhiteSpace(title) || title.Length > 200)
            throw new RuleViolation("A requester and title (1–200 characters) are required.");
        if (lines is null || lines.Count is < 1 or > 50 || lines.Any(x => x is null))
            throw new RuleViolation("Supply between 1 and 50 complete lines.");
        var request = new PurchaseRequest { RequesterId = actor, Title = title.Trim() };
        request._lines.AddRange(lines.Select(x => new PurchaseLine(x)));
        request._history.Add(new(actor, "Created", "Draft created"));
        return request;
    }
    public void Transition(string action, string actor, bool reviewer, string? reason, decimal approvalLimit)
    {
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 500)
            throw new RuleViolation("A reason (1–500 characters) is required.");
        if (action == "submit")
        {
            if (Status != "Draft" || actor != RequesterId) throw new RuleViolation("Only the requester can submit a draft.");
            Status = "Submitted";
        }
        else
        {
            if (!reviewer || actor == RequesterId) throw new RuleViolation("A different reviewer must make the decision.");
            if (Status != "Submitted") throw new RuleViolation("Only submitted requests can be decided.");
            if (action == "approve" && Total > approvalLimit) throw new RuleViolation("Approval limit exceeded.");
            Status = action switch { "approve" => "Approved", "reject" => "Rejected", _ => throw new RuleViolation("Unknown action.") };
        }
        _history.Add(new(actor, action, reason.Trim())); Version = Guid.NewGuid();
    }
}
