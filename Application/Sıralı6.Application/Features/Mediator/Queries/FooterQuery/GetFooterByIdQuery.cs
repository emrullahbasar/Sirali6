using MediatR;
using Sıralı6.Application.Features.Mediator.Results.FooterResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Queries.FooterQuery
{
    public class GetFooterByIdQuery :IRequest<GetFooterByIdQueryResult>
    {
        public int Id { get; set; }

        public GetFooterByIdQuery(int id)
        {
            Id = id;
        }
    }
}
