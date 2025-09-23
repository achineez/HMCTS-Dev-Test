# HMCTS Task Management System

This project consists of a full-stack implementation of a Task Management System with a .NET Core backend API and React frontend.

## Project Structure

The solution is divided into two main parts:

### Backend (`HmctsTask-backend-project`)
- **HmctsTaskManager.API**: Main API project handling HTTP requests
- **HmctsTaskManager.BLL**: Business Logic Layer containing services
- **HmctsTaskManager.DAL**: Data Access Layer with repositories and DTOs
- **HmctsTaskManager.Database**: Database project containing scripts and stored procedures

### Frontend (`HmctsTask-frontend-project`)
A React application built with Vite, providing the user interface for task management.

## Prerequisites

- .NET 6.0 or later
- Node.js and npm/yarn
- SQL Server (for database)

## Getting Started

### Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Connect to your local SQL Server instance
3. Right-click on Databases in Object Explorer and select "New Database"
4. Enter "HmctsTaskManager" as the database name and click OK
5. To publish the database project:
   - Open the solution in Visual Studio
   - Right-click on the HmctsTaskManager.Database project
   - Select "Publish..."
   - Click "Edit" to create a new profile
   - Choose your SQL Server instance
   - Select "HmctsTaskManager" as the target database
   - Click "Publish" to deploy the database schema and stored procedures

6. Update the connection string in `appsettings.json`:
   - Replace the server name with your SQL Server instance name
   - Make sure the database name matches
   - Example: "Server=YourServerName;Database=HmctsTaskManager;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true"

### Backend Setup

1. Navigate to the backend project directory:
   ```bash
   cd HmctsTask-backend-project
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the solution:
   ```bash
   dotnet build
   ```

4. Run the API:
   ```bash
   cd HmctsTaskManager.API
   dotnet run
   ```

The API will be available at `https://localhost:7001` (or your configured port)

### Frontend Setup

1. Navigate to the frontend project directory:
   ```bash
   cd HmctsTask-frontend-project
   ```

2. Install dependencies:
   ```bash
   npm install
   # or if using yarn
   yarn install
   ```

3. Start the development server:
   ```bash
   npm run dev
   # or if using yarn
   yarn dev
   ```

The frontend application will be available at `http://localhost:5173`

## Features

- Create, read, update, and delete tasks
- Task status management
- RESTful API endpoints
- React-based user interface
- Dapper for efficient data access
- Clean architecture with separation of concerns

## Testing

### Backend tests (xUnit)

Projects covered:

- `HmctsTaskManager.Tests`
  - Covers `BLL` (`TaskService`), `API` (`TasksController`) and in-memory `DAL` repository (`TaskRepository`).
  - Uses `Moq` for mocking and `FluentAssertions` for expressive assertions.

Run all backend tests:

```powershell
cd HmctsTask-backend-project
dot not test
```

### Frontend UI tests (Vitest + Testing Library)

Location: `HmctsTask-frontend-project`

What is covered:

- Page components in `src/pages/`:
  - `TasksPage` (renders list, delete flow, advance status flow)
  - `NewTaskPage` (form submission)
  - `EditTaskPage` (load by id, update status)
- Tests mock the API layer in `src/services/` so they run without the backend.

Run UI tests:

```powershell
cd HmctsTask-frontend-project
npm run test           # run once
```

Vitest configuration:

- `vite.config.js` contains a `test` block with `environment: 'jsdom'` and `setupFiles: ['./setupTests.js']`.
- `setupTests.js` imports `@testing-library/jest-dom` matchers.

## API Endpoints

- GET `/api/tasks` - Get all tasks
- GET `/api/tasks/{id}` - Get a specific task
- POST `/api/tasks` - Create a new task
- PUT `/api/tasks/{id}` - Update a task
- PATCH `/api/tasks/{id}/status` - Update task status
- DELETE `/api/tasks/{id}` - Delete a task

## Project Architecture

### Backend
- **API Layer**: Controllers and request/response handling
- **Business Logic Layer**: Services implementing business rules
- **Data Access Layer**: Repositories and database interactions
- **Database**: SQL Server database with stored procedures

### Frontend
- React components for UI
- State management
- API service integration
- Responsive design
