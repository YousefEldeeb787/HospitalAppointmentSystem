# Hospital Appointment System

A comprehensive ASP.NET Core MVC web application for managing hospital operations, including patient records, doctor information, medical services, and contact messaging.

 Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Database Setup](#database-setup)
- [Project Structure](#project-structure)
- [Usage](#usage)
- [API Endpoints](#api-endpoints)
- [Models](#models)
- [Contributing](#contributing)
- [License](#license)

---

Features

### Patient Management
- Add, view, update, and delete patient records
- Store patient information including name, age, gender, phone number, and medical history
- Track patient contact details and medical profiles

### Doctor Management
- Manage doctor profiles with specializations and contact information
- Associate doctors with hospital services
- Maintain doctor availability and credentials

### Service Management
- Create and manage hospital services
- Define service names, descriptions, and pricing
- Link services to doctors and patients
- Track service usage and patient access

### Contact Messages
- Receive and manage contact inquiries from visitors
- Store message details with sender information
- Track message status and responses

### Dashboard
- View system statistics and analytics
- Monitor key metrics across patients, doctors, and services
- Real-time overview of hospital operations

---

##  Technology Stack

- **Framework:** ASP.NET Core MVC (.NET 9)
- **Language:** C# 13.0
- **Database:** SQL Server
- **ORM:** Entity Framework Core 9.0.9
- **Frontend:** Razor Views, HTML5, CSS3, Bootstrap
- **Tools:** Visual Studio 2022

---

##  Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- [SQL Server 2019](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or later
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (recommended)
- Git

---

## Project Structure

```
HospitalAppointmentSystem/
Controllers/
 HomeController.cs
 PatientsController.cs
 DoctorsController.cs
 ServicesController.cs
 ContactMessagesController.cs
 DashboardController.cs
Models/
 Patient.cs
Doctor.cs
 Service.cs
 ContactMessage.cs
 DashboardViewModel.cs
Views/
 Patients/
 Doctors/
 Services/
ContactMessages/
 Dashboard/
 Shared/
Data/
 ApplicationDbContext.cs
Migrations/
 (EF Core Migration files)
 wwwroot/
     css/
     site.css
 Program.cs
```

---


### Running the Application

#### Visual Studio
1. Press **F5** or click the **Play** button
2. Application opens at `https://localhost:7xxx`



**Yousef Eldeeb**
- GitHub: [@YousefEldeeb787](https://github.com/YousefEldeeb787)

---


For support, open an issue on [GitHub Issues](https://github.com/YousefEldeeb787/HospitalAppointmentSystem/issues).

---

**Last Updated:** September 2025
