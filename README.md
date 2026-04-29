# Hospital Appointment System

A comprehensive ASP.NET Core MVC web application for managing hospital operations, including patient records, doctor information, medical services, and contact messaging.

## ?? Table of Contents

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

## ? Features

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

## ?? Technology Stack

- **Framework:** ASP.NET Core MVC (.NET 9)
- **Language:** C# 13.0
- **Database:** SQL Server
- **ORM:** Entity Framework Core 9.0.9
- **Frontend:** Razor Views, HTML5, CSS3, Bootstrap
- **Tools:** Visual Studio 2022

---

## ?? Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- [SQL Server 2019](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or later
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (recommended)
- Git

---

## ?? Installation

### 1. Clone the Repository
```bash
git clone https://github.com/YousefEldeeb787/HospitalAppointmentSystem.git
cd HospitalAppointmentSystem
```

### 2. Open in Visual Studio
```bash
start HospitalAppointmentSystem.sln
```

### 3. Restore NuGet Packages
```bash
dotnet restore
```

### 4. Configure Connection String
Edit `appsettings.json` and update the SQL Server connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=HospitalAppointmentSystem;Trusted_Connection=true;"
  }
}
```

---

## ?? Database Setup

### Apply Migrations
Run the following commands in the Package Manager Console:

```powershell
Add-Migration InitialCreate
Update-Database
```

Or using the .NET CLI:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## ?? Project Structure

```
HospitalAppointmentSystem/
??? Controllers/
?   ??? HomeController.cs
?   ??? PatientsController.cs
?   ??? DoctorsController.cs
?   ??? ServicesController.cs
?   ??? ContactMessagesController.cs
?   ??? DashboardController.cs
??? Models/
?   ??? Patient.cs
?   ??? Doctor.cs
?   ??? Service.cs
?   ??? ContactMessage.cs
?   ??? DashboardViewModel.cs
??? Views/
?   ??? Patients/
?   ??? Doctors/
?   ??? Services/
?   ??? ContactMessages/
?   ??? Dashboard/
?   ??? Shared/
??? Data/
?   ??? ApplicationDbContext.cs
??? Migrations/
?   ??? (EF Core Migration files)
??? wwwroot/
?   ??? css/
?       ??? site.css
??? Program.cs
```

---

## ?? Usage

### Running the Application

#### Visual Studio
1. Press **F5** or click the **Play** button
2. Application opens at `https://localhost:7xxx`

#### Command Line
```bash
dotnet run
```

### Navigating the Application

- **Home Page:** `/` - Welcome page and system overview
- **Patients:** `/Patients` - Manage patient records
- **Doctors:** `/Doctors` - Manage doctor profiles
- **Services:** `/Services` - Manage hospital services
- **Contact Messages:** `/ContactMessages` - View contact inquiries
- **Dashboard:** `/Dashboard` - View system analytics

---

## ?? API Endpoints

### Patients
- `GET /Patients` - List all patients
- `GET /Patients/Details/{id}` - View patient details
- `GET /Patients/Create` - Create new patient form
- `POST /Patients/Create` - Save new patient
- `GET /Patients/Edit/{id}` - Edit patient form
- `POST /Patients/Edit/{id}` - Update patient
- `GET /Patients/Delete/{id}` - Delete confirmation
- `POST /Patients/Delete/{id}` - Confirm delete

### Doctors
- `GET /Doctors` - List all doctors
- `GET /Doctors/Details/{id}` - View doctor details
- `GET /Doctors/Create` - Create new doctor form
- `POST /Doctors/Create` - Save new doctor
- `GET /Doctors/Edit/{id}` - Edit doctor form
- `POST /Doctors/Edit/{id}` - Update doctor
- `GET /Doctors/Delete/{id}` - Delete confirmation
- `POST /Doctors/Delete/{id}` - Confirm delete

### Services
- `GET /Services` - List all services
- `GET /Services/Details/{id}` - View service details
- `GET /Services/Create` - Create new service form
- `POST /Services/Create` - Save new service
- `GET /Services/Edit/{id}` - Edit service form
- `POST /Services/Edit/{id}` - Update service
- `GET /Services/Delete/{id}` - Delete confirmation
- `POST /Services/Delete/{id}` - Confirm delete

### Contact Messages
- `GET /ContactMessages` - List all messages
- `GET /ContactMessages/Details/{id}` - View message details
- `GET /ContactMessages/Create` - Create new message form
- `POST /ContactMessages/Create` - Save new message
- `GET /ContactMessages/Edit/{id}` - Edit message form
- `POST /ContactMessages/Edit/{id}` - Update message
- `GET /ContactMessages/Delete/{id}` - Delete confirmation
- `POST /ContactMessages/Delete/{id}` - Confirm delete

### Dashboard
- `GET /Dashboard` - View system statistics and analytics

---

## ?? Models

### Patient
```csharp
public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string PhoneNumber { get; set; }
    public string MedicalHistory { get; set; }
}
```

### Doctor
```csharp
public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Specialization { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
}
```

### Service
```csharp
public class Service
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; }
}
```

### ContactMessage
```csharp
public class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Message { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

---

## ?? Contributing

Contributions are welcome! To contribute:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## ?? License

This project is open source and available under the MIT License.

---

## ?? Author

**Yousef Eldeeb**
- GitHub: [@YousefEldeeb787](https://github.com/YousefEldeeb787)

---

## ?? Support

For support, open an issue on [GitHub Issues](https://github.com/YousefEldeeb787/HospitalAppointmentSystem/issues).

---

**Last Updated:** September 2025
