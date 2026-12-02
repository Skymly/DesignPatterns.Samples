using DesignPatterns.Behavioral;

namespace DesignPatterns.Samples.CommandRouter;

public sealed record PlaceOrder(string OrderNumber, string Item, int Stock, bool PaymentApproved)
    : ICommand<PlaceOrderResult>;

public sealed record OrderAccepted(string OrderNumber);
public sealed record OutOfStock(string Item);
public sealed record PaymentDeclined(string Reason);

public union PlaceOrderResult(OrderAccepted, OutOfStock, PaymentDeclined);

[RegisterCommandHandler<PlaceOrder>]
public sealed class PlaceOrderHandler : ICommandHandler<PlaceOrder, PlaceOrderResult>
{
    public ValueTask<PlaceOrderResult> HandleAsync(PlaceOrder command, CancellationToken cancellationToken = default)
    {
        PlaceOrderResult result = command switch
        {
            { Stock: <= 0 } => new OutOfStock(command.Item),
            { PaymentApproved: false } => new PaymentDeclined("Card authorization declined"),
            _ => new OrderAccepted(command.OrderNumber),
        };
        return new ValueTask<PlaceOrderResult>(result);
    }
}
