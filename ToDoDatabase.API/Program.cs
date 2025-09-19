using Dapper;
using FluentMigrator.Runner;
using ToDoDatabase.API.Helper;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Services;
using ToDoDatabase.Data;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Migrations;
using ToDoDatabase.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();
builder.Services.AddControllers();

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL")
    ?? throw new ArgumentNullException("PostgreSQL connection string is not configured");
builder.Services.AddScoped<IToDoTaskRepository>(_ => new PgToDoTaskRepository(connectionString));
builder.Services.AddScoped<IToDoListRepository>(_ => new ToDoListRepository(connectionString));
builder.Services.AddScoped<IToDoGroupRepository>(_ => new ToDoGroupRepository(connectionString));

builder.Services.AddScoped<IToDoTaskService, ToDoTaskService>();
builder.Services.AddScoped<IToDoListService, ToDoListService>();
builder.Services.AddScoped<IToDoGroupService, ToDoGroupService>();

builder.Services.AddFluentMigratorCore()
    .ConfigureRunner(rb => rb
        .AddPostgres()
        .WithGlobalConnectionString(connectionString)
        .ScanIn(typeof(InitialMigration).Assembly).For.Migrations()
    )
    .AddLogging(lb => lb.AddFluentMigratorConsole());

SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
SqlMapper.AddTypeHandler(new DayOfWeekListHandler());
SqlMapper.AddTypeHandler(new CategoryTypeHandler());

var app = builder.Build();

Database.EnsureDatabase(connectionString, "todo_db");
//app.RollbackAllMigrations();
app.Migrate();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();