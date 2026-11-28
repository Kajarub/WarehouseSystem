using WarehouseSystem.Middleware;
using WarehouseSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Rejestracja serwisu w kontenerze DI (IoC):
// gdy kontroler poprosi o IProductsService, dostanie obiekt ProductsService.
// Singleton, bo dane trzymamy w pamięci RAM przez cały czas działania aplikacji.
builder.Services.AddSingleton<IProductsService, ProductsService>();

var app = builder.Build();

// Globalna obsługa błędów – middleware przechwytuje wyjątki z całej aplikacji
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
