namespace API.Requests;

public sealed class CreateAccountRequest
{
    public Guid CustomerId { get; set; }
    public decimal InitialBalance { get; set; }
}