# RateMyStay 🏨
Full-stack CRUD web application with .NET (API + backend) and Angular (frontend) — for hotel rating / review operations.  

## 🔎 Overview  
This project implements a full-stack CRUD (Create, Read, Update, Delete) web application for managing hotel ratings (or hotel data + ratings) through a RESTful API using .NET, with a client-side UI built using Angular.  

- Backend: .NET (C#) Web API — handles data storage, business logic, and REST endpoints.  
- Frontend: Angular — provides user interface to interact with hotel-rating data (list, add, update, delete, view).  
- Goal: Demonstrate end-to-end flow: from storing/managing data in backend to presenting/manipulating via frontend UI.  

## 📁 Repository Structure  

- /HotelRatingAPI ← .NET backend project
- /HotelRatingAPI.sln ← .NET solution file
- /hotel-rating-ui ← Angular frontend project
- README.md ← This documentation

# 
- **HotelRatingAPI**: Contains the .NET Web API and data models. This module provides REST endpoints for CRUD operations on hotel / rating data.  
- **hotel-rating-ui**: Angular project that consumes the REST API and provides UI for users to perform CRUD operations.  
  

### Prerequisites  
- .NET SDK (matching the project’s target .NET version)  
- Node.js + npm  
- Angular CLI (if not already installed)  

### Backend Setup  

1. Navigate to the `HotelRatingAPI` folder.  
2. Open the solution `HotelRatingAPI.sln`.  
3. Restore NuGet packages (or run `dotnet restore`).  
4. If database migrations are configured, apply them (e.g. `dotnet ef database update`).  
5. Build and run the API: `dotnet run`.  
6. The API should now be accessible (e.g. at `https://localhost:<port>/api/...`) depending on your configuration.  

### Frontend (Angular) Setup  

1. Navigate to the `hotel-rating-ui` folder.  
2. Install dependencies:  
   ```bash
   npm install
Serve the application locally:

```bash
  ng serve --open
The Angular app should now load (usually at http://localhost:4200) and communicate with the backend API.
```


# ⚙️ Technologies Used
- .NET (C#) Web API for backend REST services

- Entity Framework 

- Angular (TypeScript, HTML, CSS) for frontend UI

- REST architecture for frontend-backend communication

- JSON for data exchange between client and server


# 🧪 How to Extend / Customize
- You can adapt this project to other CRUD-based domains (e.g. product management, user management, reviews). Steps to customize:

- Modify backend models/controllers to match your domain entities.

- Update database context (if using EF) or data access logic accordingly.

- Reflect changes in Angular frontend: update models, services, components, UI layout & routing.

- Adjust configuration (e.g. API urls, ports) to match deployment or environment needs.


# 📄 License & Contributing
Feel free to fork / clone and extend. If you contribute, consider following best practices for commit history, branching, and documentation — especially when you add new features.

