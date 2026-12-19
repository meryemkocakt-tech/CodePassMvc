# 🎟️ CodePass — Concert Ticketing Web App

CodePass is a concert ticketing platform built with **ASP.NET MVC 5** and **Entity Framework 6**.
Users browse upcoming concerts, pick their exact seats from a block-based seating map and go through a simulated checkout with a 3D Secure step. Every purchase becomes an order with a QR ticket. Admins manage concerts and follow sales from a dashboard, and a built-in chatbot answers common questions.

![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET_MVC-5.3-512BD4)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-6.5-68217A)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)

<!-- Add screenshots here, e.g.:
![Home page](docs/screenshots/home.png)
![Seat selection](docs/screenshots/seats.png)
![Admin dashboard](docs/screenshots/admin.png)
-->

## ✨ Features

| Area | What it does |
|---|---|
| **Concerts** | Home page and concert list of upcoming events with search and sorting; past concerts are hidden |
| **Seat selection** | A / B block seating map per concert, live availability and per-block pricing (max 10 seats per order) |
| **Checkout** | Card form with server-side validation (Luhn check, expiry, CVV) → 3D Secure code step → order |
| **Tickets** | Each order gets a unique code (e.g. `CP-7K2Q9M`) and a QR ticket; users see them under **My Orders** |
| **Accounts** | Register / login with PBKDF2-hashed passwords, profile, order history; User and Admin roles |
| **Admin panel** | Dashboard (revenue, sold tickets, occupancy, sales by artist, recent orders) and concert create / edit / delete with live preview |
| **CodePass Bot** | Chat widget that answers from the live concert list ("Is Sezen Aksu available?", "Upcoming concerts") |

> ⚠️ Payments are simulated. No payment provider is connected and card numbers are never stored; only the last 4 digits are saved on the order.

## 🏗️ How it works

```
CodePassMvc/
├── Controllers/   Home, SeatSelection, Payment, Account, Admin, Chat
├── Models/        Artist (concert), Seat, Order, OrderItem, User, CodePassContext
├── Filters/       AdminOnly – restricts /Admin to the Admin role
├── Migrations/    EF code-first migrations + seed data (32 starter concerts)
├── Views/         Razor views per controller, shared layout and chat widget
└── Content/       Site and admin styles
```

- **Single source of truth:** every page reads concerts and seats from the database, so a concert added in the admin panel shows up on the site immediately.
- **Seats are sold only when payment completes.** The cart lives in the session; abandoning checkout doesn't lock seats.
- **No double booking:** seats carry a `rowversion` column, so if two people pay for the same seat at the same moment, the second purchase fails safely and nothing is charged.
- **Security:** admin pages check the role, deletes go through POST with an anti-forgery token, users can't assign themselves a role at sign-up, and old plain-text passwords are re-hashed on the next login.

## 🚀 Getting started

**Requirements:** Windows, Visual Studio 2019/2022 with the *ASP.NET and web development* workload, SQL Server LocalDB (comes with Visual Studio).

1. Clone the repo and open `CodePassMvc.sln`.
2. Restore NuGet packages (right-click the solution → **Restore NuGet Packages**).
3. Press **F5**. On first run the app applies the migrations, creates the `CodePassDb` LocalDB database and seeds 32 concerts with their seats.

To make yourself an admin, register on the site and then run this in SQL Server Object Explorer:

```sql
UPDATE Users SET Role = 'Admin' WHERE Username = 'your-username';
```

Log out and back in, and **Admin Panel** appears in the user menu.

**Test checkout:** use card number `4242 4242 4242 4242`, any future expiry date, any 3-digit CVV and any 6-digit 3D Secure code.

## 👥 Team

Built as a university team project at Istanbul Kültür University.
Original team repository: [eesmaeroz/CodePassMvc](https://github.com/eesmaeroz/CodePassMvc)

<!-- List team members and GitHub profiles, e.g.:
- [Meryem Nur Koçak](https://github.com/meryemkocakt-tech)
-->
