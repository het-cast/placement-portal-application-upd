# 🎓 Placement Portal

A web-based Placement Management System built using ASP.NET MVC, layered architecture, and clean coding standards to streamline job applications, student resume tracking, and placement team workflows.

---

## 📌 Table of Contents

- [About the Project](#about-the-project)
- [Tech Stack](#tech-stack)
- [Features](#features)
- [Folder Structure](#folder-structure)
- [Getting Started](#getting-started)
- [Screenshots](#screenshots)
- [Conventions & Best Practices](#conventions--best-practices)
- [Future Improvements](#future-improvements)

---

## 📖 About the Project

**Placement Portal** serves as a bridge between students and recruiters. It simplifies the placement process by enabling:

- Students to view job listings and apply with their resume.
- TPOs (Training and Placement Officers) to track applications and manage listings.
- Admins to oversee and control system-level configurations.

---

## 🛠 Tech Stack

| Layer    | Technology                    |
| -------- | ----------------------------- |
| Frontend | ASP.NET MVC Razor Views       |
| Backend  | ASP.NET Core Web Application  |
| BLL/DAL  | Layered Architecture (3-tier) |
| Database | SQL Server                    |
| Styling  | Bootstrap 5 + Custom CSS      |
| Others   | Entity Framework Core, LINQ   |

---

## ✅ Features

### 🟩 Student Side

- Register and login
- View and apply to job listings
- Preview and download uploaded resumes
- View personal job application history

### 🟧 TPO Side

- View and manage all job applications
- Filter, paginate, and view application details
- Download student resumes

### 🟥 Admin Side _(Coming Soon)_

- Manage roles, permissions
- Manage application statuses

---

## 📁 Folder Structure

PlacementPortal/
│
├── PlacementPortal.Web/ # MVC Presentation Layer
├── PlacementPortal.BLL/ # Business Logic Layer
├── PlacementPortal.DAL/ # Data Access Layer + EF Models
│ └── ViewModels/ # DTOs and custom view models
├── PlacementPortal.Data/ # DB context, migrations
├── wwwroot/ # Static assets (resumes, CSS, JS)
└── README.md # This file

---

## 🚀 Getting Started

### 🟫 Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or full version)
- Visual Studio 2022 (Recommended)

### 🟫 Clone the Repository

```bash
git clone https://github.com/YourUserName/PlacementPortal.git
cd PlacementPortal
```

🟫 Setup Database
Update connection string in appsettings.json

Open Package Manager Console and run:

bash
Copy
Edit
Update-Database

🟫 Run the Project
bash
Copy
Edit
dotnet build
dotnet run
