using CustomerAPI.Contracts.V1;
using CustomerAPI.Contracts.V1.Requests;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerAPI.Commands
{
    public class CustomerDeleteCommand : IRequest<SingleResponseWrapper>
    {
        public Guid Id { get; set; }

        public CustomerDeleteCommand()
        {

        }
    }
}
