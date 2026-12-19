# 🎟️ CodePass — Concert Ticketing Web App

CodePass is a concert ticketing platform built with **ASP.NET MVC 5** and **Entity Framework 6**.
Users can browse upcoming concerts, pick their exact seat from a block-based seating map, add tickets to a cart and go through a simulated checkout with a 3D Secure step. An admin panel handles concert management, and a built-in chatbot answers common questions.

![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET_MVC-5.3-512BD4)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-6.5-68217A)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

<!-- Add screenshots here, e.g.:
![Home page](docs/screenshots/home.png)
![Seat selection](docs/screenshots/seats.png)
-->

## ✨ Features

| Area | What it does |
|---|---|
| **Concert listing** | Home page and concert list with artist, date, venue and poster |
| **Search** | Search over concerts and artists |
| **Seat selection** | Block / row / seat map (A, B, C… blocks) with availability and per-seat pricing |
| **Cart** | Session-based cart with a mini cart widget |
| **Checkout** | Payment form → simulated 3D Secure verification → success / fail pages |
| **Accounts** | Register, login, profile, order history and settings, with User / Admin roles |
| **Admin panel** | Dashboard plus create, list and delete concerts |
| **CodePass Bot** | Rule-based chat widget for upcoming concerts, artist availability and how to buy tickets |

> ⚠️ Payments are simulated for demo purposes. No real payment provider is connected.

## 🏗️ Architecture

Classic MVC layout:

```
CodePassMvc/
├── Controllers/   Home, Concert, SeatSelection, Cart, Payment, Account, Admin, Search, Chat
├── Models/        Concert, Artist, Seat, CartItem, User, CodePassContext (EF DbContext)
├── Views/         Razor views per controller + shared layout and chat widget
├── Content/       Bootstrap and custom styles (Site.css, seat.css)
└── Scripts/       jQuery, validation, Bootstrap
```

- **Data:** Entity Framework 6 with `CodePassContext` on SQL Server LocalDB (`CodePassDb`)
- **State:** cart and login info are kept in the ASP.NET session
- **UI:** Razor views with Bootstrap

## 🚀 Getting started

**Requirements:** Windows, Visual Studio 2019/2022 with the *ASP.NET and web development* workload, SQL Server LocalDB (comes with Visual Studio).

1. Clone the repo
   ```bash
   git clone https://github.com/meryemkocakt-tech/CodePassMvc.git
   ```
2. Open `CodePassMvc.sln` in Visual Studio.
3. Restore NuGet packages (right-click the solution → **Restore NuGet Packages**).
4. Check the connection string in `Web.config` (default: `(LocalDb)\MSSQLLocalDB`, database `CodePassDb`).
5. Press **F5** to run with IIS Express. The database is created on first run.

## 👥 Team

Built as a university team project at Istanbul Kültür University.
Original team repository: [eesmaeroz/CodePassMvc](https://github.com/eesmaeroz/CodePassMvc)

<!-- List team members and GitHub profiles, e.g.:
- [Meryem Nur Koçak](https://github.com/meryemkocakt-tech)
-->
