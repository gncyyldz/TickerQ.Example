using TickerQ.Example.Configurations;
using TickerQ.Example.Features.Requests;
using TickerQ.Utilities.Base;

namespace TickerQ.Example.Jobs
{
    public class OrderJobs
    {
        [TickerFunction(FunctionNames.SendOrderEmail, maxConcurrency: 3)]
        public async Task SendOrderEmailAsync(TickerFunctionContext<SendOrderEmailRequest> tickerFunctionContext, CancellationToken cancellationToken)
        {
            await Task.Delay(500, cancellationToken);

            await Console.Out.WriteLineAsync(@$"Sipariş e-postası gönderildi. Job Id : {tickerFunctionContext.Id}
Order Id : {tickerFunctionContext.Request.OrderId} | E-posta : {tickerFunctionContext.Request.Email}");
        }

        [TickerFunction(FunctionNames.CleanupOrders, cronExpression: "*/2 * * * * *")]
        public async Task CleanupOrdersAsync(TickerFunctionContext<SendOrderEmailRequest> tickerFunctionContext, CancellationToken cancellationToken)
        {
            await Console.Out.WriteLineAsync(@$"Sipariş temizleme başladı. {DateTime.UtcNow}");

            await Task.Delay(500, cancellationToken);

            await Console.Out.WriteLineAsync(@$"Sipariş temizleme tamamlandı. {DateTime.UtcNow}");
        }
    }
}
