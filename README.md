
# ParcelTrack: Parcel Delivery and Tracking System

A Windows Forms desktop application for booking, bidding on, delivering and tracking parcels. Built as an OOP2 final project.

## Features

| Role | What they can do |
| --- | --- |
| Customer | Book a parcel, choose courier, weight and payment method, see history and delivery progress |
| Rider | Place a bid on an open parcel, update delivery status after approval |
| Company | Accept or reject rider bids, filter parcels by courier |
| Admin | View, refresh and delete parcels |
| Guest | Track a parcel by tracking ID without signing in |

The login screen also links to account registration.

## Delivery flow

```mermaid
flowchart LR
    A[Bidding Open] --> B[Bid Placed]
    B -->|Accepted| C[Rider Assigned]
    B -->|Rejected| A
    C --> D[Picked Up]
    D --> E[In Transit]
    E --> F[Delivered]
```

## Tech stack

- C# Windows Forms, .NET Framework 4.7.2
- SQL Server LocalDB
- ADO.NET with parameterized queries for user input

## Getting started

### Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload
- .NET Framework 4.7.2 developer pack
- SQL Server Express LocalDB

### Run

```bash
git clone https://github.com/ahnafarefin77/ParcelDeliveryAndTrackingSystem.git
```

1. Open `ParcelDeliveryAndTrackingSystem.slnx` in Visual Studio. If your version cannot open `.slnx` files, open the `.csproj` file instead.
2. Press **F5**.

The app creates the `ParcelAutoDB` database, its tables and the demo accounts automatically. No SQL script needs to be run.

### Demo accounts

| Role | Email | Password |
| --- | --- | --- |
| Admin | admin@gmail.com | 123 |
| Company | company@gmail.com | 123 |
| Rider | rider@gmail.com | 123 |
| Customer | customer@gmail.com | 123 |

These are for local testing only.

## Database

The connection string is `Form1.connStr` in `Form1.cs`.

| Table | Columns |
| --- | --- |
| Users | UserID, FullName, Email, Password, Role |
| Parcels | ParcelID, TrackingID, CompanyName, CustomerName, Address, Status, BidAmount, RiderName, PaymentMethod, ParcelWeight, CreatedAt |

`DatabaseQueries.sql` is a reference script for an extended design with more tables and foreign keys. The application currently uses only `Users` and `Parcels`.

## Project structure

| File | Purpose |
| --- | --- |
| `Program.cs` | Entry point |
| `Form1.cs` | Login, guest tracking, database setup |
| `SignUpForm.cs` | Registration |
| `CustomerDashboard.cs` | Booking, history, tracking |
| `RiderDashboard.cs` | Bidding and status updates |
| `CompanyDashboard.cs` | Bid approval and courier filter |
| `AdminDashboard.cs` | Parcel management |
| `UITheme.cs` | Shared styling and custom controls |
| `CodeViewer.cs` | Right-click a main control to view its source code |

## Known limitations

- Passwords are stored as plain text. They should be salted and hashed.
- Anyone can register as Admin.
- Customers can see all customers' parcels.
- Tracking IDs are random three-digit numbers and can repeat.
- The company can accept or reject a bid without checking that the status is still `Bid Placed`.
- Riders are identified by a typed name, not by their account.
