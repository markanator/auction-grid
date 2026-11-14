using BidService;
using Contracts;
using Wolverine;
using Wolverine.RabbitMQ;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using MongoDB.Driver;
using MongoDB.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Host.UseWolverine(opts =>
{
    opts.UseRabbitMq(factory =>
    {
        factory.HostName = builder.Configuration.GetValue("RabbitMq:Host", "localhost");
        factory.UserName = builder.Configuration.GetValue("RabbitMq:Username", "guest");
        factory.Password = builder.Configuration.GetValue("RabbitMq:Password", "guest");
    }).AutoProvision();

    opts.PublishFaultEvents();

    opts.PublishMessage<BidPlaced>().ToRabbitExchange("bid-placed");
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

builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();
// Configure the HTTP request pipeline.
app.UseAuthorization();

app.MapControllers();

await DB.InitAsync("BidDb", MongoClientSettings.FromConnectionString(builder.Configuration.GetConnectionString("BidDbConnection")));

app.Run();
