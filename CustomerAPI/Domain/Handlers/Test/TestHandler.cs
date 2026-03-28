using CustomerAPI.Commands;
using CustomerAPI.Contracts.V1;
using CustomerAPI.Contracts.V1.Responses;
using CustomerAPI.Models;
using CustomerAPI.Models.Repositories;
using CustomerAPI.Queries;
using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CustomerAPI.Handlers
{
    public class TestHandler : IRequestHandler<TestQuery, SingleResponseWrapper>
    {
        private readonly ILogger<TestHandler> _logger;

        public TestHandler(ILogger<TestHandler> logger)
        {
            this._logger = logger;
        }

        public async Task<SingleResponseWrapper> Handle(TestQuery query, CancellationToken cancellationToken)
        {
            _logger.Log(LogLevel.Trace, nameof(TestHandler));
            if (query == null)
                throw new ArgumentNullException(nameof(query));

            var wrapper = new CustomerResponse() { Firstname = "Test", Id = Guid.NewGuid(), Surname = "Tester", LastUpdate = DateTime.Now };
            return new SingleResponseWrapper(wrapper);
        }
    }
}
