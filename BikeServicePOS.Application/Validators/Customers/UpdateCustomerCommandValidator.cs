using BikeServicePOS.Application.Features.Customers.Commands;
using FluentValidation;

namespace BikeServicePOS.Application.Validators.Customers
{
    public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
    {
        public UpdateCustomerCommandValidator()
        {
            RuleFor(command => command.Id)
                .NotEmpty();

            RuleFor(command => command.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(command => command.Email)
                .MaximumLength(200)
                .EmailAddress()
                .When(command => !string.IsNullOrWhiteSpace(command.Email));

            RuleFor(command => command.PhoneNumber)
                .NotEmpty()
                .MaximumLength(20)
                .Matches(@"^[0-9+\-\s()]{7,20}$")
                .WithMessage("Phone number must contain 7 to 20 valid phone characters.");

            RuleFor(command => command.Address)
                .MaximumLength(250);
        }
    }
}
