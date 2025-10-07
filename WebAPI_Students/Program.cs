using StudentApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();      // Needed for minimal APIs

builder.Services.AddSwaggerGen();               // Add this

builder.Services.AddSingleton<IStudentRepository, StudentRepository>();  // Register repo

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())

{

    app.UseSwagger();             // Enable middleware

    app.UseSwaggerUI();          // Enable Swagger UI

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
