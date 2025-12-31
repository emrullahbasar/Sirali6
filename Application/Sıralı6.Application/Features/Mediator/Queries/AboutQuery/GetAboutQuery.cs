using MediatR;
using Sıralı6.Application.Features.Mediator.Results.AboutResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Queries.AboutQuery
{
    public class GetAboutQuery:IRequest<List<GetAboutQueryResult>>
    {
    }
}
