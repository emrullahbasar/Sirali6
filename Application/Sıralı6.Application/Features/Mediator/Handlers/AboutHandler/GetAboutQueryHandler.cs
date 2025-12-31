using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.AboutQuery;
using Sıralı6.Application.Features.Mediator.Results.AboutResult;
using Sıralı6.Application.Features.Mediator.Results.ServiceResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.AboutHandler
{
    public class GetAboutQueryHandler : IRequestHandler<GetAboutQuery, List<GetAboutQueryResult>>
    {
        private readonly IRepository<About> _repository;

        public GetAboutQueryHandler(IRepository<About> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAboutQueryResult>> Handle(GetAboutQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetAboutQueryResult
            {
                AboutID=x.AboutID,
                Description = x.Description,
                Title = x.Title
            }).ToList();
        }
    }
}
