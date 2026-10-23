using System;
using DesignPatterns.Adapter.RectangleAdapter;
using DesignPatterns.Builder.UserBuilder;
using DesignPatterns.Factory.SpaceShipFactory;
using DesignPatterns.Singleton.NumberGenerator;
using DesignPatterns.Singleton.NumberGeneratorThreadSafe;
using DesignPatterns.Singleton.FileLogger;
using DesignPatterns.StatePattern.PlayerState;
using DesignPatterns.StrategyPattern.CalculateShippingCost;
using DesignPatterns.StrategyPattern.CalculateShippingCost_UseDI;
using DesignPatterns.StrategyPattern.CalculateShippingCost_IEnumerable_UseDI;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("    SOLID Principles and Top Design Patterns      ");
        Console.WriteLine("==================================================");
        Console.WriteLine("1.  Singleton - Number Generator (Eager & Lazy)");
        Console.WriteLine("2.  Singleton - Number Generator (Thread-Safe)");
        Console.WriteLine("3.  Singleton - File Logger");
        Console.WriteLine("4.  Factory - SpaceShip Simple Factory & Factory Method");
        Console.WriteLine("5.  Builder - User Builder");
        Console.WriteLine("6.  Adapter - Rectangle Adapter");
        Console.WriteLine("7.  State Pattern - Media Player");
        Console.WriteLine("8.  Strategy Pattern - Shipping Cost Calculation");
        Console.WriteLine("9.  Strategy Pattern - Shipping Cost with DI");
        Console.WriteLine("10. Strategy Pattern - Shipping Cost with IEnumerable & DI");
        Console.WriteLine("A.  Run All Examples");
        Console.WriteLine("==================================================");
        Console.Write("Enter your choice (1-10 or A to run all, Enter defaults to All): ");

        string? choice = Console.ReadLine()?.Trim().ToUpper();

        switch (choice)
        {
            case "1":
                RunHeader("Singleton: Number Generator");
                NumberGenerator.Run();
                break;
            case "2":
                RunHeader("Singleton: Number Generator (Thread-Safe)");
                NumberGeneratorThreadSafe.Run();
                break;
            case "3":
                RunHeader("Singleton: File Logger");
                FileLogger.Run();
                break;
            case "4":
                RunHeader("Factory: SpaceShip Factory");
                SpaceShipFactory.Run();
                break;
            case "5":
                RunHeader("Builder: User Builder");
                UserBuilderExample.Run();
                break;
            case "6":
                RunHeader("Adapter: Rectangle Adapter");
                RectangleAdapter.Run();
                break;
            case "7":
                RunHeader("State Pattern: Media Player");
                PlayerState.Run();
                break;
            case "8":
                RunHeader("Strategy Pattern: Shipping Cost");
                CalculateShippingCostStrategy.Run();
                break;
            case "9":
                RunHeader("Strategy Pattern: Shipping Cost with DI");
                CalculateShippingCostStrategyDI.Run();
                break;
            case "10":
                RunHeader("Strategy Pattern: Shipping Cost with IEnumerable & DI");
                CalculateShippingCostStrategyIEnumerableDI.Run();
                break;
            case "A":
            default:
                RunAll();
                break;
        }
    }

    private static void RunAll()
    {
        RunHeader("1. Singleton: Number Generator");
        NumberGenerator.Run();

        RunHeader("2. Singleton: Number Generator (Thread-Safe)");
        NumberGeneratorThreadSafe.Run();

        RunHeader("3. Singleton: File Logger");
        FileLogger.Run();

        RunHeader("4. Factory: SpaceShip Factory");
        SpaceShipFactory.Run();

        RunHeader("5. Builder: User Builder");
        UserBuilderExample.Run();

        RunHeader("6. Adapter: Rectangle Adapter");
        RectangleAdapter.Run();

        RunHeader("7. State Pattern: Media Player");
        PlayerState.Run();

        RunHeader("8. Strategy Pattern: Shipping Cost");
        CalculateShippingCostStrategy.Run();

        RunHeader("9. Strategy Pattern: Shipping Cost with DI");
        CalculateShippingCostStrategyDI.Run();

        RunHeader("10. Strategy Pattern: Shipping Cost with IEnumerable & DI");
        CalculateShippingCostStrategyIEnumerableDI.Run();

        Console.WriteLine("\n==================================================");
        Console.WriteLine("         All Examples Completed Successfully!     ");
        Console.WriteLine("==================================================");
    }

    private static void RunHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($" >>> {title} <<< ");
        Console.WriteLine("--------------------------------------------------");
    }
}
