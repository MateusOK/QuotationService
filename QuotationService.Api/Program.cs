using QuotationService.Api.Utils;
using QuotationService.Application.UseCase;
using QuotationService.Domain.Repositories;
using QuotationService.Infrastructure.Data;
using QuotationService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddScoped<IQuotationRepository, QuotationRepository>();
builder.Services.AddScoped<CreateQuotationUseCase>();
builder.Services.AddScoped<UpdateQuotationUseCase>();
builder.Services.AddScoped<GetQuotationUseCase>();
builder.Services.AddScoped<DeleteQuotationUseCase>();
builder.Services.AddScoped<GetAllQuotationUseCase>();

builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandler>();

app.MapControllers();

app.Run();