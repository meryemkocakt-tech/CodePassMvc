# 🎟️ CodePass — Concert Ticketing Platform

CodePass is a full concert ticketing web app built with **ASP.NET MVC 5** and **Entity Framework 6**.
Fans browse upcoming concerts, pick their exact seats on a live seating map, pay through a simulated 3D Secure checkout and get a QR e-ticket. Admins manage concerts, follow sales and manage user roles from a dashboard. The whole site works in **Turkish and English** and in **light and dark mode**.

![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET_MVC-5.3-512BD4)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-6.5-68217A)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![Languages](https://img.shields.io/badge/UI-TR%20%7C%20EN-800020)

<!-- SCREENSHOTS -->

## ✨ Features

### For fans
- **Discover concerts:** the home page highlights the next show; the concerts page has search, city filters and sorting by date, name or price.
- **Pick your own seat:** a stage-facing seating map (Block A and Block B) shows free and taken seats live. Up to 10 seats per order.
- **Checkout:** card form with server-side validation (Luhn check, expiry, CVV), then a 3D Secure code step.
- **E-tickets:** every order gets a unique code (e.g. `CP-7K2Q9M`) and a QR ticket, listed under **My tickets** (upcoming and past).
- **Chat assistant:** answers questions like "Is Sezen Aksu playing?" or "Upcoming concerts" using live concert data.
- **Turkish / English** and **light / dark mode**, switchable from the top bar and remembered across visits.

### For admins
- **Dashboard:** revenue, sold tickets and occupancy, sales by artist, upcoming concerts and recent orders.
- **Concerts:** create, edit and delete concerts with a live preview. Seats are generated automatically; concerts with sold tickets can't be deleted.
- **Users:** promote or demote admins in one click.

> ⚠️ Payments are simulated. No payment provider is connected and card numbers are never stored; only the last 4 digits are saved on the order.

## 🏗️ Under the hood

| | |
|---|---|
| **Single source of truth** | Every page reads concerts and seats from the database, so a concert added in the admin panel shows up on the site immediately. |
| **No double booking** | Seats are sold only when payment completes, and each seat has a `rowversion` column. If two people pay for the same seat at the same moment, the second purchase fails safely and nothing is charged. |
| **Security** | PBKDF2-hashed passwords (old plain-text ones are upgraded on next login), role-checked admin routes, anti-forgery tokens on every state-changing form, and users can't assign themselves a role at sign-up. |
| **Localization** | The chosen language is stored in a cookie and every page, validation message and chatbot reply is rendered server-side in that language (`Helpers/Lang.cs`). |
| **Theming** | One stylesheet (`Content/codepass.css`) with light and dark color tokens; dark mode is applied before first paint, so pages never flash white. |
| **Zero-setup database** | On startup the app applies EF code-first migrations and seeds 32 concerts with their seats. |

```
CodePassMvc/
├── Controllers/   Home, SeatSelection, Payment, Account, Admin, Chat
├── Models/        Artist (concert), Seat, Order, OrderItem, User, CodePassContext
├── Helpers/       Lang — Turkish / English text, dates and prices
├── Filters/       AdminOnly — restricts /Admin to the Admin role
├── Migrations/    EF code-first migrations + seed data
├── Views/         Razor views; shared layout and concert card
└── Content/       codepass.css (site theme), admin.css (admin panel)
```

## 🚀 Getting started

**Requirements:** Windows, Visual Studio 2022 with the *ASP.NET and web development* workload (it includes SQL Server LocalDB).

1. Clone the repo and open `CodePassMvc.sln`.
2. Right-click the solution → **Restore NuGet Packages**.
3. Press **F5**. The first run creates the `CodePassDb` LocalDB database, applies the migrations and adds 32 concerts.
4. **Sign up.** The first account on a fresh database becomes the **admin**; open **Admin panel** from the user menu. You can promote other users from **Admin panel → Users**.

**Test checkout:** card `4242 4242 4242 4242`, any future expiry date, any 3-digit CVV and any 6-digit 3D Secure code.

<details>
<summary><b>Running on an Apple Silicon Mac (Parallels)</b></summary>

Windows on Apple Silicon is ARM64, and LocalDB's `(localdb)\MSSQLLocalDB` address doesn't work from ARM64 processes. The app detects this and connects through LocalDB's named pipe automatically (`LocalDbConnection` in `Models/CodePassContext.cs`), so no config change is needed. Keep the project on the Windows disk (e.g. `C:\Users\you\source\repos`) rather than a shared Mac folder.
</details>

## 👥 Team

Built as a university team project at **Istanbul Kültür University**.

- Esma Eröz — [eesmaeroz](https://github.com/eesmaeroz)
- Melisa Zeynep Sarıgüzel — [MelisaZS](https://github.com/MelisaZS)
- Meryem Nur Koçak — [meryemkocakt-tech](https://github.com/meryemkocakt-tech)
- Güray Tahan — [guraytahan](https://github.com/guraytahan)

Original team repository: [eesmaeroz/CodePassMvc](https://github.com/eesmaeroz/CodePassMvc)
