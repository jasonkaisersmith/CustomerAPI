using CustomerAPI.Commands;
using CustomerAPI.Contracts.V1.Requests;
using CustomerAPI.Contracts.V1.Responses;
using FluentValidation;

namespace CustomerAPI.Validators
{
    public class BaseRequestValidator : AbstractValidator<CustomerEntityBaseRequest>
    {
        public BaseRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
