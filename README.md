# Olive Branch Bakes

Windows Forms ordering and admin app for Olive Branch Bakes, a small-town Alabama bakery with three branches. Built by team **Short, Sweet & Simple** for CS3388 Object-Oriented Programming (Fall 2026).

## Branches

| Branch | Project | Namespace |
|---|---|---|
| Daphne | `Branches/Daphne` | `OliveBranchBakes.Branches.Daphne` |
| Rainbow City | `Branches/RainbowCity` | `OliveBranchBakes.Branches.RainbowCity` |
| Alexander City | `Branches/AlexanderCity` | `OliveBranchBakes.Branches.AlexanderCity` |

## Running

1. Open `OliveBranchBakes.sln` in Visual Studio 2022 or later, with the .NET 8 and .NET 10 SDKs installed.
2. Set **AdminConsole** as the startup project.
3. Build > Rebuild Solution, then press F5.

The app opens on the admin login. After you log in, the admin console shows one card per branch, and each branch asks for its own login before it opens. Logins are defined in `AdminConsole/Security/LoginDirectory.cs`.

## Documentation

- [Architecture and object-oriented design](Docs/Architecture-and-OOP-Design.md): solution layout, application flow, the login class hierarchy, how branches plug into the console, the Rainbow City branch design, design decisions, and known limitations.
