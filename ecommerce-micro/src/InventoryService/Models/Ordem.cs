namespace InventoryService.Models
{
    public enum StatusOrdem
    {
        Pendente,
        Confirmada,
        Cancelada
    }

    public class Ordem
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }   // Relaciona à tabela Produtos
        public int Quantidade { get; set; }
        public StatusOrdem Status { get; set; } = StatusOrdem.Pendente;
    }
}
