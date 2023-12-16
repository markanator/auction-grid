/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using MongoDB.Driver;
using MongoDB.Entities;
using SearchService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

var app = builder.Build();

app.UseAuthorization();

app.MapControllers();

await DB.InitAsync("SearchDb", MongoClientSettings
.FromConnectionString(builder.Configuration.GetConnectionString("MongoConnection")));

try
{
  await DbInitializer.InitDb(app);
}
catch (Exception e)
{
  Console.WriteLine(e?.Message);
}

app.Run();
