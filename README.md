# Human Resource Management System (HRMS)

A comprehensive HR Management System (HRMS) built using .NET 9.0 Core and Entity Framework.

## Features

### User Authentication & Authorization
- **HR Manager**: Full access to employee management, leave approval, attendance tracking, and reporting.
- **Employee**: Access to personal dashboard, clock in/out, view attendance history, and submit leave requests.

### Employee Management (HR Only)
- Add, edit, and remove employees.
- Manage job titles, departments, salaries, and statuses.
- Automatic Leave Balance initialization for new employees (10 Sick Days, 15 Vacation Days).

### Attendance Tracking
- Employees can Clock In and Clock Out.
- System prevents double clock-ins or clocking out without clocking in.
- Tracks total hours worked per day.
- HR Managers can view full attendance history.

### Leave Management
- Employees can submit Sick or Vacation leave requests.
- System validates leave dates for overlaps and sufficient balance.
- HR Managers can Approve or Reject requests.
- Leave balances are automatically deducted upon approval.

### Reporting
- Generate reports for Attendance, Leave Usage, and Employee Overview.
- Export reports to **Excel** and **PDF**.

## Setup Instructions

1.  **Prerequisites**:
    - .NET 9.0 SDK
    - SQL Server (LocalDB or Standard)

2.  **Configuration**:
    - Update `appsettings.json` with your connection string if needed. Default is:
      `"Server=DESKTOP-OI7KVCP;Database=HRMSDB;Trusted_Connection=True;Encrypt=false;"`

3.  **Database Setup**:
    - Run Entity Framework Migrations to create the database:
      ```powershell
      dotnet ef database update
      ```
    - The application will automatically seed Roles (HRManager, Employee) and a default Admin user on first run.

4.  **Running the Application**:
    ```powershell
    dotnet run
    ```
    - Navigate to `https://localhost:5001` (or the port shown in console).

5.  **Default Admin Credentials**:
    - **Email**: `admin@hrms.com`
    - **Password**: `Admin@123`

## Technology Stack
- **Framework**: .NET 9.0 ASP.NET MVC
- **ORM**: Entity Framework Core
- **Database**: SQL Server
- **Authentication**: ASP.NET Core Identity
- **Reporting**: ClosedXML (Excel), iText7 (PDF)
- **UI**: Bootstrap 5
