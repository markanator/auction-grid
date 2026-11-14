/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using AuctionService;
using AuctionService.Data;
using Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Add DbContext using PostgreSQL provider
builder.Services.AddDbContext<AuctionDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
  );
// Add AutoMapper
builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());
builder.Host.UseWolverine(opts =>
{
    var rabbit = opts.UseRabbitMq(factory =>
    {
        factory.HostName = builder.Configuration.GetValue("RabbitMq:Host", "localhost");
        factory.UserName = builder.Configuration.GetValue("RabbitMq:Username", "guest");
        factory.Password = builder.Configuration.GetValue("RabbitMq:Password", "guest");
    });
    rabbit.AutoProvision();

    opts.PersistMessagesWithPostgresql(
        builder.Configuration.GetConnectionString("DefaultConnection")!, "wolverine");
    opts.UseEntityFrameworkCoreTransactions();
    opts.Policies.UseDurableLocalQueues();
    opts.Policies.UseDurableOutboxOnAllSendingEndpoints();
    opts.Policies.UseDurableInboxOnAllListeners();

    opts.PublishMessage<AuctionCreated>().ToRabbitExchange("auction-created");
    opts.PublishMessage<AuctionUpdated>().ToRabbitExchange("auction-updated");
    opts.PublishMessage<AuctionDeleted>().ToRabbitExchange("auction-deleted");

    opts.ListenToRabbitQueue("auction-bid-placed", q => q.BindExchange("bid-placed"));
    opts.ListenToRabbitQueue("auction-auction-finished", q => q.BindExchange("auction-finished"));
    opts.ListenToRabbitQueue("auction-auction-created-fault", q => q.BindExchange("auction-created-fault"));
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

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

try
{
    DbInitializer.InitDb(app);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

app.Run();
