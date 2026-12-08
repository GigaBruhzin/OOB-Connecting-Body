# Olive Branch Bakes – Architecture and Object-Oriented Design

Team **Short, Sweet & Simple** · CS3388 Object-Oriented Programming · Fall 2026

This document describes how the `OliveBranchBakes` solution is organized and why its classes are designed the way they are. It covers the shared admin layer (logins and the admin console) and the Rainbow City branch in detail. Each team member documents the internals of their own branch in that branch's folder.

---

## 1. Solution overview

`OliveBranchBakes.sln` combines three Task 3D projects into one Windows Forms application. The admin console is the shell; each branch is a separate project that the console references.

```
OliveBranchBakes.sln
├── AdminConsole/                 OliveBranchBakes.exe (startup project)
│   ├── Program.cs                entry point → frmLogin
│   ├── frmLogin                  admin login (startup form)
│   ├── frmAdminConsole           one card per branch, Log Out, Exit
│   ├── frmBranchLogin            per-branch login dialog
│   ├── AppIcon.cs                loads the embedded app icon
│   ├── Security/
│   │   ├── LoginAccount.cs       LoginAccount, AdminAccount, BranchAccount
│   │   └── LoginDirectory.cs     the admin login and every branch login
│   └── Assets/OliveBranchBakes.ico
└── Branches/
    ├── Daphne/                   Daphne branch        (OliveBranchBakes.Branches.Daphne)
    ├── RainbowCity/              Rainbow City branch  (OliveBranchBakes.Branches.RainbowCity)
    └── AlexanderCity/            Alexander City branch (OliveBranchBakes.Branches.AlexanderCity)
```

| Project | Output | Target | Owner |
|---|---|---|---|
| AdminConsole | `OliveBranchBakes.exe` | net10.0-windows | Team |
| Daphne | `Daphne.dll` | net10.0-windows | Daphne branch owner |
| RainbowCity | `RainbowCity.dll` | net8.0-windows | Diego Yamashitafuji |
| AlexanderCity | `AlexanderCity.dll` | net8.0-windows | Alexander City branch owner |

### Namespaces

Every branch lives in its own namespace, `OliveBranchBakes.Branches.<BranchName>`, with sub-namespaces that match its folders (`.Forms`, `.Models`, `.Services`). Several branches have classes with the same name: `WelcomeForm`, `Customer`, `Order`, `OrderService`, `AdminConsoleForm`. The namespaces keep them apart, so the three projects were merged without renaming each other's classes. The admin layer uses the root namespace `OliveBranchBakes`, and its login classes use `OliveBranchBakes.Security`.

---

## 2. Application flow

```mermaid
flowchart LR
    A[Program.Main] --> B[frmLogin]
    B -- admin login OK --> C[frmAdminConsole]
    B -- wrong login --> B
    C -- branch button --> D[frmBranchLogin]
    D -- that branch's login --> E[Branch start form]
    D -- wrong / other branch's login --> D
    E -- Back to Console / close --> C
    C -- Log Out --> B
    C -- Exit --> F[App closes]
```

1. `Program.Main` runs `Application.Run(new frmLogin())`, so the admin login is the startup form.
2. `frmLogin` checks the credentials against `LoginDirectory.Admin`. On success it hides itself, opens `frmAdminConsole` and subscribes to the console's `FormClosed` event.
3. A branch button calls `OpenBranch(BranchAccount)`. That method shows `frmBranchLogin` as a modal dialog and opens the branch only if the dialog returns `DialogResult.OK`.
4. While a branch is open the console is hidden. An `Application.Idle` handler shows the console again once no branch window is visible.
5. **Log Out** sets `LoggedOut = true` and closes the console. `frmLogin` sees the flag in its `FormClosed` handler and shows itself again. Closing the console any other way closes the application.

---

## 3. Login model (`AdminConsole/Security`)

```mermaid
classDiagram
    class LoginAccount {
        <<abstract>>
        -string password
        +string Username
        +string Role*
        +Matches(username, password) bool
    }
    class AdminAccount {
        +string Role = "Administrator"
    }
    class BranchAccount {
        -Func~Form~ createStartForm
        +string BranchName
        +string Role = BranchName + " branch"
        +CreateStartForm() Form
    }
    class LoginDirectory {
        <<static>>
        +AdminAccount Admin
        +BranchAccount Daphne
        +BranchAccount RainbowCity
        +BranchAccount AlexanderCity
        +IReadOnlyList~BranchAccount~ Branches
        +FindBranch(username, password) BranchAccount?
    }
    LoginAccount <|-- AdminAccount
    LoginAccount <|-- BranchAccount
    LoginDirectory --> AdminAccount
    LoginDirectory --> BranchAccount
```

### 3.1 Abstraction: `LoginAccount`

`LoginAccount` is `abstract` because a login that is neither the admin login nor a branch login has no meaning in this system. The base class defines what all logins share:

- a `Username`
- a private password
- `Matches(username, password)`: the username is compared without case, the password with case (`StringComparison.Ordinal`)
- an abstract `Role` that each subclass must define

The constructor rejects a blank username or password with an `ArgumentException`, so every `LoginAccount` object is valid from the moment it is created.

### 3.2 Inheritance: `AdminAccount` and `BranchAccount`

Both subclasses get the username storage and the credential check from the base class. The comparison logic is written once.

- `AdminAccount` adds no new state. It exists so the type itself says "this login opens the console." It is `sealed` because nothing should specialize it further.
- `BranchAccount` adds a `BranchName` and a way to create that branch's start form. It is also `sealed`.

### 3.3 Polymorphism

- **Overriding.** `Role` is abstract in `LoginAccount` and overridden in each subclass. Code holding a `LoginAccount` reference gets "Administrator" or "Rainbow City branch" depending on the actual object.
- **Delegates.** Each `BranchAccount` stores a `Func<Form>` that points to its branch's static entry point (`RainbowCityBranch.CreateStartForm`, `DaphneBranch.CreateStartForm`, `AlexanderCityBranch.CreateStartForm`). `frmAdminConsole.OpenBranch` only calls `branch.CreateStartForm()`. The same call produces a different form for each branch, and the console contains no branch-specific code.
- **One form, any branch.** `frmBranchLogin` takes a `BranchAccount` in its constructor. The same dialog class serves all three branches. Its title and heading come from `branch.BranchName`.

### 3.4 Encapsulation

- `LoginAccount.password` is `private readonly`. No class can read it, including the subclasses; it can only be tested through `Matches`.
- `Username` and `BranchName` are get-only properties set in the constructor, so a login cannot be changed after it is created.
- `BranchAccount.createStartForm` is private. Callers can create the branch form but cannot replace how it is created.
- `frmAdminConsole.LoggedOut` is `public get; private set;`. `frmLogin` can read it, and only the console can set it.
- The forms never hold credentials. They pass what the user typed to the account objects and display the result.

### 3.5 Single source of truth: `LoginDirectory`

`LoginDirectory` is a static class that holds the one admin login and one login per branch. All credential data lives in this one file. `FindBranch` searches `Branches`, which lets `frmBranchLogin` give a specific message when someone types a different branch's valid login ("That login is for Daphne, not Rainbow City.").

| Login | Username |
|---|---|
| Admin console | `776271@faulkner.edu` |
| Daphne | `daphne` |
| Rainbow City | `rainbowcity` |
| Alexander City | `alexandercity` |

Passwords are hard-coded in `LoginDirectory.cs`, as the Phase 2 assignment allows. See [Known limitations](#7-known-limitations).

### 3.6 Separation of concerns

| Layer | Responsibility | Classes |
|---|---|---|
| Presentation | Read input, show errors, navigate | `frmLogin`, `frmBranchLogin`, `frmAdminConsole` |
| Domain | Credential rules, what a login opens | `LoginAccount`, `AdminAccount`, `BranchAccount` |
| Data | Where the logins come from | `LoginDirectory` |

Because the forms depend only on the account classes, the login data could be moved to a file or database by changing `LoginDirectory`, without touching any form.

---

## 4. Branch integration contract

Each branch project exposes one public static class with one method:

```csharp
public static class RainbowCityBranch
{
    public static Form CreateStartForm();
}
```

The console never creates a branch's internal forms directly. This keeps every branch's forms, models and services internal to its own project, and it means a branch can change its internals without breaking the console. Each branch's start form also has a `UseAsBranch()` method. It puts the branch name in the title bar and turns the branch's Exit button into **Back to Console**.

**Icons.** The app icon (`Assets/OliveBranchBakes.ico`) is set as the project's `ApplicationIcon`, which is what Windows shows on the exe and the desktop shortcut. It is also an embedded resource that `AppIcon.ApplyTo(form)` loads onto `frmLogin`, `frmBranchLogin` and `frmAdminConsole`. Rainbow City embeds its own `Assets/RainbowCity.ico`, loaded by `BranchIcon.Load()`. Because the icons are embedded resources, they load no matter which folder the exe runs from.

---

## 5. Rainbow City branch

Owner: Diego Yamashitafuji · Variant Card: **Pecan pie** (seasonal, Nov 1–Dec 31), **O4 Custom cakes** (72-hour lead time, 40-character message, 25% deposit), **P1 Baker's dozen** (every 13th cookie or muffin per item is free). Tax rate 8.5%.

```
Branches/RainbowCity/
├── RainbowCityBranch.cs      entry point used by the console
├── BranchIcon.cs
├── Forms/                    WelcomeForm, CustomerOrderForm, OrderSummaryForm, CustomerAccountForm, ...
├── Models/                   Customer, AccountCustomer, GuestCustomer, BakeryProduct, BakeryMenu,
│                             OrderItem, Order, ShoppingCart, PriceQuote, BakerySettings, Enums
└── Services/                 AppServices, DataStore, MenuService, PricingService, SchedulingService,
    │                         OrderService, AccountService, PasswordHasher, SeedData
    └── Rules/                IPricingRule, PricingRule, BakersDozenRule, OperationsRule, CustomCakeRule
```

### 5.1 Customers: inheritance with validated properties

```mermaid
classDiagram
    class Customer {
        -string firstName
        -string lastName
        -string phone
        -string email
        +FirstName / LastName / Phone / Email
        +FullName
        +PhoneDisplay
    }
    class AccountCustomer {
        +int AccountId
        +string PasswordHash
        +string PasswordSalt
        +DateTime CreatedOn
    }
    class GuestCustomer
    Customer <|-- AccountCustomer
    Customer <|-- GuestCustomer
```

- `Customer` keeps its fields private and validates in the property setters. Names are required and limited to 40 characters. Phone numbers are normalized to 10 digits, so "(334) 555-0123" and "334.555.0123" are stored the same way. Email is checked with a regular expression. An invalid value throws an `ArgumentException` with a message the form can show directly.
- `AccountCustomer` adds account data. It stores only a salted hash of the password (`PasswordHasher`), never the password itself.
- `GuestCustomer` adds nothing. It exists so an order can say what kind of customer placed it, and code can tell the two apart by type.
- Both subclasses call `: base(...)` so the validation in `Customer` always runs.

### 5.2 Business rules: interface → abstract class → concrete rule

```mermaid
classDiagram
    class IPricingRule {
        <<interface>>
        +string Name
        +GetDiscount(lines, settings) decimal
    }
    class PricingRule {
        <<abstract>>
        +ToString() string
    }
    class BakersDozenRule
    class OperationsRule {
        <<abstract>>
        +string Name*
        +AppliesTo(lines)* bool
        +GetLeadTimeHours(settings)* int
        +GetLeadTimeMessage(settings) string
        +CheckLines(lines, settings) List~string~
        +GetDepositRate(settings) decimal
        +ToString() string
    }
    class CustomCakeRule
    IPricingRule <|.. PricingRule
    PricingRule <|-- BakersDozenRule
    OperationsRule <|-- CustomCakeRule
    PricingService --> IPricingRule
    PricingService --> OperationsRule
    SchedulingService --> OperationsRule
```

- `IPricingRule` is the contract: anything that can take money off a cart. `PricingService` keeps a `List<IPricingRule>` and asks each rule for its discount. It does not know which rules exist.
- `PricingRule` is an abstract class that implements the interface and overrides `ToString()` to return the rule's `Name`. `BakersDozenRule` overrides `GetDiscount`. Each line is counted separately, and integer division gives the number of free units.
- `OperationsRule` mixes **abstract** members (`Name`, `AppliesTo`, `GetLeadTimeHours`), which every rule must define, with **virtual** members that have sensible defaults (`CheckLines` returns no problems, `GetDepositRate` returns 0). `CustomCakeRule` overrides only what it needs: 72-hour lead time, message-length check, 25% deposit.
- `SchedulingService` loops over `operationsRules.Where(r => r.AppliesTo(items))`. A new rule is a new class added to that list. The services themselves don't change, which is the open/closed principle.
- The numbers (72 hours, 40 characters, 25%, 13, 8.5%) are stored in `BakerySettings`, not in the rule classes. Changing a business number is a data change, not a code change.

### 5.3 Other models

- **`ToString()` overrides.** `BakeryProduct`, `OrderItem`, `Order`, `PricingRule` and `OperationsRule` override `ToString()`. List boxes and debugging output show "Pecan pie 9 inch (Pies) $24.00" instead of the type name.
- **`BakeryMenu : IEnumerable<BakeryProduct>`** wraps a private `List<BakeryProduct>`. Callers can `foreach` over the menu and use an indexer, but they cannot replace the list.
- **`BakeryProduct.IsInSeason(DateTime)`** puts the seasonal rule on the product itself. `MenuService` hides out-of-season items based on the **pickup date**.
- **`ShoppingCart`** and **`Order`** own their item lists, so other code changes them only through their methods.
- **Enums** (`ProductCategory`, `OrderStatus`, `FulfillmentType`, …) replace magic strings, so the compiler catches typos.

### 5.4 Services

| Service | Responsibility |
|---|---|
| `AppServices` | Holds the single shared `DataStore`, loaded once when the branch opens |
| `DataStore` | Reads and writes `menu.json`, `customers.json`, `orders.json`, `settings.json` |
| `MenuService` | Menu queries, including the seasonal filter |
| `PricingService` | Subtotal, discounts, tax, deposit and balance |
| `SchedulingService` | Pickup-time and lead-time checks |
| `OrderService` | Places orders and looks up order history by `AccountId` |
| `AccountService` | Account creation and sign-in |
| `PasswordHasher` | Salted password hashing and verification |

Forms call services, and services use models. No form reads or writes a file directly.

---

## 6. Design decisions

| # | Decision | Reason |
|---|---|---|
| D1 | One solution, one project per branch | Each owner keeps their own project and history. The console references the branches instead of copying their code. |
| D2 | Namespace per branch (`OliveBranchBakes.Branches.<Name>`) | Lets duplicate class names coexist after the merge. |
| D3 | One static `CreateStartForm()` entry point per branch | The console depends on one method per branch, not on branch internals. |
| D4 | Abstract `LoginAccount` with `sealed` subclasses | Shared credential logic written once; the class hierarchy is closed on purpose. |
| D5 | `BranchAccount` holds a `Func<Form>` | Removes branch-specific `if`/`switch` code from the console; adding a branch means adding one line in `LoginDirectory`. |
| D6 | All logins in `LoginDirectory` | One place to change credentials; easy to replace with file or database storage later. |
| D7 | `frmBranchLogin` is constructed with a `BranchAccount` | One reusable dialog instead of three copies. |
| D8 | Log Out communicates through `LoggedOut` + `FormClosed` | The console does not need a reference back to the login form. |
| D9 | Icons embedded as resources | Icons load from any install folder and from the desktop shortcut. |
| D10 | Rainbow City rules behind `IPricingRule` / `OperationsRule` | New variant rules plug in without changing `PricingService` or `SchedulingService`. |
| D11 | Business numbers in `BakerySettings` | Rules are configurable data, not hard-coded constants. |

---

## 7. Known limitations

- **Hard-coded credentials.** Admin and branch passwords are stored in plain text in `LoginDirectory.cs`. This is acceptable for the course project only. A production version would store salted hashes, for example by reusing Rainbow City's `PasswordHasher`.
- **No lockout.** Failed login attempts are not counted or limited.
- **Mixed target frameworks.** AdminConsole and Daphne target .NET 10; RainbowCity and AlexanderCity target .NET 8. The solution builds, but every project should target the same framework.
- **Branch entry points are a convention.** Each branch has a `CreateStartForm()` method because the team agreed on it, not because the compiler requires it.
- **Branch styles differ.** Each branch keeps its owner's own visual design; only the console and login forms use the shared theme.
- **Rainbow City `Administrator`** still has a plain `Password` property from an earlier phase. It is not used by the console login.

## 8. Planned improvements

1. Move credentials to a `logins.json` file containing hashed passwords. Load it in `LoginDirectory` and verify with `PasswordHasher.Verify`.
2. Add an `IBranch` interface (`Name`, `Icon`, `CreateStartForm()`) that every branch implements, and register branches in a list instead of in fixed properties.
3. Add a lockout after several failed attempts, and log login events.
4. Move all projects to one target framework and one shared theme class.
5. Add a unit test project for `LoginAccount.Matches`, `BakersDozenRule`, `CustomCakeRule` and `PricingService`.
6. Use custom exception types (for example `InvalidOrderException`) in the services instead of general `ArgumentException`s.
