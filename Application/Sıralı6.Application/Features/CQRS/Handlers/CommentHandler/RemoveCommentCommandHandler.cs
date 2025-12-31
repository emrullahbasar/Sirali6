using CarBook.Domain.Entities;
using Sıralı6.Application.Features.CQRS.Commands.CategoryCommand;
using Sıralı6.Application.Features.CQRS.Commands.CommentCommand;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.CommentHandler
{
    public class RemoveCommentCommandHandler
    {
        private readonly IRepository<Comment> _repository;

        public RemoveCommentCommandHandler(IRepository<Comment> repository)
        {
            _repository = repository;
        }
        public async Task Handle(RemoveCommentCommand command)
        {
            var value = await _repository.GetByIdAsync(command.Id);
            await _repository.RemoveAsync(value);
        }
    }
}
