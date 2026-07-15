using AutoMapper;
using BikeServicePOS.Application.Contracts.Persistence;
using BikeServicePOS.Application.DTOs.Customers;
using MediatR;

namespace BikeServicePOS.Application.Features.Customers.Queries
{
    public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public GetCustomersQueryHandler(
            ICustomerRepository customerRepository,
            IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<CustomerDto>> Handle(
            GetCustomersQuery request,
            CancellationToken cancellationToken)
        {
            var customers = await _customerRepository.GetAllAsync();

            return _mapper.Map<IReadOnlyList<CustomerDto>>(customers);
        }
    }
}
