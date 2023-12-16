/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using System.Net;
using MassTransit;
using MongoDB.Driver;
using MongoDB.Entities;
using Polly;
using Polly.Extensions.Http;
using SearchService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddHttpClient<AuctionServiceHttpClient>().AddPolicyHandler(GetPolicy());
builder.Services.AddMassTransit(x =>
{
  x.UsingRabbitMq((context, cfg) =>
  {
    // configures endpoints with defaults
    cfg.ConfigureEndpoints(context);
  });
});


await DB.InitAsync("SearchDb", MongoClientSettings
.FromConnectionString(builder.Configuration.GetConnectionString("MongoConnection")));

var app = builder.Build();

app.UseAuthorization();

app.MapControllers();

// NON-PRODUCTION ONLY: Initialize the database with some sample data
app.Lifetime.ApplicationStarted.Register(async () =>
{
  try
  {
    await DbInitializer.InitDb(app);
  }
  catch (Exception e)
  {
    Console.WriteLine(e?.Message);
  }
});

app.Run();

static IAsyncPolicy<HttpResponseMessage> GetPolicy() =>
  HttpPolicyExtensions
    .HandleTransientHttpError()
      .OrResult(msg => msg.StatusCode == HttpStatusCode.NotFound)
        .WaitAndRetryForeverAsync(_ => TimeSpan.FromSeconds(3));