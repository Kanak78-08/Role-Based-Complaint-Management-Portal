# Complaint Management System - TCIL

A Web Forms application built with C# .NET for managing complaints at Telecommunications Consultants India Limited.

## Features

- Welcome page with User Login and Admin Login options
- Admin authentication (Username: admin, Password: admin000)
- Complaints management page with comprehensive table view
- Database integration with SQL Server

## Setup Instructions

### 1. Database Setup
- Open SQL Server Management Studio (SSMS)
- Run the script in `Database/Schema.sql` to create the database and tables

### 2. Connection String
- Update the connection string in `web.config` if your SQL Server instance is different
- Default connection: `Data Source=localhost;Initial Catalog=ComplaintManagementDB;Integrated Security=True;`

### 3. Logo Path
- Ensure the logo file exists at: `C:\Users\DELL\Downloads\tcil.png`
- Or update the image path in all `.aspx` files

### 4. Run the Application
- Open the project in Visual Studio
- Build the solution
- Run the application (F5)

## Pages

1. **Default.aspx** - Welcome page with login options
2. **AdminLogin.aspx** - Admin authentication page
3. **Complaints.aspx** - Main complaints management page with table view

## Database Schema

The `Complaints` table includes:
- ComplaintId (Primary Key)
- CaseNo
- Description
- UserDetails
- LogDate
- Time
- AssignedTo
- Resolution
- ActionTaken
- Status
- CreatedDate

## Admin Credentials

- Username: `admin`
- Password: `admin000`

