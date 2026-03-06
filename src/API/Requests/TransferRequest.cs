namespace API.Requests;

public sealed class TransferRequest
{
    public string DestinationAccountNumber { get; set; } = default!;
    public decimal Amount { get; set; }
}
