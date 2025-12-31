using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.FooterQuery;
using Sıralı6.Application.Features.Mediator.Results.FooterResult;
using Sıralı6.Application.Features.Mediator.Results.SocialMediaResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.FooterHandler
{
    public class GetFooterQueryHandler : IRequestHandler<GetFooterQuery, List<GetFooterQueryResult>>
    {
        private readonly IRepository<Footer> _repository;

        public GetFooterQueryHandler(IRepository<Footer> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetFooterQueryResult>> Handle(GetFooterQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetFooterQueryResult
            {
                FooterDescription=x.FooterDescription,
                FooterEmail=x.FooterEmail,
                FooterID=x.FooterID,
            }).ToList();
        }
    }
}
