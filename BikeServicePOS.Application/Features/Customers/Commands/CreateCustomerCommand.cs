using MediatR;

namespace BikeServicePOS.Application.Features.Customers.Commands
{
    public sealed record CreateCustomerCommand(
        string Name,
        string? Email,
        string PhoneNumber,
        string? Address) : IRequest<Guid>;
}
