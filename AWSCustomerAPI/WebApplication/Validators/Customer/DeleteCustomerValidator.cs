using CustomerAPI.Commands;
using CustomerAPI.Contracts.V1.Requests;
using FluentValidation;

namespace CustomerAPI.Validators
{
    public class DeleteCustomerValidator : AbstractValidator<CustomerDeleteCommand>
    {
        public DeleteCustomerValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
