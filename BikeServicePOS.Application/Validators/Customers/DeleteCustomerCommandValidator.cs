using BikeServicePOS.Application.Features.Customers.Commands;
using FluentValidation;

namespace BikeServicePOS.Application.Validators.Customers
{
    public class DeleteCustomerCommandValidator : AbstractValidator<DeleteCustomerCommand>
    {
        public DeleteCustomerCommandValidator()
        {
            RuleFor(command => command.Id)
                .NotEmpty();
        }
    }
}
