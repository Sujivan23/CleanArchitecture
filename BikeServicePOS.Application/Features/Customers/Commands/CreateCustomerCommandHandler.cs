using AutoMapper;
using BikeServicePOS.Application.Contracts.Persistence;
using BikeServicePOS.Domain.Entities;
using MediatR;

namespace BikeServicePOS.Application.Features.Customers.Commands
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CreateCustomerCommandHandler(
            ICustomerRepository customerRepository,
            IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(
            CreateCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var customer = _mapper.Map<Customer>(request);

            await _customerRepository.AddAsync(customer);

            return customer.Id;
        }
    }
}
