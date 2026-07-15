using BikeServicePOS.Application.DTOs.Customers;
using MediatR;

namespace BikeServicePOS.Application.Features.Customers.Queries
{
    public sealed record GetCustomersQuery : IRequest<IReadOnlyList<CustomerDto>>;
}
