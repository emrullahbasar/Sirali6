using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Results.AboutResult
{
    public class GetAboutByIdQueryResult
    {
        public int AboutID { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
    }
}
