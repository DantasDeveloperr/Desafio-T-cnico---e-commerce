using InventoryService.Data;
using InventoryService.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace InventoryService.Services
{
    public class EstoqueService
    {
        private readonly AppDbContext _context;

        public EstoqueService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Produto?> ObterProdutoPorIdAsync(int id)
        {
            return await _context.Produtos.FindAsync(id);
        }

        public async Task AdicionarProdutoAsync(Produto produto)
        {
            _context.Produtos.Update(produto); // Atualiza quantidade ou informações
            await _context.SaveChangesAsync();
        }
    }
}
