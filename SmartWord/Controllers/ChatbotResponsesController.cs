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
    public class ChatbotResponsesController : ControllerBase
    {
        private readonly APIContext _context;

        public ChatbotResponsesController(APIContext context)
        {
            _context = context;
        }

        // GET: api/ChatbotResponses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChatbotResponse>>> GetChatbotResposta()
        {
            return await _context.ChatbotResposta.ToListAsync();
        }

        // GET: api/ChatbotResponses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ChatbotResponse>> GetChatbotResponse(int id)
        {
            var chatbotResponse = await _context.ChatbotResposta.FindAsync(id);

            if (chatbotResponse == null)
            {
                return NotFound();
            }

            return chatbotResponse;
        }

        // PUT: api/ChatbotResponses/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChatbotResponse(int id, ChatbotResponse chatbotResponse)
        {
            if (id != chatbotResponse.Id)
            {
                return BadRequest();
            }

            _context.Entry(chatbotResponse).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChatbotResponseExists(id))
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

        // POST: api/ChatbotResponses
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ChatbotResponse>> PostChatbotResponse(ChatbotResponse chatbotResponse)
        {
            _context.ChatbotResposta.Add(chatbotResponse);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetChatbotResponse", new { id = chatbotResponse.Id }, chatbotResponse);
        }

        // DELETE: api/ChatbotResponses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChatbotResponse(int id)
        {
            var chatbotResponse = await _context.ChatbotResposta.FindAsync(id);
            if (chatbotResponse == null)
            {
                return NotFound();
            }

            _context.ChatbotResposta.Remove(chatbotResponse);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ChatbotResponseExists(int id)
        {
            return _context.ChatbotResposta.Any(e => e.Id == id);
        }
    }
}
