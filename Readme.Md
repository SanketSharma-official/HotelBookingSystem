# Hotel Booking System

## Overview

The Hotel Booking System is a full-stack application built using ASP.NET Core Web API with a Console-based client.

It supports user registration, authentication, room browsing, booking creation, payment processing, and administrative management of system data.

The system follows a layered architecture consisting of Controllers, Services, and Repositories, with Entity Framework Core handling database interactions.

---

## Project Structure

```text
HotelBookingSystem.sln

Client/
  Client.csproj
  Program.cs
  Dto.cs
  Enums.cs
  Models.cs

Server/
  Controllers/
    AuthController.cs
    BookingController.cs
    PaymentController.cs
    RoomController.cs
    UserController.cs

  Services/
    Interfaces/
    Impl/

  Repositories/
    Interfaces/
    Impl/

  Models/
    User.cs
    Room.cs
    Booking.cs
    Payment.cs

  DTOs/
  Data/
  Enums/
  Auth/
  Migrations/
```

---

## Tech Stack

* ASP.NET Core Web API
* Entity Framework Core (SQL Server)
* JWT Authentication
* BCrypt Password Hashing
* Console Application (Client)

---

## Core Modules

### Authentication

* User registration
* Login with JWT token authentication
* Role-based authorization (User / Admin)

---

### User Management

* Create user
* Get user by ID
* Get all users
* Update user
* Delete user

---

### Room Management

* Create room
* Get all rooms
* Get room by ID
* Get room by room number
* Get rooms by type

---

### Booking System

* Create booking with date range selection
* Prevent overlapping bookings
* Retrieve booking by ID
* Retrieve bookings by user
* Retrieve all bookings (Admin)
* Update booking
* Delete booking (cancel)
* Fetch available rooms for a date range

Booking contains:

* UserId
* RoomId
* StartDate
* EndDate
* Status
* TotalPrice

---

### Payment System

* Process payment for a booking
* Refund payment
* Retrieve all payments
* Retrieve payment by ID

Payment contains:

* BookingId
* Amount
* Status

---

## Pricing Logic

Room pricing is calculated based on seasonal demand:

* Peak Winter (Dec, Jan, Feb): 1.3x
* Summer (Jun, Jul, Aug): 1.2x
* Shoulder Season (Apr, May, Sep): 1.1x
* Standard (Mar, Oct, Nov): 1.0x

Total price is calculated using:

* Number of nights
* Room base price
* Seasonal multiplier

---

## Architecture

### Controllers

Handle HTTP requests and route them to service layer.

### Services

Contain business logic such as:

* Booking validation logic
* Payment processing
* Pricing calculation

### Repositories

Handle database operations using Entity Framework Core.

### Data Layer

AppDbContext manages database connection and entity mapping.

---

## Models

### User

* Id
* Name
* Email
* PhoneNo
* Password (hashed)
* Role

### Room

* Id
* RoomNumber
* Type
* Price

### Booking

* Id
* UserId
* RoomId
* StartDate
* EndDate
* Status
* TotalPrice

### Payment

* Id
* BookingId
* Amount
* Status

---

## Client Application

The console client provides an interactive interface for:

### User Operations

* Register
* Login
* View rooms
* Book rooms
* View personal bookings
* Make payments
* Request refunds
* Cancel bookings

### Admin Operations

* View all users
* View all bookings
* View all payments
* Add room
* Create admin accounts

---

## Authentication

* JWT-based authentication system
* Token required for protected endpoints
* Role-based authorization for admin operations

---

## Data Flow

1. Client sends request
2. Controller receives request
3. Service executes business logic
4. Repository interacts with database
5. Response is returned to client

---

## Database

* Entity Framework Core used as ORM
* SQL Server used as database
* Migrations used for schema management

---

## API Endpoints

### Auth

* POST /api/Auth/register
* POST /api/Auth/login

### User

* GET /api/User
* GET /api/User/{id}
* PUT /api/User/{id}
* DELETE /api/User/{id}

### Room

* GET /api/Room
* GET /api/Room/{id}
* POST /api/Room
* GET /api/Room/number/{roomNumber}
* GET /api/Room/type/{type}

### Booking

* GET /api/Booking
* POST /api/Booking
* GET /api/Booking/{id}
* GET /api/Booking/user/{id}
* PUT /api/Booking/{id}
* DELETE /api/Booking/{id}
* GET /api/Booking/available-rooms

### Payment

* GET /api/Payment
* POST /api/Payment
* GET /api/Payment/{id}
* POST /api/Payment/{id}/refund

---

## DTOs

* BookingCreateDto
* BookingDto
* PaymentCreateDto
* PaymentDto
* RoomCreateDto
* RoomDto
* UserCreateDto
* UserDto
* LoginDto
* PriceBreakdownDto

---

## Key Features

* Room booking with date validation
* Payment processing and refund system
* Seasonal pricing calculation
* Role-based access control
* Console-based interactive client
* Modular layered architecture
