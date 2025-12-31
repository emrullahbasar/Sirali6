using CarBook.Domain.Entities;
using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.ContactQuery;
using Sıralı6.Application.Features.Mediator.Results.ContactCommand;
using Sıralı6.Application.Features.Mediator.Results.FooterResult;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.ContactHandler
{
    public class GetContactQueryHandler : IRequestHandler<GetContactQuery, List<GetContactQueryResult>>
    {
        private readonly IRepository<Contact> _repository;

        public GetContactQueryHandler(IRepository<Contact> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetContactQueryResult>> Handle(GetContactQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetContactQueryResult
            {
                ContactID = x.ContactID,
                Email=x.Email,
                Message=x.Message,
                Subject=x.Subject,
                Name = x.Name,
                SendDate = x.SendDate
            }).ToList();
        }
    }
}
