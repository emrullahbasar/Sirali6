using CarBook.Domain.Entities;
using Sıralı6.Application.Features.CQRS.Queries.CategoryQuery;
using Sıralı6.Application.Features.CQRS.Queries.CommentQuery;
using Sıralı6.Application.Features.CQRS.Results.CategoryResult;
using Sıralı6.Application.Features.CQRS.Results.CommentResult;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.CommentHandler
{
    public class GetCommentByIdQueryHandler
    {
        private readonly IRepository<Comment> _repository;

        public GetCommentByIdQueryHandler(IRepository<Comment> repository)
        {
            _repository = repository;
        }
        public async Task<GetCommentByIdQueryResult> Handle(GetCommentByIdQuery query)
        {
            var values = await _repository.GetByIdAsync(query.Id);
            return new GetCommentByIdQueryResult
            {
               CreatedDate = DateTime.Now,
               Description=values.Description,
               Email=values.Email,
               Name=values.Name,
               CommentID=values.CommentID,
            };
        }
    }
}
