# Assignment Approval System

A role-based academic workflow application built with **ASP.NET Core MVC (.NET 8)**. The system manages assignment submission, teacher review, HOD final approval, notifications, and user-role administration through separate dashboards.

This project was developed as a practical portfolio project to demonstrate ASP.NET Core MVC architecture, Entity Framework Core, SQL Server, ASP.NET Core Identity, role-based authorization, file uploads, and responsive UI development.

## Project Workflow

```text
Student submits an assignment
            ↓
Assigned Teacher reviews it
       ↙             ↘
   Rejected        Approved
                         ↓
                 HOD final review
                  ↙           ↘
              Rejected      Approved
                         ↓
              Student receives status updates
```

## User Roles

### Student

- Registers through ASP.NET Core Identity
- Receives the Student role automatically
- Selects a teacher while submitting an assignment
- Uploads an assignment file with a title and description
- Views submitted assignments and their review status
- Receives notifications after teacher and HOD actions

### Teacher

- Views assignments specifically assigned to them
- Opens assignment details and uploaded files
- Approves or rejects submissions
- Adds review remarks
- Sends approved assignments to the HOD workflow
- Triggers notifications for students and HOD users

### HOD

- Views assignments approved by teachers
- Performs final approval or rejection
- Adds final remarks
- Updates the final assignment status
- Notifies the student about the final decision

### Admin

- Views application statistics
- Lists registered users and their roles
- Assigns Student, Teacher, HOD, or Admin roles
- Locks and unlocks user accounts
- Applies soft-delete status to users

## Main Features

- ASP.NET Core Identity authentication
- Role-based authorization
- Four role-specific dashboards
- Student-to-Teacher assignment allocation
- Assignment file upload
- Teacher review with remarks
- HOD final approval workflow
- Assignment status tracking
- In-app notifications
- Mark-all-notifications-as-read option
- Admin user and role management
- Account lock and unlock support
- Soft-delete field for users
- Dashboard statistics with animated counters
- Responsive Bootstrap interface
- Dark-mode preference stored in local storage
- Entity Framework Core Code First migrations

## Technology Stack

| Area | Technologies |
|---|---|
| Framework | ASP.NET Core MVC, .NET 8 |
| Language | C# |
| Architecture | Model-View-Controller (MVC) |
| Authentication | ASP.NET Core Identity |
| Authorization | Role-based authorization |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server / SQL Server Express |
| Frontend | Razor Views, HTML5, CSS3, Bootstrap 5, JavaScript |
| UI Features | Bootstrap Icons, gradients, glass-style cards, dark mode, animated counters |
| Development Environment | Visual Studio 2022 |

## Database Structure

The application uses the standard ASP.NET Core Identity tables together with two main custom entities:

### Assignments

Stores the assignment title, description, uploaded file path, student, assigned teacher, teacher review, HOD review, remarks, status, and timestamps.

### Notifications

Stores user-specific notifications, titles, messages, read status, and creation timestamps.

## Project Structure

```text
AssignmentApprovalProject/
├── Areas/
│   └── Identity/Pages/Account/       # Login and registration pages
├── Controllers/
│   ├── AdminUsersController.cs
│   ├── DashboardController.cs
│   ├── HodAssignmentsController.cs
│   ├── NotificationsController.cs
│   ├── StudentAssignmentsController.cs
│   └── TeacherAssignmentsController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DbSeeder.cs
├── Enums/
│   └── AssignmentStatus.cs
├── Migrations/                       # EF Core migrations
├── Models/
│   ├── ApplicationUser.cs
│   ├── Assignment.cs
│   └── Notification.cs
├── ViewModels/
├── Views/
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── uploads/assignments/
├── Program.cs
├── appsettings.json
└── AssignmentApprovalProject.csproj
```

## 📸 Project Screenshots

### Home Page
![Assignment Approval System Home](docs/screenshots/home.png)

### Student Dashboard
![Student Dashboard](docs/screenshots/student-dashboard.png)

### Student Assignments
![Student Assignments](docs/screenshots/student-assignments.png)

### Teacher Dashboard
![Teacher Dashboard](docs/screenshots/teacher-dashboard.png)

### HOD Dashboard
![HOD Dashboard](docs/screenshots/hod-dashboard.png)

### Admin Dashboard
![Admin Dashboard](docs/screenshots/admin-dashboard.png)

### User Management
![Admin User Management](docs/screenshots/admin-user-management.png)

### Assignment Review
![Assignment Review](docs/screenshots/assignment-review.png)

## Prerequisites

Install the following before running the project:

- Visual Studio 2022
- **ASP.NET and web development** workload
- .NET 8 SDK
- SQL Server Express or SQL Server
- SQL Server Management Studio, optional

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Bushr-Afridi7/Assignment-Approval-System.git
cd Assignment-Approval-System
```

### 2. Open the solution

Open the following file in Visual Studio 2022:

```text
AssignmentApprovalProject.sln
```

### 3. Configure the database connection

Update `AssignmentApprovalProject/appsettings.json` according to your SQL Server instance.

Example for SQL Server Express:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=AssignmentApprovalProjectDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

### 4. Create the database

In Visual Studio, open:

```text
Tools → NuGet Package Manager → Package Manager Console
```

Run:

```powershell
Update-Database
```

Alternatively, with the .NET CLI:

```bash
dotnet ef database update
```

### 5. Run the application

In Visual Studio 2022:

```text
Press Ctrl + F5
```

A newly registered user receives the **Student** role. Other roles can be assigned from the Admin user-management page.

## Local Demo Accounts

`Data/DbSeeder.cs` creates local demonstration users and application roles. Before publishing or deploying the application, replace or remove all hard-coded demonstration credentials and use environment variables or .NET User Secrets.

## Screenshots

Add project screenshots here after uploading them to a `docs/screenshots/` folder.

```markdown
![Home Page](docs/screenshots/home-page.png)
![Student Dashboard](docs/screenshots/student-dashboard.png)
![Teacher Review](docs/screenshots/teacher-review.png)
![HOD Dashboard](docs/screenshots/hod-dashboard.png)
![Admin User Management](docs/screenshots/admin-users.png)
```

## Security and Deployment Notes

Before deploying the application publicly:

- Remove hard-coded demonstration passwords
- Store secrets using environment variables or .NET User Secrets
- Validate uploaded file extensions, MIME types, and file sizes
- Store uploaded files outside the public web root when appropriate
- Use POST requests with anti-forgery protection for account-changing operations
- Apply production logging and error handling
- Configure HTTPS and production database credentials
- Confirm that soft-deleted users cannot authenticate
- Remove local test uploads and development-only files

## Future Improvements

- Secure cloud file storage
- Email notifications
- Assignment deadlines and late-submission tracking
- Search, sorting, and pagination
- Detailed audit history
- Downloadable reports
- Unit and integration tests
- Improved validation for uploaded files
- Deployment to Azure or another cloud platform
- AI-assisted assignment categorization or feedback as a future research direction

## Author

**Bushra Afridi**  
BS Computer Science — FATA University  
ASP.NET MVC & Frontend Developer  
Future Focus: Artificial Intelligence and Machine Learning

- GitHub: [Bushr-Afridi7](https://github.com/Bushr-Afridi7)
- LinkedIn: [Bushra Afridi](https://www.linkedin.com/in/bushra-afridi-7b40923b7/)
- Email: [bushraafridi122333@gmail.com](mailto:bushraafridi122333@gmail.com)

## Project Purpose

This repository is shared as an academic and portfolio project. It reflects practical learning in ASP.NET Core MVC, C#, SQL Server, Entity Framework Core, Identity, role-based workflows, and frontend development.
