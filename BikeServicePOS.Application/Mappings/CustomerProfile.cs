using AutoMapper;
using BikeServicePOS.Application.DTOs.Customers;
using BikeServicePOS.Application.Features.Customers.Commands;
using BikeServicePOS.Domain.Entities;

namespace BikeServicePOS.Application.Mappings
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Customer, CustomerDto>();
            CreateMap<CreateCustomerCommand, Customer>();
            CreateMap<UpdateCustomerCommand, Customer>();
        }
    }
}
