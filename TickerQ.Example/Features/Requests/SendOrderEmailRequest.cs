namespace TickerQ.Example.Features.Requests
{
    public sealed class SendOrderEmailRequest
    {
        public int OrderId { get; init; }
        public string Email { get; init; } = string.Empty;
    }
}
