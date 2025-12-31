using Sıralı6.Application.Features.CQRS.Queries.BrandQuery;
using Sıralı6.Application.Features.CQRS.Queries.CarQuery;
using Sıralı6.Application.Features.CQRS.Results.BrandResult;
using Sıralı6.Application.Features.CQRS.Results.CarResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.CarHandler
{
    public class GetCarByIdQueryHandler
    {
        private readonly IRepository<Car> _repository;

        public GetCarByIdQueryHandler(IRepository<Car> repository)
        {
            _repository = repository;
        }
        public async Task<GetCarByIdQueryResult> Handle(GetCarByIdQuery query)
        {
            var values = await _repository.GetByIdAsync(query.Id);
            return new GetCarByIdQueryResult
            {
                BigImageUrl= values.BigImageUrl,
                CoverImageUrl= values.CoverImageUrl,
                Transmission= values.Transmission,
                Model= values.Model,
                Fuel= values.Fuel,
                CarID= values.CarID,           
            };
        }
    }
}
