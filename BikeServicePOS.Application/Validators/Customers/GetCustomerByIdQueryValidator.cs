using BikeServicePOS.Application.Features.Customers.Queries;
using FluentValidation;

namespace BikeServicePOS.Application.Validators.Customers
{
    public class GetCustomerByIdQueryValidator : AbstractValidator<GetCustomerByIdQuery>
    {
        public GetCustomerByIdQueryValidator()
        {
            RuleFor(query => query.Id)
                .NotEmpty();
        }
    }
}
