using InventoryService.Services;   // Para EstoqueService
using InventoryService.Messaging;  // Para OrderConfirmedConsumer
using InventoryService.Data;
using InventoryService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventoryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdensController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdensController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ordens
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ordem>>> ListarOrdens()
        {
            return await _context.Ordens.ToListAsync(); // <-- corrigido
        }

        // GET: api/ordens/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Ordem>> ObterOrdemPorId(int id)
        {
            var ordem = await _context.Ordens.FindAsync(id); // <-- corrigido
            if (ordem == null)
                return NotFound();

            return ordem;
        }

        // POST: api/ordens
        [HttpPost]
       [HttpPost]
public async Task<ActionResult<Ordem>> CriarOrdem([FromBody] Ordem ordem)
{
    // Validar se o produto existe
    var produto = await _context.Produtos.FindAsync(ordem.ProdutoId);
    if (produto == null)
        return BadRequest("Produto não encontrado.");

    // Validar estoque suficiente
    if (produto.Quantidade < ordem.Quantidade)
        return BadRequest("Estoque insuficiente.");

    // Criar ordem
    _context.Ordens.Add(ordem);
    await _context.SaveChangesAsync();

    // Processar redução de estoque
    var consumer = new OrderConfirmedConsumer(new EstoqueService(_context));
    await consumer.ProcessarPedidoAsync(ordem.ProdutoId, ordem.Quantidade);

    return CreatedAtAction(nameof(ObterOrdemPorId), new { id = ordem.Id }, ordem);
}


        // PUT: api/ordens/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarOrdem(int id, [FromBody] Ordem ordemAtualizada)
        {
            if (id != ordemAtualizada.Id)
                return BadRequest();

            var ordem = await _context.Ordens.FindAsync(id); // <-- corrigido
            if (ordem == null)
                return NotFound();

            ordem.ProdutoId = ordemAtualizada.ProdutoId;
            ordem.Quantidade = ordemAtualizada.Quantidade;
            ordem.Status = ordemAtualizada.Status;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/ordens/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarOrdem(int id)
        {
            var ordem = await _context.Ordens.FindAsync(id); // <-- corrigido
            if (ordem == null)
                return NotFound();

            _context.Ordens.Remove(ordem); // <-- corrigido
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
