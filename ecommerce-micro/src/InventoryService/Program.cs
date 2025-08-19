using InventoryService.Data;
using InventoryService.Services;
using InventoryService.Messaging; 
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração do DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("InventoryDB")); // Ou troque para SQL Server/PostgreSQL se quiser

// Registrando serviços
builder.Services.AddScoped<EstoqueService>();
builder.Services.AddScoped<OrderConfirmedConsumer>(); // <-- adicionado

// Adiciona suporte a controllers
builder.Services.AddControllers();

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware do Swagger (somente em desenvolvimento)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware padrão
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers(); // Mapeia os controllers para rotas

app.Run();
