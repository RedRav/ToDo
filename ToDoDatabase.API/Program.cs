using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Services;
using ToDoDatabase.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IToDoTaskRepository, MockToDoTaskRepository>();

//builder.Services.AddScoped<IToDoTaskRepository, ToDoTaskRepository>();
builder.Services.AddScoped<IToDoTaskService, ToDoTaskService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();
builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();