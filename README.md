# RecipeNest - Chef Portal

A web-based platform where chefs can share recipes and connect with food lovers.

## Project Structure

```
WEB(Assignment-1)/
├── RecipeNest.API/              # ASP.NET Core Backend
│   ├── Controllers/             # API Controllers
│   ├── Models/                  # Data Models
│   ├── Data/                    # Entity Framework DbContext
│   ├── Services/                # Business Logic Services
│   ├── DTOs/                    # Data Transfer Objects
│   ├── Middleware/              # Custom Middleware
│   └── Helpers/                 # Utility Classes
│
├── RecipeNest.Client/            # React Frontend
│   ├── src/
│   │   ├── components/          # React Components
│   │   ├── pages/               # Page Components
│   │   ├── services/            # API Service Calls
│   │   ├── context/             # React Context
│   │   ├── hooks/               # Custom Hooks
│   │   ├── utils/               # Utility Functions
│   │   └── styles/              # CSS/Styling Files
│   └── public/                  # Static Assets
│
├── RecipeNest.Shared/           # Shared Code/Models
├── RecipeNest.Tests/            # Unit/Integration Tests
├── docs/                        # Documentation
└── RecipeNest_Assignment_Report.md  # Assignment Report
```

## Technology Stack

### Frontend
- HTML, CSS, JavaScript
- React

### Backend
- ASP.NET Core
- C#
- Entity Framework Core
- LINQ

## Features

- Chef authentication and login
- Profile creation and management
- Recipe portfolio management (CRUD operations)
- Interactive recipe listing with sorting and filtering
- Chef dashboard
- Responsive user interface

## Getting Started

### Prerequisites
- .NET SDK (latest version)
- Node.js and npm
- SQL Server or SQLite

### Backend Setup
```bash
cd RecipeNest.API
dotnet restore
dotnet ef database update
dotnet run
```

### Frontend Setup
```bash
cd RecipeNest.Client
npm install
npm start
```

## User Roles

- **Chef**: Primary user - can create profiles, manage recipes
- **Food Lover/Visitor**: Secondary user - can browse recipes and chef profiles
- **Administrator**: Optional role for system maintenance

## License

This project is created for academic purposes (CIS051-2 Assignment).

