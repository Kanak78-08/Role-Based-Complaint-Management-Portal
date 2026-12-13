# Role-Based Complaint Management Portal

A web-based Complaint Management System developed using C# and ASP.NET Web Forms to digitize complaint registration, tracking, and management.

## Project Overview

The application provides separate interfaces for users, administrators, and managers, helping organize complaint-related activities through a centralized platform.

## Key Features

- **User Management:** User registration, login, and dashboard functionality.
- **Complaint Registration:** Submit and manage complaints digitally.
- **Complaint Tracking:** View complaint records and their current status.
- **Admin Dashboard:** Manage complaints and administrative activities.
- **Manager Dashboard:** Access manager-specific complaint management functionality.
- **Form Validation:** Input validation and CAPTCHA functionality.
- **Database Integration:** Store and manage complaint records using SQL Server.

## Technology Stack

- **Programming Language:** C#
- **Framework:** ASP.NET Web Forms (.NET Framework 4.8)
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET
- **Frontend:** HTML, CSS, JavaScript, ASP.NET Web Forms
- **Development Tools:** Visual Studio, SQL Server Management Studio (SSMS)
- **Additional:** SMTP email services (if enabled and implemented)

## Application Modules

| Module | Description |
|---|---|
| User | Registration, login, dashboard and complaint submission |
| Admin | Complaint management and administrative operations |
| Manager | Manager dashboard and complaint updates |

## Project Structure

- `Admin/` – Administrative pages and management functionality.
- `User/` – User registration, login and complaint-related pages.
- `Manager/` – Manager dashboard and complaint update functionality.
- `Shared/` – Common security, validation and helper classes.
- `Styles/` – Application stylesheets.
- `Images/` – Application images and assets.
- `CaptchaHandler.ashx` – CAPTCHA request handler.
- `Default.aspx` – Application landing page.

## Installation and Setup

### Prerequisites

- Windows
- Visual Studio with ASP.NET Web Forms support
- .NET Framework 4.8
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Setup Instructions

1. Clone the repository:

   `git clone https://github.com/Kanak78-08/Role-Based-Complaint-Management-Portal.git`

2. Open `ComplaintManagement.sln` in Visual Studio.

3. Configure the SQL Server connection string in the application configuration file.

4. Create the required database and tables using the database schema scripts available in the project, if included.

5. Configure SMTP settings if email functionality is enabled.

6. Build and run the application using Visual Studio.

## Security Notes

- Never store production credentials directly in source code.
- Configure database and SMTP credentials securely.
- Remove development and diagnostic pages before deployment.
- Use HTTPS and appropriate authentication controls in production.

## Author

**Kanak Choudhary**

GitHub: https://github.com/Kanak78-08

LinkedIn: https://www.linkedin.com/in/kanak-choudhary/
