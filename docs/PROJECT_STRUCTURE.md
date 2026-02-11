# RecipeNest Project Structure Documentation

## Overview
This document describes the file and folder structure of the RecipeNest Chef Portal project.

## Backend Structure (RecipeNest.API)

### Controllers/
Contains API controllers that handle HTTP requests and responses.
- `ChefsController.cs` - Handles chef-related endpoints
- `RecipesController.cs` - Handles recipe-related endpoints
- `AuthController.cs` - Handles authentication endpoints

### Models/
Contains data models representing database entities.
- `Chef.cs` - Chef entity model
- `Recipe.cs` - Recipe entity model

### Data/
Contains Entity Framework DbContext and database configuration.
- `RecipeNestDbContext.cs` - Main database context

### Services/
Contains business logic services.
- `ChefService.cs` - Chef business logic
- `RecipeService.cs` - Recipe business logic
- `AuthService.cs` - Authentication logic

### DTOs/
Contains Data Transfer Objects for API requests/responses.
- `ChefDTO.cs` - Chef data transfer objects
- `RecipeDTO.cs` - Recipe data transfer objects

### Middleware/
Contains custom middleware components.
- `ErrorHandlingMiddleware.cs` - Global error handling

### Helpers/
Contains utility and helper classes.
- `PasswordHelper.cs` - Password hashing utilities
- `JwtHelper.cs` - JWT token utilities

## Frontend Structure (RecipeNest.Client)

### src/components/
Contains reusable React components.
- `ChefCard.js` - Chef profile card component
- `RecipeCard.js` - Recipe card component
- `Navbar.js` - Navigation bar component
- `Footer.js` - Footer component

### src/pages/
Contains page-level components.
- `HomePage.js` - Home page
- `ChefListPage.js` - Chef listing page
- `ChefProfilePage.js` - Individual chef profile page
- `RecipeDetailPage.js` - Recipe detail page
- `LoginPage.js` - Login page
- `DashboardPage.js` - Chef dashboard page

### src/services/
Contains API service calls.
- `api.js` - Axios configuration
- `chefService.js` - Chef API calls
- `recipeService.js` - Recipe API calls
- `authService.js` - Authentication API calls

### src/context/
Contains React Context providers.
- `AuthContext.js` - Authentication context

### src/hooks/
Contains custom React hooks.
- `useAuth.js` - Authentication hook
- `useRecipes.js` - Recipe data hook

### src/utils/
Contains utility functions.
- `helpers.js` - General helper functions
- `constants.js` - Application constants

### src/styles/
Contains CSS/styling files.
- `index.css` - Global styles
- `App.css` - App component styles
- Component-specific CSS files

### public/
Contains static assets.
- `index.html` - Main HTML file
- Images, icons, and other static files

## Shared Structure (RecipeNest.Shared)
Contains shared code/models that can be used by both frontend and backend.

## Tests Structure (RecipeNest.Tests)
Contains unit and integration tests.
- `RecipeNest.API.Tests/` - Backend tests
- `RecipeNest.Client.Tests/` - Frontend tests

## Documentation (docs/)
Contains project documentation.
- `PROJECT_STRUCTURE.md` - This file
- Additional documentation files

