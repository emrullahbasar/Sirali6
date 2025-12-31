using Sıralı6.Application.Features.CQRS.Queries.AuthorQuery;
using Sıralı6.Application.Features.CQRS.Results.AuthorResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.AuthorHandler
{
    public class GetAuthorByIdQueryHandler
    {
        private readonly IRepository<Author> _repository;

        public GetAuthorByIdQueryHandler(IRepository<Author> repository)
        {
            _repository = repository;
        }
        public async Task<GetAuthorByIdQueryResult> Handle(GetAuthorByIdQuery query)
        {
            var values= await _repository.GetByIdAsync(query.Id);
            return new GetAuthorByIdQueryResult
            {
                AuthorDescription = values.AuthorDescription,
                AuthorID = values.AuthorID,
                AuthorImageUrl = values.AuthorImageUrl,
                AuthorName = values.AuthorName,
            };
        }
    }
}
