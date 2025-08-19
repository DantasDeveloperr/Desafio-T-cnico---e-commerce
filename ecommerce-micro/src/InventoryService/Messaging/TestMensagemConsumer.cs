using MassTransit;
using System;
using System.Threading.Tasks;

namespace InventoryService.Messaging
{
    public class TestMensagemConsumer : IConsumer<TestMensagem>
    {
        public Task Consume(ConsumeContext<TestMensagem> context)
        {
            Console.WriteLine($"Mensagem recebida: {context.Message.Conteudo}");
            return Task.CompletedTask;
        }
    }
}
