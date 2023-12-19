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
using SearchService.Consumers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddHttpClient<AuctionServiceHttpClient>().AddPolicyHandler(GetPolicy());
builder.Services.AddMassTransit(x =>
{
  // automatically register consumers from this assembly
  x.AddConsumersFromNamespaceContaining<AuctionCreatedConsumer>();
  // prefix endpoint names with "search"
  x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("search", false));
  x.UsingRabbitMq((context, cfg) =>
  {
    cfg.ReceiveEndpoint("search-auction-created", e =>
    {
      e.UseMessageRetry(r => r.Interval(3, 5));
      e.ConfigureConsumer<AuctionCreatedConsumer>(context);
    });
    cfg.Host(builder.Configuration["RabbitMq:Host"], "/", host =>
        {
          host.Username(builder.Configuration.GetValue("RabbitMq:Username", "guest"));
          host.Password(builder.Configuration.GetValue("RabbitMq:Password", "guest"));
        });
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