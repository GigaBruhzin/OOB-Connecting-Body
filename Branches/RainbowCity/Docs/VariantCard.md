# Variant Card – Olive Branch Bakes Phase 3

Diego Yamashitafuji · Repository: `obb-ordering-yamashitafuji-diego`

I chose my rules with the last three digits of my student ID. I am not writing the digits here, because the instructions say to use the labels instead of the ID.

| Card | My label | What it means |
|---|---|---|
| Seasonal item | **Pecan pie 9 inch** | $24.00. Customers can order it only for pickups from **November 1 to December 31**. The season dates are saved in the menu data, not in a form. |
| Operations rule | **O4 Custom cakes** | A custom decorated cake needs **72 hours** before pickup, and the message on the cake can be **40 characters or less**. The customer pays a **25% deposit** when they order and the **rest at pickup**. |
| Pricing rule | **P1 Baker's dozen** | For each cookie or muffin item, **every 13th one is free**. So 13 cost the same as 12, and 26 cost the same as 24. |

At the start of each video I will say: "My Variant Card is Pecan pie, O4 Custom cakes, and P1 Baker's dozen."

## Where each rule is in my code

| Rule | Data | Logic |
|---|---|---|
| Pecan pie season | `BakeryProduct` season properties and `IsInSeason()` | `MenuService` hides items that are out of season (3B) |
| O4 Custom cakes | `BakeryProduct.IsCustomCake`, `OrderItem.CakeMessage`, and the custom cake settings in `BakerySettings` | `SchedulingService` checks the 72 hours and the message length, and `PricingService` finds the deposit and balance (3C) |
| P1 Baker's dozen | `BakersDozenSize` and `BakersDozenCategories` in `BakerySettings` | `PricingService` (3C) |

## How I decided to read the rules

- I check the season with the **pickup date**, because that is the day the customer gets the pie.
- The Baker's Dozen counts **each item by itself**. 7 chocolate chip cookies and 6 oatmeal cookies do not make a free cookie.
- The deposit is **25% of the total with tax**, so the deposit and the balance always add up to the total.
