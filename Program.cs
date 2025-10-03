using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Adiciona Controllers
builder.Services.AddControllers();

// Configura o CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost",
        policy =>
        {
            policy.WithOrigins("http://127.0.0.1:5500") // origem do seu frontend
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Middleware para erros em dev
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Usa HTTPS redirection
app.UseHttpsRedirection();

// Usa CORS antes do Authorization
app.UseCors("AllowLocalhost");

app.UseAuthorization();

// Mapeia controllers
app.MapControllers();

app.Run();
