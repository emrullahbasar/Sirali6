using CarBook.Domain.Entities;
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
    public class GetCommentQueryHandler
    {
        private readonly IRepository<Comment> _repository;
        public GetCommentQueryHandler(IRepository<Comment> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetCommentQueryResult>> Handle()
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetCommentQueryResult
            {
                CommentID = x.CommentID,
                Email = x.Email,
                BlogID = x.BlogID,
                Description = x.Description,
                CreatedDate= DateTime.Now,
                Name = x.Name,
            }).ToList();
        }
    }
}
