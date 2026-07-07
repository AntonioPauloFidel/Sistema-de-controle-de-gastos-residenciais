using System.Text.Json.Serialization;
using ExpenseControl.Api.Data;
using ExpenseControl.Api.Middleware;
using ExpenseControl.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Configuração de serviços
// ---------------------------------------------------------------------------

// Banco de dados SQLite: o arquivo é criado na primeira execução (ver bloco de
// EnsureCreated mais abaixo) e persiste em disco entre reinicializações da
// aplicação, atendendo ao requisito de persistência de dados do desafio.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=db_gastos.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Injeção de dependência dos serviços de regra de negócio (um por área do domínio).
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ISummaryService, SummaryService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializa enums como texto (ex.: "Receita"/"Despesa") em vez de números,
        // deixando o contrato da API mais legível para o front-end.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS: permite que o front-end React (rodando em porta diferente da API)
// consuma os endpoints durante o desenvolvimento.
const string corsPolicyName = "FrontendPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicyName, policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173", // Vite dev server (padrão)
                "http://localhost:3000"  // fallback, caso a porta seja alterada
              )
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Garante que o banco de dados e as tabelas existam antes da aplicação começar
// a atender requisições. Como não usamos migrations neste desafio, o schema é
// criado diretamente a partir do modelo mapeado em AppDbContext.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---------------------------------------------------------------------------
// Pipeline HTTP
// ---------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware customizado que converte exceções de domínio em respostas HTTP
// consistentes (404 para "não encontrado", 400 para violação de regra de negócio).
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors(corsPolicyName);
app.UseAuthorization();
app.MapControllers();

app.Run();
