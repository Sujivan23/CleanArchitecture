using MediatR;

namespace BikeServicePOS.Application.Features.Customers.Commands
{
    public sealed record DeleteCustomerCommand(Guid Id) : IRequest<bool>;
}
