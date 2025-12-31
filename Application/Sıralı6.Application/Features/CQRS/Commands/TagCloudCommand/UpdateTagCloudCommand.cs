using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Commands.TagCloudCommand
{
    public class UpdateTagCloudCommand
    {
        public int TagCloudID { get; set; }
        public string Title { get; set; }
    }
}
