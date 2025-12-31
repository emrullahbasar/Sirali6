using Sıralı6.Application.Features.CQRS.Commands.BrandCommand;
using Sıralı6.Application.Features.CQRS.Commands.CarCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.CarHandler
{
    public class CreateCarCommandHandler
    {
        private readonly IRepository<Car> _repository;

        public CreateCarCommandHandler(IRepository<Car> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateCarCommand command)
        {
            await _repository.CreateAsync(new Car
            {
               BigImageUrl = command.BigImageUrl,
               Transmission=command.Transmission,
               Model=command.Model,
               Fuel=command.Fuel,
               CoverImageUrl=command.CoverImageUrl,
            });
        }
    }
}
