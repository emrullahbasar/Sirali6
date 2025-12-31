using MediatR;
using Sıralı6.Application.Features.Mediator.Commands.BlogCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.BlogHandler
{
    public class UpdateBlogCommandHandler : IRequestHandler<UpdateBlogCommand>
    {
        private readonly IRepository<Blog> _repository;

        public UpdateBlogCommandHandler(IRepository<Blog> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.BlogID);
            values.Title = request.Title;
            values.Description = request.Description;
            values.CoverImageUrl = request.CoverImageUrl;
            values.CreatedTime = DateTime.Now;
            await _repository.UpdateAsync(values);
            return Unit.Value;
        }
    }
}
