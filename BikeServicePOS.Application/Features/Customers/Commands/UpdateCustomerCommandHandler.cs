using AutoMapper;
using BikeServicePOS.Application.Contracts.Persistence;
using MediatR;

namespace BikeServicePOS.Application.Features.Customers.Commands
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, bool>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public UpdateCustomerCommandHandler(
            ICustomerRepository customerRepository,
            IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(
            UpdateCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id);

            if (customer == null)
            {
                return false;
            }

            _mapper.Map(request, customer);

            await _customerRepository.UpdateAsync(customer);

            return true;
        }
    }
}
