using MediatR;

namespace BikeServicePOS.Application.Features.Customers.Commands
{
    public sealed record UpdateCustomerCommand(
        Guid Id,
        string Name,
        string? Email,
        string PhoneNumber,
        string? Address) : IRequest<bool>;
}
