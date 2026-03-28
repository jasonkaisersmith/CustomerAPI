using CustomerAPI.Contracts.V1;
using CustomerAPI.Contracts.V1.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerAPI.Queries
{
    public class TestQuery : IRequest<SingleResponseWrapper>
    {
        public TestQuery()
        {

        }
    }
}
