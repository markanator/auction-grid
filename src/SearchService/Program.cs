/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using System.Net;
using Contracts;
using Meilisearch;
using Wolverine.ErrorHandling;
using Wolverine;
using Wolverine.RabbitMQ;
using Polly;
using Polly.Extensions.Http;
using SearchService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddHttpClient<AuctionServiceHttpClient>().AddPolicyHandler(GetPolicy());
builder.Services.AddSingleton(_ => new MeilisearchClient(
    builder.Configuration.GetValue("Meilisearch:Url", "http://localhost:7700"),
    builder.Configuration["Meilisearch:MasterKey"]));
builder.Services.AddSingleton<ISearchIndexService, AuctionSearchIndex>();
builder.Services.AddHostedService<SearchIndexInitializer>();
builder.Host.UseWolverine(opts =>
{
    opts.UseRabbitMq(factory =>
    {
        factory.HostName = builder.Configuration.GetValue("RabbitMq:Host", "localhost");
        factory.UserName = builder.Configuration.GetValue("RabbitMq:Username", "guest");
        factory.Password = builder.Configuration.GetValue("RabbitMq:Password", "guest");
    }).AutoProvision();

    // AutoMapper registers IMapper through an opaque factory lambda
    opts.CodeGeneration.AlwaysUseServiceLocationFor<AutoMapper.IMapper>();

    // Patches fail until the created message has been indexed, so every handler retries.
    opts.OnAnyException().RetryWithCooldown(Enumerable.Repeat(TimeSpan.FromSeconds(5), 5).ToArray());

    opts.PublishFaultEvents();
    opts.PublishMessage<Fault<AuctionCreated>>().ToRabbitExchange("auction-created-fault");

    opts.ListenToRabbitQueue("search-auction-created", q => q.BindExchange("auction-created"));
    opts.ListenToRabbitQueue("search-auction-updated", q => q.BindExchange("auction-updated"));
    opts.ListenToRabbitQueue("search-auction-deleted", q => q.BindExchange("auction-deleted"));
    opts.ListenToRabbitQueue("search-auction-finished", q => q.BindExchange("auction-finished"));
    opts.ListenToRabbitQueue("search-bid-placed", q => q.BindExchange("bid-placed"));
});

var app = builder.Build();

app.UseAuthorization();

app.MapControllers();

app.Run();

static IAsyncPolicy<HttpResponseMessage> GetPolicy() =>
  HttpPolicyExtensions
    .HandleTransientHttpError()
      .OrResult(msg => msg.StatusCode == HttpStatusCode.NotFound)
        .WaitAndRetryForeverAsync(_ => TimeSpan.FromSeconds(3));