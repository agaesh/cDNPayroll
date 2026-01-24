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
- Swagger / OpenAPI

### Frontend
- ReactJS
- React Router
- Protected Routes
- Axios (REST API calls)
- HTML5 / CSS3

---

## Architecture Overview

The backend follows a **partial Clean Architecture approach** to ensure clear separation of concerns, maintainability, and testability, while keeping the solution **simple and practical** for the scope of this assessment.

Instead of implementing every possible Clean Architecture pattern in full depth (such as CQRS with MediatR, complex domain events, or multiple abstraction layers), the architecture focuses on the **core principles** that bring the most value for a small-to-medium payroll system.

### Why Partial Clean Architecture Was Chosen

* The system is **relatively simple** (employee management and payroll calculation), so a fully layered and over-engineered architecture would add unnecessary complexity.
* The goal of this assessment is to demonstrate **good design principles**, not excessive abstraction.
* A partial implementation keeps the codebase:

  * Easier to understand
  * Faster to develop
  * Easier to maintain and review

### Applied Clean Architecture Principles

The solution is structured into logical layers with **clear responsibilities**:

* **Domain Layer**

  * Contains core business entities and business rules
  * Independent of frameworks and external libraries
  * Represents the heart of the payroll system

* **Application Layer**

  * Contains use cases and application logic
  * Defines interfaces for repositories and services
  * Coordinates business rules without knowing implementation details

* **Infrastructure Layer**

  * Contains technical implementations such as:

    * Dapper repositories
    * SQL Server data access
  * Depends on the Application layer abstractions

* **API (Presentation) Layer**

  * Exposes RESTful endpoints
  * Handles HTTP requests, responses, and validation
  * Communicates only with the Application layer

### Design Decisions

* **Dapper** is used instead of Entity Framework to:

  * Keep data access lightweight and performant
  * Provide full control over SQL queries
* **Dependency Inversion** is applied by:

  * Defining interfaces in the Application layer
  * Implementing them in the Infrastructure layer
* **Unit testing** focuses on:

  * Domain logic
  * Application services

### Summary

This partial Clean Architecture approach balances **clean design** with **practical implementation**, ensuring the system is:

* Easy to test
* Easy to extend
* Suitable for real-world development timelines

It demonstrates architectural understanding while remaining aligned with the scope and requirements of the assessment.

---

This architecture was intentionally kept simple to match the functional scope of the system while still following industry best practices.


Implemented by: AGAESH KUMAR N SENTURVASAN

---

## Task 1: Backend – Database Connection Setup (Completed)

* Installed required MySQL database dependency.
* Configured MySQL connection string in `appsettings.json`.
* Created `DapperContext` to manage database configuration.
* `DapperContext` is responsible only for creating and providing MySQL database connections.
* Registered `DapperContext` with Dependency Injection so connections can be created when needed.
 See Full Review Here: https://github.com/agaesh/cDNPayroll/pull/2
---

##Task 2: Database Migration Setup (Completed)***

Designed a normalized MySQL database schema based on business requirements.
Implemented initial SQL migration scripts to:

* Create core tables (Employees, Skills, EmployeeSkills) with primary keys and constraints.
* Applied composite primary keys in junction tables to prevent duplicate relationships.
* Enforced data integrity using foreign key constraints and cascading deletes.
* Ensured migration scripts are idempotent where applicable (safe to re-run).
* Organized migration scripts in a dedicated Migrations folder for versioned execution.

### Database Migrations

Migration scripts can be executed manually during development.  
For production, migrations are typically handled automatically as part of the CI/CD pipeline.

See full review [here](https://github.com/agaesh/cDNPayroll/pull/3).

---
