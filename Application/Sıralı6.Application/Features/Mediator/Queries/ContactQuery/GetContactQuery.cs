using MediatR;
using Sıralı6.Application.Features.Mediator.Results.ContactCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Queries.ContactQuery
{
    public class GetContactQuery :IRequest<List<GetContactQueryResult>>
    {
    }
}
