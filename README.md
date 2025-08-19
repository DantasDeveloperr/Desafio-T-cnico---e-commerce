 
Desafio Técnico – InventoryService

Tecnologias usadas: C#, ASP.NET Core, Entity Framework Core, InMemory Database, RabbitMQ (para mensageria), Swagger.
Funcionalidades implementadas:
CRUD completo de ordens (OrdensController)
Serviço de estoque (EstoqueService) integrado ao banco
Consumo de eventos de confirmação de pedidos via OrderConfirmedConsumer
Enumeração para status de pedido (StatusOrdem)
Configuração de Swagger para documentação da API
Pontos fortes:
Estrutura modular e organizada
Uso correto de DI (Dependency Injection)
Conformidade com padrões REST
Integração com mensageria (RabbitMQ) para atualização de estoque
Observações:
Banco em memória usado para testes, facilmente substituível por SQL Server/PostgreSQL
Código preparado para expansão e escalabilidade
Pequenas correções de namespaces e referências foram necessárias
Resumo: Desafio técnico completo e funcional, demonstra compreensão sólida de ASP.NET Core, EF Core e padrões de serviço em aplicações distribuídas.

Ultima observação importante, sim esse código foi escrito por minha própria pessoa junto com IA as duvidas que tive e alguns problemas na construção e no 
desenvolvimento do desafio foram "sanadas" com a IA e vocês verão o rastro da IA por todo o código.
