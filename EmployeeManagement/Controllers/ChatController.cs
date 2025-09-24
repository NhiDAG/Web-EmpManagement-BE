using EmployeeManagement.Commands.Request;
using EmployeeManagement.Model.DTO;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Queries.Request;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ChatController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetMessageByKeyWord([FromQuery] string keyWord)
        {
            var message = await _mediator.Send(new GetMessageByKeywordQuery(keyWord));
            return Ok(message);
        }

        [HttpPost]
        public async Task<IActionResult> InsertMessage([FromBody] SendMessageCommand sendMessageCommand)
        {
            var message = await _mediator.Send(sendMessageCommand);
            return Ok(message);
        }

        [HttpPut]
        public async Task<IActionResult> EditMessage([FromRoute] string id, [FromBody] ChatMessageDTO messageDto)
        {
            if (messageDto == null)
                return BadRequest("Message data is required.");

            var command = new EditMessageCommand(id, messageDto);
            var editedMessage = await _mediator.Send(command);

            if (editedMessage == null)
                return NotFound($"Message is not found.");
            return Ok("Message editted!");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMessage([FromRoute] string id)
        {
            if (id == null)
                return BadRequest("Employee data is required.");
            var command = new DeleteMessageCommand(id);
            var result = await _mediator.Send(command);
            return Ok("Message deleted!");
        }
    }
}
