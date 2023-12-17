/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Contracts;
using MassTransit;

namespace AuctionService.Consumers;

public class AuctionCreatedFaultConsumer : IConsumer<Fault<AuctionCreated>>
{
  public async Task Consume(ConsumeContext<Fault<AuctionCreated>> context)
  {
    Console.WriteLine("---> Consuming faulty created auction event");
    var exception = context.Message.Exceptions.First();
    if (exception.ExceptionType is "System.ArgumentException")
    {
      context.Message.Message.Model = "Foobar";
      await context.Publish(context.Message.Message);
    }
    else
    {
      Console.WriteLine($"---> Exception: {exception.Message}");
    }
  }
}
