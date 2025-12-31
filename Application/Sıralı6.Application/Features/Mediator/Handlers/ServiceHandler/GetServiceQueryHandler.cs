using CarBook.Domain.Entities;
using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.ServiceQuery;
using Sıralı6.Application.Features.Mediator.Results.ContactCommand;
using Sıralı6.Application.Features.Mediator.Results.ServiceResult;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.ServiceHandler
{
    public class GetServiceQueryHandler : IRequestHandler<GetServiceQuery, List<GetServiceQueryResult>>
    {
        private readonly IRepository<Service> _repository;

        public GetServiceQueryHandler(IRepository<Service> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetServiceQueryResult>> Handle(GetServiceQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetServiceQueryResult
            {
                ServiceID = x.ServiceID,
                Description = x.Description,
                IconUrl = x.IconUrl,
                Title = x.Title 
            }).ToList();
        }
    }
}
