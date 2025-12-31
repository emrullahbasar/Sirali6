using CarBook.Domain.Entities;
using Sıralı6.Application.Features.CQRS.Commands.CategoryCommand;
using Sıralı6.Application.Features.CQRS.Commands.CommentCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.CommentHandler
{
    public class CreateCommentCommandHandler
    {
        private readonly IRepository<Comment> _repository;

        public CreateCommentCommandHandler(IRepository<Comment> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateCommentCommand command)
        {
            await _repository.CreateAsync(new Comment
            {
                Description = command.Description,
                Email = command.Email,
                CreatedDate = command.CreatedDate,
                Name = command.Name,
            });
        }
    }
}
