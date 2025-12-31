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
    public class UpdateCommentCommandHandler
    {
        private readonly IRepository<Comment> _repository;

        public UpdateCommentCommandHandler(IRepository<Comment> repository)
        {
            _repository = repository;
        }
        public async Task Handle(UpdateCommentCommand command)
        {
            var values = await _repository.GetByIdAsync(command.CommentID);
            values.Name = command.Name;
            values.Description = command.Description;
            values.Name= command.Name;
            values.Email = command.Email;
            await _repository.UpdateAsync(values);
        }
    }
}
