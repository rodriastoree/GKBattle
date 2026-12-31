using GKBattle.DataAccess;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDataAccess(builder.Configuration);
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
        options.AddPolicy("FrontendDevelopment", policy =>
            policy.WithOrigins("http://127.0.0.1:5173", "http://localhost:5173")
                .WithMethods("GET")));
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
if (app.Environment.IsDevelopment())
{
    app.UseCors("FrontendDevelopment");
}

app.MapControllers();

app.Run();

public partial class Program { }
