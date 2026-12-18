# 🧩 SOLID Principles & Top Design Patterns in C#

Small, runnable C# examples of the design patterns you meet most often in real .NET code, written with SOLID in mind.
Run the console app and pick an example from the menu.

## 📚 Examples

| # | Pattern | Example | Folder |
|---|---|---|---|
| 1 | Singleton | Number generator: eager vs lazy initialization | `singleton/ex1` |
| 2 | Singleton | Thread-safe number generator | `singleton/ex1` |
| 3 | Singleton | File logger | `singleton/ex2` |
| 4 | Factory | Spaceship: Simple Factory & Factory Method | `factory/ex` |
| 5 | Builder | User builder (fluent construction) | `builder/ex` |
| 6 | Adapter | Rectangle adapter | `adapter/ex2` |
| 7 | State | Media player states | `statePattern/ex1` |
| 8 | Strategy | Shipping cost calculation | `strategyPattern/ex1` |
| 9 | Strategy | Shipping cost with Dependency Injection | `strategyPattern/ex1` |
| 10 | Strategy | Shipping cost with `IEnumerable<IStrategy>` + DI | `strategyPattern/ex1` |

## 💡 When to use what

- **Singleton**: exactly one shared instance (in ASP.NET Core, prefer registering a service as a singleton in DI)
- **Factory**: callers shouldn't know which concrete class to `new`
- **Builder**: objects with many optional parts, built in readable steps
- **Adapter**: make an existing or 3rd-party API fit the interface your code expects
- **State**: behavior changes with state. Replaces large `switch` statements
- **Strategy**: swap an algorithm at runtime. Combined with DI it follows the Open/Closed principle

## 🚀 Run

```bash
git clone https://github.com/remondaraafat/SOLID-Principles-and-Top-Design-Patterns.git
cd SOLID-Principles-and-Top-Design-Patterns
dotnet run
```

Requires the **.NET 10 SDK**.

See also: [decorator-design-pattern](https://github.com/remondaraafat/decorator-design-pattern) and the patterns used in a real app in [Star-Wars-Fleet-Intel](https://github.com/remondaraafat/Star-Wars-Fleet-Intel) (Facade, Chain of Responsibility, Strategy, Decorator).
