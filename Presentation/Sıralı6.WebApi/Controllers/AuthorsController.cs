using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sıralı6.Application.Features.CQRS.Commands.AuthorCommand;
using Sıralı6.Application.Features.CQRS.Handlers.AuthorHandler;
using Sıralı6.Application.Features.CQRS.Queries.AuthorQuery;

namespace Sıralı6.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly CreateAuthorCommandHandler _createAuthorCommandHandler;
        private readonly GetAuthorByIdQueryHandler _getAuthorByIdQueryHandler;
        private readonly GetAuthorQueryHandler _getAuthorQueryHandler;
        private readonly RemoveAuthorCommandHandler _removeAuthorCommandHandler;
        private readonly UpdateAuthorCommandHandler _updateAuthorCommandHandler;

        public AuthorsController(CreateAuthorCommandHandler createAuthorCommandHandler, GetAuthorByIdQueryHandler getAuthorByIdQueryHandler, GetAuthorQueryHandler getAuthorQueryHandler, RemoveAuthorCommandHandler removeAuthorCommandHandler, UpdateAuthorCommandHandler updateAuthorCommandHandler)
        {
            _createAuthorCommandHandler = createAuthorCommandHandler;
            _getAuthorByIdQueryHandler = getAuthorByIdQueryHandler;
            _getAuthorQueryHandler = getAuthorQueryHandler;
            _removeAuthorCommandHandler = removeAuthorCommandHandler;
            _updateAuthorCommandHandler = updateAuthorCommandHandler;
        }
        [HttpGet]
        public async Task<IActionResult> AuthorList()
        {
            var values = await _getAuthorQueryHandler.Handle();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthor(int id)
        {
            var values = await _getAuthorByIdQueryHandler.Handle(new GetAuthorByIdQuery(id));
            return Ok(values);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuthor(CreateAuthorCommand command)
        {
            await _createAuthorCommandHandler.Handle(command);
            return Ok("Yazar Başarıyla Eklendi");
        }
        [HttpDelete]
        public async Task<IActionResult> RemoveAuthor(int id)
        {
            await _removeAuthorCommandHandler.Handle(new RemoveAuthorCommand(id));
            return Ok("Yazar Başarıyla Silindi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAuthor(UpdateAuthorCommand command)
        {
            await _updateAuthorCommandHandler.Handle(command);
            return Ok("Yazar Başarıyla Güncellendi");
        }

    }
}
