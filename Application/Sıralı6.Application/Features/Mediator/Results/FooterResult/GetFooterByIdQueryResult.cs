using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Results.FooterResult
{
    public class GetFooterByIdQueryResult
    {
        public int FooterID { get; set; }
        public string FooterEmail { get; set; }
        public string FooterDescription { get; set; }
    }
}
