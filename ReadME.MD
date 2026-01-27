# CDN Payroll System  
Fullstack .NET + ReactJS Developer Assessment  
by ETIQA IT (Revised Dec 2025)

## Overview
This project implements a **simple payroll system** for a fictional company, **CDN (Complete Developer Network)**.  
The system allows management of employee records and calculation of employee take-home pay based on defined business rules.

The solution follows **Clean Architecture**, uses **ASP.NET Core Web API with Dapper (no Entity Framework)**, and a **ReactJS frontend** to consume RESTful APIs.

---

## Tech Stack

### Backend
- ASP.NET Core Web API
- Clean Architecture
- Dapper ORM (no Entity Framework)
- SQL Server (Relational Database)
- RESTful API
- xUnit (Unit Testing)

### Frontend
- ReactJS
- React Router
- Axios (REST API calls)
- HTML5 / CSS3

---

Sure, Agaesh! Let’s break down **Domain-Driven Design (DDD) architecture** in a clear and simple way.

---

## Domain-Driven Design (DDD) Overview

**DDD** is an approach to software design that focuses on **the core business domain** and its logic. The idea is to build your system around **real-world concepts** and rules, rather than technical concerns like databases or frameworks.

### Core Principles

1. **Focus on the Domain**

   * The “domain” is the business problem your software solves (e.g., payroll, e-commerce, banking).
   * Developers and domain experts collaborate to model the domain correctly.

2. **Ubiquitous Language**

   * Use the same language for both code and discussions with stakeholders.
   * Example: If the business talks about “Employee,” your code also uses `Employee` as a class/entity.

3. **Entities and Value Objects**

   * **Entities** – Objects with identity that persists over time (e.g., `Employee`, `Order`).
   * **Value Objects** – Immutable objects defined by their attributes (e.g., `Money`, `Address`).

4. **Aggregates**

   * Group related entities and value objects under a single root (Aggregate Root).
   * Example: `Order` might be the root, and `OrderLine` items belong to it.

5. **Repositories**

   * Provide methods to access and persist aggregates without exposing database details.
   * Example: `EmployeeRepository` can `GetById` or `Save` an employee.

6. **Domain Services**

   * Operations that don’t belong to a single entity but involve domain logic.
   * Example: `PayrollCalculationService` that calculates salary.

7. **Bounded Contexts**

   * Divide the system into distinct areas with their own models and rules.
   * Example: Payroll and HR might be separate bounded contexts.

---

### DDD Architecture Layers

A typical DDD system is layered:

1. **Domain Layer** – Entities, value objects, aggregates, domain services, business rules.
2. **Application Layer** – Use cases that orchestrate domain logic, without containing business rules themselves.
3. **Infrastructure Layer** – Data access, messaging, external systems. Implements repositories.
4. **Presentation/API Layer** – Interfaces for users or other systems, like REST APIs or UIs.

---

✅ **In short:** DDD makes your software **reflect the real business**, keeps business logic at the center, and separates technical details into layers.


Implemented by: AGAESH KUMAR N SENTURVASAN

---

Features
Backend

Employee CRUD operations using Dapper.

Employee Number Generator for automatic ID assignment.

WorkingDays Enum and SkillSets support in Employee DTOs.

Salary calculation service with a dedicated interface.

Pagination and wildcard search in employee listings.

Fully refactored domain and database schema.

CORS enabled for development environments.

Dependency Injection for all services and repositories.

API versioning and robust error handling.


Got it, Agaesh! Based on your PR history for **cDNPayroll**, here’s a clear summary of the **frontend features** and instructions to run the app locally.

---

## **Frontend Features**

From your PRs, the frontend now includes:

1. **Employee Listing**

   * Displays all employees in a table (#19).
   * Supports **WorkingDays enum** and **SkillSets** (#12).

2. **Pagination and Wildcard Search**

   * Allows searching employees by any keyword.
   * Paginated results for better performance (#15).

3. **React Project Initialization**

   * Includes **ErrorBoundary** for handling frontend errors (#16).

4. **Interactive UI Components**

   * Employee table with concatenated first name + last name.
   * Contact & Address displayed neatly.
   * Skill sets shown in a separate column (#12).

5. **Employee CRUD Flow (UI only)**

   * Create Employee pop-up handled (#19).
   * Delete employee functionality integrated with backend (#19).

---

## **How to Run Locally**

### **Frontend (React)**

1. Open a terminal in the **frontend project folder** (React project root).
2. Install dependencies:

```bash
npm install
```

3. Start the development server:

```bash
npm run dev
```

4. Open your browser at `http://localhost:5173` (or the URL shown in the terminal).

---

### **Backend (ASP.NET)**

1. Open a terminal in the **backend project folder** (where your `.csproj` is).
2. Build the project:

```bash
dotnet build
```

3. Run the API:

```bash
dotnet run
```


4. Make sure the **frontend API URL** matches your backend URL in `.env` or API calls.

---
