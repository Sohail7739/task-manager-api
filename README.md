# Task Manager API

A simple REST API to manage tasks with authentication and CRUD operations built with .NET Core 9.

## Features

- **User Authentication**: JWT-based authentication with user registration and login
- **Task Management**: Full CRUD operations for tasks
- **Task Filtering**: Filter tasks by status (pending, in-progress, done), due date, and search terms
- **API Documentation**: Swagger/OpenAPI documentation
- **Unit Tests**: Comprehensive test coverage with xUnit
- **Database**: SQLite database with Entity Framework Core

## Tech Stack

- .NET Core 9
- Entity Framework Core 9
- SQLite
- JWT Authentication
- Swagger/OpenAPI
- xUnit for testing
- BCrypt for password hashing

## Getting Started

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
2. Navigate to the project directory
3. Restore packages:
   ```bash
   dotnet restore
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

5. Open your browser and navigate to `https://localhost:5001` to access the Swagger UI

### Database

The application uses SQLite database. The database file (`taskmanager.db`) will be created automatically when you first run the application.

## API Endpoints

### Authentication

- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login user

### Tasks (Requires Authentication)

- `GET /api/tasks` - Get all tasks for the authenticated user
- `GET /api/tasks/{id}` - Get a specific task
- `POST /api/tasks` - Create a new task
- `PUT /api/tasks/{id}` - Update a task
- `DELETE /api/tasks/{id}` - Delete a task

### Query Parameters for GET /api/tasks

- `status` - Filter by task status (Pending, InProgress, Done)
- `dueDateFrom` - Filter tasks due from this date
- `dueDateTo` - Filter tasks due to this date
- `searchTerm` - Search in title and description

## Usage Examples

### Register a new user

```bash
curl -X POST "https://localhost:5001/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "password123",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

### Login

```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "password123"
  }'
```

### Create a task (with JWT token)

```bash
curl -X POST "https://localhost:5001/api/tasks" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Complete project",
    "description": "Finish the task manager API",
    "dueDate": "2024-12-31T23:59:59Z"
  }'
```

### Get tasks with filters

```bash
curl -X GET "https://localhost:5001/api/tasks?status=Pending&searchTerm=project" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Running Tests

To run the unit tests:

```bash
dotnet test
```

## Project Structure

```
TaskManagerAPI/
├── Controllers/
│   ├── AuthController.cs
│   └── TasksController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── User.cs
│   ├── Task.cs
│   └── DTOs/
│       ├── UserDto.cs
│       └── TaskDto.cs
├── Services/
│   ├── AuthService.cs
│   └── TaskService.cs
├── Tests/
│   ├── AuthServiceTests.cs
│   ├── TaskServiceTests.cs
│   └── IntegrationTests.cs
├── Program.cs
├── appsettings.json
└── TaskManagerAPI.csproj
```

## Configuration

The application can be configured through `appsettings.json`:

- **ConnectionStrings**: Database connection string
- **JwtSettings**: JWT token configuration
- **Logging**: Logging levels

## Security Features

- JWT-based authentication
- Password hashing with BCrypt
- Authorization on protected endpoints
- Input validation and model binding

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## License

This project is licensed under the MIT License.
