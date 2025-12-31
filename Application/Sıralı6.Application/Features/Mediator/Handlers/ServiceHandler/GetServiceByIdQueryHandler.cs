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
    public class GetServiceByIdQueryHandler : IRequestHandler<GetServiceByIdQuery, GetServiceByIdQueryResult>
    {
        private readonly IRepository<Service> _repository;

        public GetServiceByIdQueryHandler(IRepository<Service> repository)
        {
            _repository = repository;
        }

        public async Task<GetServiceByIdQueryResult> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.Id);
            return new GetServiceByIdQueryResult
            {
                Description = values.Description,
                ServiceID = values.ServiceID,
                IconUrl = values.IconUrl,
                Title = values.Title    
            };
        }
    }
}
