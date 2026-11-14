using BidService;
using Contracts;
using Dapper;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Npgsql;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured");

DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddControllers();

builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddScoped<IAuctionRepository, AuctionRepository>();
builder.Services.AddScoped<IBidRepository, BidRepository>();

builder.Services.AddSingleton<IMapper>(new Mapper(MappingConfig.Create()));

builder.Host.UseWolverine(opts =>
{
    opts.UseRabbitMq(factory =>
    {
        factory.HostName = builder.Configuration.GetValue("RabbitMq:Host", "localhost");
        factory.UserName = builder.Configuration.GetValue("RabbitMq:Username", "guest");
        factory.Password = builder.Configuration.GetValue("RabbitMq:Password", "guest");
        factory.Port = builder.Configuration.GetValue("RabbitMq:Port", 5672);
    }).AutoProvision();

    opts.PersistMessagesWithPostgresql(connectionString, "wolverine");
    opts.Policies.UseDurableLocalQueues();
    opts.Policies.UseDurableOutboxOnAllSendingEndpoints();
    opts.Policies.UseDurableInboxOnAllListeners();

    opts.PublishFaultEvents();

    opts.PublishMessage<BidPlaced>().ToRabbitExchange("bid-placed");
    opts.PublishMessage<AuctionFinished>().ToRabbitExchange("auction-finished");
    opts.PublishMessage<Fault<AuctionCreated>>().ToRabbitExchange("auction-created-fault");

    opts.ListenToRabbitQueue("bids-auction-created", q => q.BindExchange("auction-created"));
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["IdentityServiceUrl"];
    // only for development
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters.ValidateAudience = false;
    options.TokenValidationParameters.NameClaimType = "username";
});

await DatabaseInitializer.EnsureAsync(connectionString);

var app = builder.Build();
// Configure the HTTP request pipeline.
app.UseAuthorization();

app.MapControllers();

app.Run();
