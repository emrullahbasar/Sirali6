using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.FooterQuery;
using Sıralı6.Application.Features.Mediator.Results.FooterResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.FooterHandler
{
    public class GetFooterByIdQueryHandler : IRequestHandler<GetFooterByIdQuery, GetFooterByIdQueryResult>
    {
        private readonly IRepository<Footer> _repository;

        public GetFooterByIdQueryHandler(IRepository<Footer> repository)
        {
            _repository = repository;
        }

        public async Task<GetFooterByIdQueryResult> Handle(GetFooterByIdQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.Id);
            return new GetFooterByIdQueryResult
            {
                FooterEmail = values.FooterEmail,
                FooterID = values.FooterID,
                FooterDescription = values.FooterDescription,
            };
        }
    }
}
