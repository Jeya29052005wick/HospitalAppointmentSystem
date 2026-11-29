# Hospital Appointment Management System

A collaborative full-stack Hospital Appointment Management System built using ASP.NET Core Web API, Entity Framework Core, SQL Server and Angular.

This project is designed for a 3-member development team to build a real-world application while practicing Git and GitHub collaboration, including branching, commits, pull requests, merging, shared-file integration and merge conflict resolution.

---

# 1. Project Overview

The Hospital Appointment Management System allows patients to search for doctors, view availability, book appointments and manage their appointments.

Doctors can manage schedules and appointments, while administrators manage doctors, patients, departments, schedules and appointments.

## Project Goals

- Build a full-stack application.
- Develop REST APIs using ASP.NET Core Web API.
- Use Entity Framework Core.
- Use SQL Server.
- Implement JWT authentication.
- Implement role-based authorization.
- Follow Repository and Service architecture.
- Build frontend using Angular.
- Learn Git branching and merging.
- Practice working on shared files.
- Practice Pull Requests and code reviews.
- Resolve merge conflicts as a team.

---

# 2. Technology Stack

## Backend

- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- SQL Server
- SSMS
- JWT Authentication
- Fluent API

## Frontend

- Angular
- TypeScript
- HTML
- CSS
- Angular Router
- HttpClient
- Reactive Forms
- Standalone Components

## Collaboration

- Git
- GitHub
- Feature branches
- Pull Requests
- Code Reviews

---

# 3. Team Members

| Member | GitHub Branch | Backend Responsibility | Frontend Responsibility |
|---|---|---|---|
| Jeyachandran | `jeyachandran` | Authentication & Patient Management | Authentication, Layouts & Patient Profile |
| Deva | `deva` | Doctor, Department & Schedule Management | Admin Doctor, Department & Schedule Management |
| Ajith | `ajith` | Appointment Management | Appointment Management & Booking |

---

# 4. User Roles

## Admin

- Manage doctors.
- Manage patients.
- Manage departments.
- Manage schedules.
- View appointments.
- Manage appointments.
- View dashboard statistics.

## Doctor

- View dashboard.
- View appointments.
- Update appointment status.
- Manage schedule.
- Manage profile.

## Patient

- Register.
- Login.
- Search doctors.
- View doctor schedules.
- Book appointments.
- View appointments.
- Cancel appointments.
- Manage profile.

---

# 5. Database ERD

## Entities

- Users
- Patients
- Doctors
- Departments
- DoctorDepartments
- DoctorSchedules
- Appointments

## Relationships

| Relationship | Type |
|---|---|
| Users → Patients | One-to-One |
| Users → Doctors | One-to-One |
| Doctors → DoctorDepartments | One-to-Many |
| Departments → DoctorDepartments | One-to-Many |
| Doctors → DoctorSchedules | One-to-Many |
| Patients → Appointments | One-to-Many |
| Doctors → Appointments | One-to-Many |
| Departments → Appointments | One-to-Many |
| DoctorSchedules → Appointments | One-to-Many |

The agreed ERD is the source of truth for entity relationships.

All members must follow the agreed database design when implementing their modules.

---

# 6. Backend Architecture

The backend follows a simple layered architecture.

```text
Controller
    ↓
Service Interface
    ↓
Service
    ↓
Repository Interface
    ↓
Repository
    ↓
ApplicationDbContext
    ↓
SQL Server
```

## Layer Responsibilities

| Layer | Responsibility |
|---|---|
| Controllers | Handle HTTP requests and responses |
| Services | Business logic |
| Service Interfaces | Define service operations |
| Repositories | Database operations |
| Repository Interfaces | Define repository operations |
| Models | Database entities |
| DTOs | API request and response structures |
| Data | DbContext, Fluent API and Seeder |
| Enums | Roles, statuses and fixed values |

---

# 7. Backend Folder Structure

```text
HospitalAppointmentSystem/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── PatientsController.cs
│   ├── DoctorsController.cs
│   ├── AppointmentsController.cs
│   └── DepartmentsController.cs
│
├── Models/
│   ├── User.cs
│   ├── Patient.cs
│   ├── Doctor.cs
│   ├── Department.cs
│   ├── DoctorDepartment.cs
│   ├── Appointment.cs
│   └── DoctorSchedule.cs
│
├── DTOs/
│   ├── Auth/
│   │   ├── RegisterDto.cs
│   │   └── LoginDto.cs
│   │
│   ├── Patient/
│   │   ├── PatientDto.cs
│   │   └── UpdatePatientDto.cs
│   │
│   ├── Doctor/
│   │   ├── DoctorDto.cs
│   │   └── CreateDoctorDto.cs
│   │
│   ├── Appointment/
│   │   ├── CreateAppointmentDto.cs
│   │   └── AppointmentDto.cs
│   │
│   └── Department/
│       └── DepartmentDto.cs
│
├── Interfaces/
│   ├── Repositories/
│   │   ├── IUserRepository.cs
│   │   ├── IPatientRepository.cs
│   │   ├── IDoctorRepository.cs
│   │   ├── IAppointmentRepository.cs
│   │   └── IDepartmentRepository.cs
│   │
│   └── Services/
│       ├── IAuthService.cs
│       ├── IPatientService.cs
│       ├── IDoctorService.cs
│       ├── IAppointmentService.cs
│       └── IDepartmentService.cs
│
├── Repositories/
│   ├── UserRepository.cs
│   ├── PatientRepository.cs
│   ├── DoctorRepository.cs
│   ├── AppointmentRepository.cs
│   └── DepartmentRepository.cs
│
├── Services/
│   ├── AuthService.cs
│   ├── PatientService.cs
│   ├── DoctorService.cs
│   ├── AppointmentService.cs
│   └── DepartmentService.cs
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DbSeeder.cs
│
├── Enums/
│   ├── UserRole.cs
│   ├── AppointmentStatus.cs
│   └── Gender.cs
│
├── Program.cs
├── appsettings.json
└── HospitalAppointmentSystem.csproj
```

---

# 8. Backend Task Distribution

## Member 1 — Jeyachandran

### Module

Authentication & Patient Management

### Models

- User.cs
- Patient.cs

### Controllers

- AuthController.cs
- PatientsController.cs

### DTOs

- DTOs/Auth/RegisterDto.cs
- DTOs/Auth/LoginDto.cs
- DTOs/Patient/PatientDto.cs
- DTOs/Patient/UpdatePatientDto.cs

### Repository Interfaces

- IUserRepository.cs
- IPatientRepository.cs

### Service Interfaces

- IAuthService.cs
- IPatientService.cs

### Repositories

- UserRepository.cs
- PatientRepository.cs

### Services

- AuthService.cs
- PatientService.cs

### Features

#### Authentication

- Patient registration.
- Login.
- Password hashing.
- JWT generation.
- Role-based authentication.
- Authentication validation.

#### Patient Management

- Get patient profile.
- Update patient profile.
- Admin view all patients.
- Admin view patient details.

---

## Member 2 — Deva

### Module

Doctor, Department & Schedule Management

### Models

- Doctor.cs
- Department.cs
- DoctorDepartment.cs
- DoctorSchedule.cs

### Controllers

- DoctorsController.cs
- DepartmentsController.cs

### DTOs

- DTOs/Doctor/DoctorDto.cs
- DTOs/Doctor/CreateDoctorDto.cs
- DTOs/Department/DepartmentDto.cs

### Repository Interfaces

- IDoctorRepository.cs
- IDepartmentRepository.cs

### Service Interfaces

- IDoctorService.cs
- IDepartmentService.cs

### Repositories

- DoctorRepository.cs
- DepartmentRepository.cs

### Services

- DoctorService.cs
- DepartmentService.cs

### Features

#### Doctor Management

- Create doctor.
- Retrieve doctors.
- Retrieve doctor by ID.
- Update doctor.
- Activate and deactivate doctor.
- Search doctors.
- Filter doctors by department.

#### Department Management

- Create department.
- Retrieve departments.
- Update department.
- Activate and deactivate department.

#### Doctor Schedule Management

- Create doctor schedule.
- Update schedule.
- Retrieve schedule.
- Configure working days.
- Configure start and end times.
- Configure slot duration.
- Manage availability.

---

## Member 3 — Ajith

### Module

Appointment Management

### Models

- Appointment.cs

### Controllers

- AppointmentsController.cs

### DTOs

- DTOs/Appointment/CreateAppointmentDto.cs
- DTOs/Appointment/AppointmentDto.cs

### Repository Interfaces

- IAppointmentRepository.cs

### Service Interfaces

- IAppointmentService.cs

### Repositories

- AppointmentRepository.cs

### Services

- AppointmentService.cs

### Features

- Book appointment.
- Retrieve appointment.
- Retrieve all appointments.
- Retrieve patient appointments.
- Retrieve doctor appointments.
- Cancel appointments.
- Reschedule appointments.
- Update appointment status.
- Prevent overlapping bookings.
- Validate available time slots.

---

# 9. Backend Shared File Collaboration

Some files are shared by all members.

Instead of assigning exclusive ownership of these files, every member is allowed to contribute their own code to the designated sections.

This is an important part of our Git collaboration practice.

## Shared Files

| File | Contribution |
|---|---|
| ApplicationDbContext.cs | Each member adds their entity DbSets and Fluent API |
| Program.cs | Each member contributes required DI registrations |
| DbSeeder.cs | Initial Admin seeding and shared seed data |
| UserRole.cs | Shared user roles |
| AppointmentStatus.cs | Shared appointment statuses |
| Gender.cs | Shared gender definitions |
| appsettings.json | Coordinated configuration changes |

---

## 9.1 ApplicationDbContext.cs Collaboration

All three members will contribute to the same `ApplicationDbContext.cs`.

Each member must only modify their designated section.

### Jeyachandran

Responsible for:

- User DbSet.
- Patient DbSet.
- User configuration.
- Patient configuration.
- User-Patient relationship.

### Deva

Responsible for:

- Doctor DbSet.
- Department DbSet.
- DoctorDepartment DbSet.
- DoctorSchedule DbSet.
- Doctor configuration.
- Department configuration.
- DoctorDepartment configuration.
- DoctorSchedule configuration.
- Doctor relationships.

### Ajith

Responsible for:

- Appointment DbSet.
- Appointment configuration.
- Patient-Appointment relationship.
- Doctor-Appointment relationship.
- Department-Appointment relationship.
- DoctorSchedule-Appointment relationship.

### Example Shared File Organization

Each member must add their code in the agreed sections.

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // ==========================================
    // Jeyachandran - User & Patient Configuration
    // ==========================================

    // User configuration

    // Patient configuration


    // ==========================================
    // Deva - Doctor, Department & Schedule
    // ==========================================

    // Doctor configuration

    // Department configuration

    // DoctorDepartment configuration

    // DoctorSchedule configuration


    // ==========================================
    // Ajith - Appointment Configuration
    // ==========================================

    // Appointment configuration
}
```

The above is a section ownership example. The actual entity configuration code will be implemented by the assigned members.

### DbSet Ownership

| DbSet | Member |
|---|---|
| Users | Jeyachandran |
| Patients | Jeyachandran |
| Doctors | Deva |
| Departments | Deva |
| DoctorDepartments | Deva |
| DoctorSchedules | Deva |
| Appointments | Ajith |

### Shared File Rules

1. Every member must work only within their designated section.
2. Do not rewrite another member's configuration.
3. Do not modify another member's DbSet.
4. Do not rename shared entities or properties without agreement.
5. Communicate before modifying shared sections.
6. Review shared-file changes during Pull Requests.
7. Integration testing must confirm that all relationships work together.

---

## 9.2 Program.cs Collaboration

All members may contribute service registrations to `Program.cs`.

### Jeyachandran

- Authentication service registration.
- Patient service registration.
- User repository registration.
- Patient repository registration.
- JWT configuration.
- Authentication middleware requirements.

### Deva

- Doctor service registration.
- Department service registration.
- Doctor repository registration.
- Department repository registration.

### Ajith

- Appointment service registration.
- Appointment repository registration.

### Example

```csharp
// Jeyachandran
// Auth and Patient registrations


// Deva
// Doctor and Department registrations


// Ajith
// Appointment registrations
```

All registrations must be integrated into the existing `Program.cs` without removing another member's code.

---

## 9.3 DbSeeder.cs

The initial Admin account will be seeded.

Seeder responsibilities:

- Check whether the Admin already exists.
- Create the Admin only if it doesn't exist.
- Hash the Admin password.
- Avoid duplicate Admin accounts.
- Use secure configuration for initial credentials.

Jeyachandran will implement the initial Admin Seeder and coordinate any shared seed data.

---

# 10. Backend Integration Workflow

The backend will be developed using independent branches.

### Step 1

Each member creates their assigned files.

### Step 2

Each member adds their own entity configurations to the shared ApplicationDbContext section.

### Step 3

Each member adds their own service registrations to the agreed section in Program.cs.

### Step 4

Each member commits their changes.

### Step 5

Each member pushes their branch.

### Step 6

Pull Requests are created.

### Step 7

The team reviews shared-file modifications.

### Step 8

Branches are merged into main.

### Step 9

The team pulls the latest main.

### Step 10

The integrated application is tested.

### Important

Git can automatically merge separate, non-overlapping additions to the same file.

However, if two members modify overlapping lines, Git may produce a merge conflict.

The team must resolve conflicts carefully instead of blindly accepting one side.

---

# 11. Frontend Architecture

Angular frontend uses standalone components and a feature-based structure.

---

# 12. Frontend Folder Structure

```text
hospital-appointment-frontend/
│
├── src/
│   ├── app/
│   │
│   ├── core/
│   │   ├── guards/
│   │   │   ├── auth.guard.ts
│   │   │   └── role.guard.ts
│   │   │
│   │   ├── interceptors/
│   │   │   └── auth.interceptor.ts
│   │   │
│   │   ├── services/
│   │   │   ├── auth.service.ts
│   │   │   └── token.service.ts
│   │   │
│   │   └── models/
│   │       ├── user.model.ts
│   │       └── auth.model.ts
│   │
│   ├── shared/
│   │   ├── components/
│   │   │   ├── navbar/
│   │   │   ├── sidebar/
│   │   │   ├── footer/
│   │   │   ├── loading-spinner/
│   │   │   └── confirmation-dialog/
│   │  
│   │   └── pipes/
│   │
│   ├── layouts/
│   │   ├── admin-layout/
│   │   ├── doctor-layout/
│   │   └── patient-layout/
│   │
│   ├── features/
│   │   │
│   │   ├── auth/
│   │   │   ├── login/
│   │   │   └── register/
│   │   │
│   │   ├── admin/
│   │   │   ├── dashboard/
│   │   │   ├── doctors/
│   │   │   │   ├── doctor-list/
│   │   │   │   └── doctor-form/
│   │   │   │
│   │   │   ├── patients/
│   │   │   │   └── patient-list/
│   │   │   │
│   │   │   ├── departments/
│   │   │   │   ├── department-list/
│   │   │   │   └── department-form/
│   │   │   │
│   │   │   ├── appointments/
│   │   │   │   └── appointment-list/
│   │   │   │
│   │   │   └── schedules/
│   │   │       └── schedule-management/
│   │   │
│   │   ├── doctor/
│   │   │   ├── dashboard/
│   │   │   ├── appointments/
│   │   │   │   └── doctor-appointments/
│   │   │   ├── schedule/
│   │   │   │   └── doctor-schedule/
│   │   │   └── profile/
│   │   │
│   │   └── patient/
│   │       ├── dashboard/
│   │       ├── doctors/
│   │       │   └── doctor-search/
│   │       ├── appointments/
│   │       │   ├── book-appointment/
│   │       │   ├── my-appointments/
│   │       │   └── appointment-details/
│   │       └── profile/
│   │
│   ├── services/
│   │   ├── patient.service.ts
│   │   ├── doctor.service.ts
│   │   ├── appointment.service.ts
│   │   ├── department.service.ts
│   │   └── schedule.service.ts
│   │
│   ├── models/
│   │   ├── patient.model.ts
│   │   ├── doctor.model.ts
│   │   ├── department.model.ts
│   │   ├── appointment.model.ts
│   │   └── doctor-schedule.model.ts
│   │
│   ├── app.routes.ts
│   ├── app.config.ts
│   └── app.component.ts
│
├── public/
├── styles.css
├── index.html
└── package.json
```

---

# 13. Frontend Task Distribution

## Member 1 — Jeyachandran

### Authentication

- Login.
- Registration.

### Core

- Auth Guard.
- Role Guard.
- Auth Interceptor.
- Auth Service.
- Token Service.
- User Model.
- Auth Model.

### Layouts

- Admin Layout.
- Doctor Layout.
- Patient Layout.

### Shared Components

- Navbar.
- Sidebar.
- Footer.
- Loading Spinner.
- Confirmation Dialog.

### Patient Profile

- Patient Profile.

### Features

- Login UI.
- Registration UI.
- Authentication integration.
- JWT handling.
- Role-based navigation.
- Protected routes.
- Layout creation.
- Patient profile retrieval.
- Patient profile update.

### Files Owned

```text
core/
layouts/
shared/components/
features/auth/
features/patient/profile/
```

---

## Member 2 — Deva

### Admin Dashboard

- Admin Dashboard.

### Doctor Management

- Doctor List.
- Doctor Form.

### Department Management

- Department List.
- Department Form.

### Schedule Management

- Schedule Management.

### Models

- doctor.model.ts
- department.model.ts
- doctor-schedule.model.ts

### Services

- doctor.service.ts
- department.service.ts
- schedule.service.ts

### Features

- Admin dashboard UI.
- Doctor CRUD.
- Doctor search and filters.
- Department CRUD.
- Doctor activation and deactivation.
- Schedule management.
- Doctor availability.
- API integration.

### Files Owned

```text
features/admin/dashboard/
features/admin/doctors/
features/admin/departments/
features/admin/schedules/

models/doctor.model.ts
models/department.model.ts
models/doctor-schedule.model.ts

services/doctor.service.ts
services/department.service.ts
services/schedule.service.ts
```

---

## Member 3 — Ajith

### Patient Dashboard

- Patient Dashboard.

### Doctor Search

- Doctor Search.

### Patient Appointment Features

- Book Appointment.
- My Appointments.
- Appointment Details.

### Doctor Appointment Features

- Doctor Dashboard.
- Doctor Appointments.
- Doctor Schedule.

### Admin Appointment Features

- Appointment List.

### Models

- appointment.model.ts

### Services

- appointment.service.ts

### Features

- Patient dashboard.
- Doctor search.
- Search doctors by department.
- View doctor availability.
- Book appointments.
- My appointments.
- Cancel appointments.
- Reschedule appointments.
- Appointment details.
- Doctor appointment dashboard.
- Doctor appointment management.
- Appointment status updates.
- Admin appointment management.

### Files Owned

```text
features/patient/dashboard/
features/patient/doctors/

features/patient/appointments/

features/doctor/dashboard/
features/doctor/appointments/
features/doctor/schedule/

features/admin/appointments/

models/appointment.model.ts
services/appointment.service.ts
```

---

# 14. Frontend Shared File Collaboration

## Shared Files

| File | Owner |
|---|---|
| app.routes.ts | Jeyachandran — integration |
| app.config.ts | Jeyachandran — integration |
| app.component.ts | Jeyachandran |
| styles.css | Shared, coordinated |
| Layouts | Jeyachandran |
| Core | Jeyachandran |
| Auth features | Jeyachandran |
| Doctor features | Deva |
| Department features | Deva |
| Schedule admin features | Deva |
| Appointment features | Ajith |

## Frontend Shared File Rules

1. Members must not modify another member's feature components.
2. Route additions must be communicated to Jeyachandran.
3. Shared models must follow backend DTO contracts.
4. Global styles must be coordinated.
5. Shared components must be agreed upon.
6. API services must use the agreed backend API routes.
7. Shared configuration changes must be reviewed.

---

# 15. Frontend Development Workflow

### Phase 1 — Setup

- Create Angular project.
- Configure routing.
- Configure HttpClient.
- Create folder structure.
- Create shared models.
- Create layouts.

### Phase 2 — Independent Development

- Jeyachandran develops authentication and shared infrastructure.
- Deva develops Admin Doctor, Department and Schedule Management.
- Ajith develops appointment-related features.

### Phase 3 — Integration

- Integrate routes.
- Integrate layouts.
- Integrate authentication.
- Integrate guards.
- Integrate interceptors.
- Integrate API services.

### Phase 4 — Testing

- Test login.
- Test registration.
- Test Admin.
- Test Doctor.
- Test Patient.
- Test doctor search.
- Test booking.
- Test cancellation.
- Test schedule.
- Test API integration.

---

# 16. GitHub Branching Strategy

The team will use three primary member branches:

```text
main
│
├── jeyachandran
├── deva
└── ajith
```

Each member will work primarily on their assigned branch.

## Branch Ownership

| Branch | Owner |
|---|---|
| jeyachandran | Jeyachandran |
| deva | Deva |
| ajith | Ajith |

The main branch will contain integrated and reviewed changes.

---

# 17. Git Workflow

## Step 1 — Clone the Repository

```bash
git clone <repository-url>
```

## Step 2 — Move to Your Branch

### Jeyachandran

```bash
git checkout jeyachandran
```

### Deva

```bash
git checkout deva
```

### Ajith

```bash
git checkout ajith
```

If the branch doesn't exist locally:

```bash
git checkout -b jeyachandran
```

Replace the branch name according to your assignment.

## Step 3 — Pull Latest Changes

```bash
git pull origin main
```

Before starting work, ensure your branch is updated with the latest integrated changes.

## Step 4 — Work on Your Assigned Module

Modify only the files assigned to your module.

## Step 5 — Check Changes

```bash
git status
```

## Step 6 — Stage Changes

```bash
git add .
```

## Step 7 — Commit

```bash
git commit -m "feat: implement patient registration"
```

## Step 8 — Push

### Jeyachandran

```bash
git push origin jeyachandran
```

### Deva

```bash
git push origin deva
```

### Ajith

```bash
git push origin ajith
```

## Step 9 — Create Pull Request

Create a Pull Request:

```text
Source Branch: Your Member Branch
Target Branch: main
```

## Step 10 — Review

Another team member must review the changes.

## Step 11 — Merge

Merge the Pull Request into main.

## Step 12 — Update Your Branch

After integration:

```bash
git checkout main
git pull origin main
```

Then update your member branch with the latest integrated changes using the agreed merge workflow.

---

# 18. Shared-File Merge Practice

This project intentionally includes shared files.

Members will contribute to:

- ApplicationDbContext.cs
- Program.cs
- Shared Angular routing.
- Shared API models, where coordinated.
- Global CSS, where coordinated.

The team will practice merging changes to these files.

## Example

Jeyachandran adds:

```text
Users
Patients
```

Deva adds:

```text
Doctors
Departments
DoctorDepartments
DoctorSchedules
```

Ajith adds:

```text
Appointments
```

If the modifications are in separate, non-overlapping sections, Git may automatically merge them.

If modifications overlap, Git may require manual conflict resolution.

The team must:

1. Identify the conflicting sections.
2. Understand both changes.
3. Combine the required code.
4. Remove conflict markers.
5. Build the project.
6. Test the affected features.
7. Commit the resolved changes.

---

# 19. Commit Message Convention

Use the following commit prefixes:

| Prefix | Purpose |
|---|---|
| feat | New feature |
| fix | Bug fix |
| refactor | Code restructuring |
| docs | Documentation |
| test | Tests |
| chore | Maintenance |

### Examples

```bash
git commit -m "feat: implement doctor management"
```

```bash
git commit -m "feat: add appointment booking"
```

```bash
git commit -m "fix: prevent duplicate appointments"
```

```bash
git commit -m "docs: update project readme"
```

---

# 20. Pull Request Rules

Every Pull Request must include:

- Feature description.
- Files modified.
- API endpoints affected.
- Testing details.
- Shared file modifications.
- Screenshots for frontend changes, where applicable.

## Pull Request Checklist

- [ ] Feature completed.
- [ ] Code builds successfully.
- [ ] Changes tested.
- [ ] Naming conventions followed.
- [ ] No unnecessary files included.
- [ ] No secrets committed.
- [ ] Shared file changes communicated.
- [ ] Pull Request reviewed.

---

# 21. Naming Conventions

## Backend

| Type | Naming |
|---|---|
| Class | PascalCase |
| Interface | I + PascalCase |
| Method | PascalCase |
| Property | PascalCase |
| DTO | PascalCase + Dto |
| Controller | PascalCase + Controller |
| Repository | PascalCase + Repository |
| Service | PascalCase + Service |

Examples:

```text
AppointmentService
IAppointmentService
AppointmentRepository
IAppointmentRepository
CreateAppointmentDto
AppointmentsController
```

## Frontend

| Type | Naming |
|---|---|
| Component | kebab-case |
| Component Class | PascalCase |
| Service | kebab-case |
| Model | kebab-case |
| Guard | kebab-case |
| Interface | PascalCase |
| Variable | camelCase |

Examples:

```text
appointment-list
AppointmentListComponent
appointment.service.ts
appointment.model.ts
auth.guard.ts
Appointment
appointmentDate
```

---

# 22. API Integration Rules

- Frontend services must communicate with backend APIs.
- Components must not directly contain API request logic.
- API requests must use centralized configuration.
- Models must match the API contracts.
- Backend validation must be enforced.
- Frontend validation is for user experience.
- Backend authorization must not depend on frontend guards.

---

# 23. Security

- Passwords must be hashed.
- Plain-text passwords must never be stored.
- JWT authentication must be implemented.
- Role-based authorization must be enforced.
- Admin endpoints must be protected.
- Secrets must not be committed.
- Admin credentials must be securely configured.
- Appointment availability must be validated by the backend.

---

# 24. Project Development Phases

## Phase 1 — Planning

- Finalize ERD.
- Finalize folder structures.
- Assign responsibilities.
- Create repository.
- Create branches.

## Phase 2 — Backend

- Setup Web API.
- Setup SQL Server.
- Setup EF Core.
- Implement authentication.
- Implement patient management.
- Implement doctor management.
- Implement department management.
- Implement schedules.
- Implement appointments.
- Integrate shared files.
- Test APIs.

## Phase 3 — Frontend

- Setup Angular.
- Implement authentication.
- Implement layouts.
- Implement Admin features.
- Implement Doctor features.
- Implement Patient features.
- Integrate APIs.

## Phase 4 — Integration

- Merge backend.
- Merge frontend.
- Resolve conflicts.
- Test full application.

## Phase 5 — Final Testing

- Authentication.
- Role authorization.
- Patient operations.
- Doctor operations.
- Department operations.
- Schedule management.
- Appointment booking.
- Cancellation.
- Conflict prevention.

---

# 25. Learning Objectives

This project is intended to practice:

- C#.
- ASP.NET Core Web API.
- Entity Framework Core.
- SQL Server.
- Fluent API.
- JWT.
- Repository Pattern.
- Service Layer.
- Angular.
- REST API integration.
- Git.
- GitHub.
- Branching.
- Pull Requests.
- Code Reviews.
- Merging.
- Merge Conflict Resolution.
- Team Collaboration.

---

# 26. Team Collaboration Rules

1. Each member must work on their assigned module.
2. Each member must use their assigned branch.
3. Do not directly commit to main.
4. Pull the latest integrated changes before beginning new work.
5. Communicate before modifying shared files.
6. Keep shared file modifications within assigned sections.
7. Create Pull Requests.
8. Review another member's code.
9. Test changes before merging.
10. Resolve conflicts as a team.
11. Never blindly overwrite another member's work.
12. Keep the main branch buildable.

---

## Project Details

**Project Name:** Hospital Appointment Management System

**Team Size:** 3 Members

**Members:**

- Jeyachandran
- Deva
- Ajith

**Backend:** C# · ASP.NET Core Web API · EF Core · SQL Server

**Frontend:** Angular

**Version Control:** Git · GitHub

**Collaboration:** Branches · Pull Requests · Code Reviews · Merge Conflict Resolution

---

This project is developed as a collaborative learning project to understand both full-stack development and real-world GitHub teamwork.
