using CustomerAPI.Commands;
using CustomerAPI.Contracts.V1.Requests;
using FluentValidation;

namespace CustomerAPI.Validators
{
    public class CreateCustomerValidator : AbstractValidator<CustomerCreateCommand>
    {
        public CreateCustomerValidator()
        {
            //ID is allowed to be null/empty.  Will be created in handler.
            //Last Update is allowed to be null/empty.  Will be created in handler.
            RuleFor(x => x.Firstname).NotEmpty();
            RuleFor(x => x.Surname).NotEmpty();
            //Include(new BaseRequestValidator());
        }
    }
}
