using Contracts;
using Wolverine;

namespace AuctionService;

public static class AuctionCreatedFaultHandler
{
    public static AuctionCreated? Handle(Fault<AuctionCreated> fault)
    {
        Console.WriteLine("--> Consuming faulty creation");

        if (fault.Exception.Type == "System.ArgumentException")
        {
            fault.Message.Model = "FooBar";
            return fault.Message;
        }

        Console.WriteLine("Not an argument exception - update error dashboard somewhere");
        return null;
    }
}
