using Sıralı6.Application.Features.CQRS.Queries.CarQuery;
using Sıralı6.Application.Features.CQRS.Queries.CategoryQuery;
using Sıralı6.Application.Features.CQRS.Results.CarResult;
using Sıralı6.Application.Features.CQRS.Results.CategoryResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.CategoryHandler
{
    public class GetCategoryByIdQueryHandler
    {
        private readonly IRepository<Category> _repository;

        public GetCategoryByIdQueryHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }
        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery query)
        {
            var values = await _repository.GetByIdAsync(query.Id);
            return new GetCategoryByIdQueryResult
            {
                Name = values.Name,
                CategoryID = values.CategoryID,
            };
        }
    }
}
