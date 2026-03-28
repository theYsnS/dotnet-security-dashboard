# Security Monitoring Dashboard

[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-blue.svg)](https://docs.microsoft.com/aspnet/core)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Real-time security monitoring dashboard built with ASP.NET Core MVC. Provides centralized visibility into security events, network threats, vulnerability status, and system health with interactive charts and alerting.

## Features

- **Real-time Dashboard**: Live security event feed with auto-refresh
- **Threat Map**: Geographic visualization of attack origins
- **Vulnerability Tracker**: CVE tracking with severity classification
- **Alert Management**: Configurable alert rules with email/webhook notifications
- **User Management**: Role-based access control (Admin, Analyst, Viewer)
- **API Integration**: REST API for SIEM/SOAR tool integration
- **Report Generation**: PDF/CSV security reports on demand
- **Audit Logging**: Complete audit trail of all user actions

## Tech Stack

- **Backend**: ASP.NET Core 8.0, Entity Framework Core
- **Frontend**: Razor Views, Bootstrap 5, Chart.js
- **Database**: SQLite (dev) / SQL Server (prod)
- **Auth**: ASP.NET Core Identity

## Getting Started

```bash
git clone https://github.com/theYsnS/dotnet-security-dashboard.git
cd dotnet-security-dashboard
dotnet restore
dotnet run
```

Navigate to `https://localhost:5001`

## License

MIT License - see [LICENSE](LICENSE) for details.
