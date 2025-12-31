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
    public class GetAuthorQueryHandler
    {
        private readonly IRepository<Author> _repository;

        public GetAuthorQueryHandler(IRepository<Author> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetAuthorQueryResult>> Handle()
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetAuthorQueryResult
            {
                AuthorID = x.AuthorID,
                AuthorDescription = x.AuthorDescription,
                AuthorImageUrl = x.AuthorImageUrl,
                AuthorName = x.AuthorName,
            }).ToList();
        }
    }
}
