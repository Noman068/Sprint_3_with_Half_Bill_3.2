# FP Frontend Setup

This Angular frontend application is designed to work with the FP Backend API.

## Features

- **Authentication**: Login and Signup components with JWT token management
- **Patient Management**: Full CRUD operations for patient records
- **Patient Search**: Search patients by name
- **Dashboard**: User information display and navigation
- **Auth Guard**: Route protection for authenticated users
- **Responsive Design**: Mobile-friendly interface

## Components Structure

### Auth Components
- `login` - User login form
- `signup` - User registration form

### Patient Components
- `patient-search` - Search patients by name
- `patient-management` - Full patient CRUD operations (create, read, update, delete)

### Dashboard
- `dashboard` - Main dashboard with user info and navigation

## Services

### AuthService
- Manages user authentication state using BehaviorSubject
- Handles login, signup, logout operations
- Stores JWT tokens in localStorage
- Provides authentication status

### PatientService
- Manages patient data using BehaviorSubject
- Handles all patient CRUD operations
- Includes search functionality
- Manages local state for patient data

## Models

### Auth Models
- `LoginRequest`, `AuthResponse`, `SignupRequest`, `SignupResponse`, `User`

### Patient Models
- `CreatePatientRequest`, `UpdatePatientRequest`, `PatientDto`, etc.

## Routing

- `/` - Redirects to dashboard
- `/login` - Login page
- `/signup` - Signup page
- `/dashboard` - Main dashboard (protected)
- `/patient-management` - Patient management (protected)
- `/patient-search` - Patient search (protected)

## Backend Integration

The frontend is configured to work with the FP Backend API:
- Base URL: `https://localhost:7000/api`
- Auth endpoints: `/auth/login`, `/auth/signup`
- Patient endpoints: `/patient/*` (all CRUD operations)

## Getting Started

1. Install dependencies:
   ```bash
   npm install
   ```

2. Start the development server:
   ```bash
   npm start
   ```

3. The application will be available at `http://localhost:4200`

## Backend Requirements

Make sure your FP Backend is running on `https://localhost:7000` with the following endpoints:
- `POST /api/auth/login`
- `POST /api/auth/signup`
- `GET /api/patient/all`
- `POST /api/patient/create`
- `PUT /api/patient/update`
- `DELETE /api/patient/delete/{id}`
- `POST /api/patient/search`

## Authentication Flow

1. User visits the application
2. If not authenticated, redirected to login page
3. After successful login, JWT token is stored
4. User is redirected to dashboard
5. All protected routes require valid authentication
6. Logout clears the token and redirects to login

## Styling

The application uses simple, clean styling with:
- Bootstrap-inspired color scheme
- Responsive grid layouts
- Form validation styling
- Card-based layouts for data display
- Mobile-first responsive design
