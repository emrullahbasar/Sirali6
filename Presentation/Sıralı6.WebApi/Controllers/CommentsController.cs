//using CarBook.Domain.Entities;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Sıralı6.Application.Features.CQRS.Handlers.CommentHandler;

//namespace Sıralı6.WebApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CommentsController : ControllerBase
//    {
//        private readonly CreateCommentCommandHandler _createCommentCommandHandler;
//        private readonly GetCommentByIdQueryHandler _getCommentByIdQueryHandler;
//        private readonly GetCommentQueryHandler _getCommentQueryHandler;
//        private readonly RemoveCommentCommandHandler _removeCommentCommandHandler;
//        private readonly UpdateCommentCommandHandler _updateCommentCommandHandler;

//        public CommentsController(CreateCommentCommandHandler createCommentCommandHandler, GetCommentByIdQueryHandler getCommentByIdQueryHandler, GetCommentQueryHandler getCommentQueryHandler, RemoveCommentCommandHandler removeCommentCommandHandler, UpdateCommentCommandHandler updateCommentCommandHandler)
//        {
//            _createCommentCommandHandler = createCommentCommandHandler;
//            _getCommentByIdQueryHandler = getCommentByIdQueryHandler;
//            _getCommentQueryHandler = getCommentQueryHandler;
//            _removeCommentCommandHandler = removeCommentCommandHandler;
//            _updateCommentCommandHandler = updateCommentCommandHandler;
//        }
//        [HttpGet]
//        public IActionResult CommentList()
//        {
//            var values = _getCommentQueryHandler.Handle();
//            return Ok(values);
//        }
//        [HttpPost]
//        public IActionResult CreateComment(Comment comment)
//        {
//            _createCommentCommandHandler.Create(comment);
//            return Ok("Yorum Başarıyla Eklendi");
//        }
//        [HttpDelete]
//        public IActionResult RemoveComment(int id)
//        {
//            var value = _commentsRepository.GetById(id);
//            _commentsRepository.Remove(value);
//            return Ok("Yorum Başarıyla Silindi");
//        }
//        [HttpPut]
//        public IActionResult UpdateComment(Comment comment)
//        {
//            _commentsRepository.Update(comment);
//            return Ok("Yorum Başarıyla Güncellendi");
//        }
//    }
//}
