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
    public class GetContactByIdQueryHandler : IRequestHandler<GetContactByIdQuery, GetContactByIdQueryResult>
    {
        private readonly IRepository<Contact> _repository;

        public GetContactByIdQueryHandler(IRepository<Contact> repository)
        {
            _repository = repository;
        }

        public async Task<GetContactByIdQueryResult> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.Id);
            return new GetContactByIdQueryResult
            {
               ContactID=values.ContactID,
               Email=values.Email,
               Subject=values.Subject,
               Message=values.Message,
               Name=values.Name,
               SendDate = values.SendDate
            };
        }
    }
}
