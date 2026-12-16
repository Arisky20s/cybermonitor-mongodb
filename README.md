# CyberMonitor

**Security Event Monitoring System**

CyberMonitor is a desktop application focused on cybersecurity. It allows users to register, monitor, query, and manage cybersecurity events using a MongoDB Atlas database.

## Technologies

- C#
- .NET 8
- Windows Forms
- MongoDB Atlas
- MongoDB.Driver
- Git and GitHub

## Features

- Security event registration.
- Incident monitoring and filtering.
- Security incident status management.
- Detection of multiple failed login attempts.
- Security dashboard with statistics.
- Activity audit logging.

## Database

**Database name:** `CyberMonitorDB`

**Collections:**
- `security_events`
- `audit_logs`

## Project Structure

- `Models/` – Data models.
- `Data/` – MongoDB connection and configuration.
- `Services/` – Business logic and database operations.
- `Forms/` – Windows Forms user interface.
- `Helpers/` – Validation and utility functions.

## Development Team

- **Member 1:** Backend and MongoDB development.
- **Member 2:** User interface and threat detection.

## Project Status

In development.

## Purpose

This project aims to demonstrate the practical application of NoSQL database concepts and basic cybersecurity monitoring techniques.
