using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartWord.Data;
using SmartWord.Model;

namespace SmartWord.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatbotRequestsController : ControllerBase
    {
        private readonly APIContext _context;

        public ChatbotRequestsController(APIContext context)
        {
            _context = context;
        }

        // GET: api/ChatbotRequests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChatbotRequest>>> GetChatbotPergunta()
        {
            return await _context.ChatbotPergunta.ToListAsync();
        }

        // GET: api/ChatbotRequests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ChatbotRequest>> GetChatbotRequest(int id)
        {
            var chatbotRequest = await _context.ChatbotPergunta.FindAsync(id);

            if (chatbotRequest == null)
            {
                return NotFound();
            }

            return chatbotRequest;
        }

        // 🚀🚀🚀 AQUI ESTÁ O ENDPOINT DO CHATBOT QUE VOCÊ PEDIU
        [HttpPost("chat")]
        public IActionResult Chat([FromBody] ChatbotRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Pergunta))
                return BadRequest(new { resposta = "Pergunta inválida." });

            // Resposta simulada
            var resposta = $"Você perguntou: {request.Pergunta}";

            return Ok(new
            {
                resposta = resposta
            });
        }
        // 🚀🚀🚀 FIM DO ENDPOINT DO CHATBOT


        // PUT: api/ChatbotRequests/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChatbotRequest(int id, ChatbotRequest chatbotRequest)
        {
            if (id != chatbotRequest.Id)
            {
                return BadRequest();
            }

            _context.Entry(chatbotRequest).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChatbotRequestExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ChatbotRequests
        [HttpPost]
        public async Task<ActionResult<ChatbotRequest>> PostChatbotRequest(ChatbotRequest chatbotRequest)
        {
            _context.ChatbotPergunta.Add(chatbotRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetChatbotRequest", new { id = chatbotRequest.Id }, chatbotRequest);
        }

        // DELETE: api/ChatbotRequests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChatbotRequest(int id)
        {
            var chatbotRequest = await _context.ChatbotPergunta.FindAsync(id);
            if (chatbotRequest == null)
            {
                return NotFound();
            }

            _context.ChatbotPergunta.Remove(chatbotRequest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ChatbotRequestExists(int id)
        {
            return _context.ChatbotPergunta.Any(e => e.Id == id);
        }
    }
}
