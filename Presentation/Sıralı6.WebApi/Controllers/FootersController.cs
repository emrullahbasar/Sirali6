using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sıralı6.Application.Features.Mediator.Commands.FooterCommand;
using Sıralı6.Application.Features.Mediator.Queries.FooterQuery;

namespace Sıralı6.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FootersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FootersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetFooter()
        {
            var values = await _mediator.Send(new GetFooterQuery());
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAbout(int id)
        {
            var value = await _mediator.Send(new GetFooterByIdQuery(id));
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFooter(CreateFooterCommand command)
        {
            await _mediator.Send(command);
            return Ok("Footer Başarıyla Eklendi");
        }

        [HttpDelete]
        public async Task<IActionResult> RemoveFooter(int id)
        {
            await _mediator.Send(new RemoveFooterCommand(id));
            return Ok("Footer Başarıyla Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateFooter(UpdateFooterCommand command)
        {
            await _mediator.Send(command);
            return Ok("Footer Başarıyla Güncellendi");
        }
    }
}
