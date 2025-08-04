using CodeFirstRelation.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PatikaSecondDbContext>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

