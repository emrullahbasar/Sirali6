using CarBook.Domain.Entities;
using Sıralı6.Application.Features.CQRS.Commands.TagCloudCommand;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.TagCloudHandler
{
    public class CreateTagCloudCommandHandler
    {
        private readonly IRepository<TagCloud> _repository;

        public CreateTagCloudCommandHandler(IRepository<TagCloud> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateTagCloudCommand command)
        {
            await _repository.CreateAsync(new TagCloud
            {
                Title = command.Title,
            });
        }
    }
}
