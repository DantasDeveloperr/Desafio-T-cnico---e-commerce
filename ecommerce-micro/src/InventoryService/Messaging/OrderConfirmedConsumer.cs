using InventoryService.Services;
using System.Threading.Tasks;

namespace InventoryService.Messaging
{
    public class OrderConfirmedConsumer
    {
        private readonly EstoqueService _estoqueService;

        public OrderConfirmedConsumer(EstoqueService estoqueService)
        {
            _estoqueService = estoqueService;
        }

        public async Task ProcessarPedidoAsync(int produtoId, int quantidade)
        {
            var produto = await _estoqueService.ObterProdutoPorIdAsync(produtoId);
            if (produto != null)
            {
                produto.Quantidade -= quantidade;
                await _estoqueService.AdicionarProdutoAsync(produto);
            }
        }
    }
}
