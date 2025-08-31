# 📦 Package Issue Tracker

A full-stack UPS package issue tracking application that logs package delivery problems and uses AI to suggest resolutions. Built with .NET 8 Web API and Angular 17.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=.net)
![Angular](https://img.shields.io/badge/Angular-17-DD0031?style=for-the-badge&logo=angular)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)

## 🚀 Quick Start

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Run with Docker
```bash
git clone https://github.com/yourusername/package-issue-tracker.git
cd package-issue-tracker
docker compose up --build
```

### Access the Application
- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:7001
- **Swagger**: http://localhost:7001/swagger

## 🏗️ Tech Stack

### Backend
- .NET 8 Web API
- Entity Framework Core
- SQLite Database
- Repository Pattern

### Frontend
- Angular 17
- Angular Material
- TypeScript
- Reactive Forms

## 📋 Features

- Create, read, update, delete package issues
- AI-powered resolution suggestions
- Statistics dashboard
- Responsive design
- Docker containerization

## 🔧 API Endpoints

- `GET /api/packageissues` - Get all issues
- `POST /api/packageissues` - Create issue
- `PUT /api/packageissues/{id}` - Update issue
- `DELETE /api/packageissues/{id}` - Delete issue
- `POST /api/packageissues/{id}/ai-suggest` - Get AI suggestion
- `GET /api/packageissues/statistics` - Get statistics

## 📁 Project Structure

```
package-issue-tracker/
├── backend/PackageIssueTracker.API/
├── frontend/package-issue-tracker-ui/
├── docker-compose.yml
└── README.md
```

## 🐳 Docker Versions

- **Version 1**: `docker compose up --build` (Ports: 4200, 7001)
- **Version 2**: `docker compose -f docker-compose-v2.yml up --build` (Ports: 4201, 7002)

## 📝 License

MIT License - see [LICENSE](LICENSE) file for details.
