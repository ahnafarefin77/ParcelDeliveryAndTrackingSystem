# Parcel Delivery and Tracking System

**Course:** Object Oriented Programming - 2  
**Institution:** American International University-Bangladesh (AIUB)  
**Faculty:** Faculty of Science & Technology  
**Project Type:** Role-Based Desktop Parcel Bidding & Live Tracking Management System  
**Login Roles:** Admin, Company (Merchant), Rider, Customer (plus Guest Live Tracking)

---

## Project Overview

**Parcel Delivery and Tracking System** is a modern C# Windows Forms desktop application built with **.NET Framework** and **Microsoft SQL Server LocalDB** (`ParcelAutoDB`). It operates as an end-to-end courier booking, competitive rider bidding, and real-time parcel tracking platform.

When the application launches, it automatically initializes the `ParcelAutoDB` database, creates the required tables, seeds the four system roles, populates default demo accounts, and configures six major courier partners (**Pathao Courier**, **Steadfast Courier**, **RedX Delivery**, **Sundarban Courier**, **eCourier**, and **Paperfly**). Customers book deliveries with auto-generated 3-digit tracking codes, Riders place competitive fee bids, Companies review and approve/reject bids, and Admins monitor overall operations.

---

## System User Roles

* **Admin:** Oversees all system-wide shipments, monitors live KPI statistics (Total, In Progress, Delivered), refreshes records, and deletes parcels along with associated bids and logs.
* **Company (Merchant):** Filters parcels by courier partner, inspects assigned rider details and bid amounts, and approves (`Rider Assigned`) or rejects (`Bidding Open`) rider bids.
* **Rider:** Views open parcels with delivery address, weight tier, and payment method; submits delivery fee bids (`Bid Placed`); and updates final delivery statuses (`In Transit`, `Delivered`).
* **Customer:** Registers/logs in, books new parcels with courier, weight, and payment selections, receives an instant 3-digit Tracking ID, and monitors booked shipments.
* **Guest / Receiver:** Tracks real-time parcel status, courier partner, assigned rider, and delivery fee directly from the login portal using a 3-digit Tracking ID without needing an account.

---

## Main Features

### Admin Control Panel
* Real-time KPI summary cards (`Total Parcels`, `In Progress`, `Delivered`)
* Full system-wide parcel monitoring grid
* One-click list refresh and cascade parcel deletion

### Merchant / Company Dashboard
* Filter shipments by courier partner (`All Couriers` or specific partner)
* Live preview card showing selected rider name and offered fee (`BDT`)
* Accept Rider Bid (`Rider Assigned`) or Reject Rider Bid (`Bidding Open`)

### Rider Bidding & Delivery Panel
* View open parcel requests with address, weight category, and payment type
* Submit competitive delivery fee bids (`Bid Placed`)
* Update shipment lifecycle status (`Delivered`)

### Customer Booking & Guest Live Tracking
* Book deliveries with sender/receiver details, address, courier service, parcel weight (`Under 1 kg` to `10+ kg`), and payment method (`Cash on Delivery`, `bKash`, `Nagad`, `Rocket`)
* Automatic 3-digit unique Tracking ID generation
* Passwordless Guest Live Tracking mode from the main login screen
* Quick one-click role tabs (`Admin`, `Company`, `Rider`, `Customer`) on the login form for rapid demonstration

---

## Technology Stack

* **Language:** C#
* **Framework:** .NET Framework (Windows Forms)
* **Database:** Microsoft SQL Server LocalDB (`ParcelAutoDB`)
* **Data Access:** ADO.NET (`System.Data.SqlClient`)
* **UI Styling:** Custom Dark-Navy & Sky-Blue Theme Engine (`UITheme.cs`)
* **IDE:** Visual Studio 2022

---

## Folder Structure

```text
ParcelDeliveryAndTrackingSystem/
├── ParcelDeliveryAndTrackingSystem.sln
├── ParcelDeliveryAndTrackingSystem/
│   ├── Form1.cs & Form1.Designer.cs
│   ├── SignUpForm.cs & SignUpForm.Designer.cs
│   ├── AdminDashboard.cs & AdminDashboard.Designer.cs
│   ├── CompanyDashboard.cs & CompanyDashboard.Designer.cs
│   ├── RiderDashboard.cs & RiderDashboard.Designer.cs
│   ├── CustomerDashboard.cs & CustomerDashboard.Designer.cs
│   ├── UITheme.cs
│   ├── Program.cs
│   ├── App.config
│   └── DatabaseQueries.sql
└── README.md
```

---

## Database Design

The database (`ParcelAutoDB`) is structured around **6 normalized entities** with `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, and `DEFAULT` constraints:

1. **`UserRoles`** — Stores the 4 access levels (`Admin`, `Company`, `Rider`, `Customer`).
2. **`Users`** — Stores registered user credentials, full names, and role mappings.
3. **`CourierPartners`** — Stores the 6 supported courier companies, service areas, and base charges.
4. **`Parcels`** — Core shipment table tracking `TrackingID`, courier, sender/receiver, address, weight, payment method, bid fee, assigned rider, and status.
5. **`RiderBids`** — Records delivery fee bids submitted by riders for open parcels.
6. **`DeliveryStatusLogs`** — Tracks status transitions from booking (`Bidding Open`) to completion (`Delivered`).

---

## SQL Operations Covered

The included `DatabaseQueries.sql` script and application backend execute:
* Automatic database & table creation (`IF DB_ID('ParcelAutoDB') IS NULL`, `IF OBJECT_ID(...) IS NULL`)
* Role-based authentication & duplicate email registration checks
* Parameterized CRUD queries (`SELECT`, `INSERT`, `UPDATE`, `DELETE`) to prevent SQL injection
* Rider bid submission & merchant approval/rejection status workflows
* Live parcel lookup by 3-digit `TrackingID`

---

## Demo Accounts

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@gmail.com` | `123` |
| **Company** | `company@gmail.com` | `123` |
| **Rider** | `rider@gmail.com` | `123` |
| **Customer** | `customer@gmail.com` | `123` |

*(You can also click the quick role tabs at the top of the Login window to auto-fill these credentials, or register a brand-new account via **Create an Account / Sign Up**.)*

---

## Run Instructions

1. Clone or download this repository and open `ParcelDeliveryAndTrackingSystem.sln` in **Visual Studio 2022** on Windows.
2. Ensure **.NET Desktop Development** workload and **SQL Server Express LocalDB** are installed.
3. Press **`F5`** (or click **Start**) to build and run the project.
4. The application will automatically create `ParcelAutoDB`, configure all tables, and seed the demo users on startup.

---
