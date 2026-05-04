## Game Store API

A modern RESTful API for managing a video game store, built with ASP.NET Core 8, Entity Framework Core, and PostgreSQL. This project demonstrates best practices in API design, including data validation, DTOs, entity mapping, and database migrations.

## 🎮 Project Overview

GameStore API is a fully functional backend service that enables users to:
- Browse and search games in the store catalog
- Create new game listings
- Update game information
- Delete games from the catalog
- Manage game genres

The API enforces data validation at the DTO level and uses Entity Framework Core for database operations with PostgreSQL as the persistent data store.

## 🛠️ Technology Stack

| Component | Technology | Version |
|-----------|-----------|---------|
| Framework | ASP.NET Core | 8.0 |
| ORM | Entity Framework Core | 8.0 |
| Database | PostgreSQL | 8.0 (Npgsql) |
| Language | C# | Latest (.NET 8) |
| API Style | Minimal APIs | ASP.NET Core |
| Validation | Data Annotations | Built-in |

## 📁 Project Structure

```
GameStore.Api/
├── Entities/              # Domain models
│   ├── Game.cs           # Game entity with genre association
│   └── Genre.cs          # Genre entity
├── Data/                 # Data access layer
│   ├── GameStoreContext.cs    # Entity Framework DbContext
│   ├── DataExtensions.cs      # Data service extensions
│   └── Migrations/            # Database schema versions
├── Dtos/                 # Data Transfer Objects
│   ├── CreateGameDto.cs       # DTO for creating games
│   ├── UpdateGameDto.cs       # DTO for updating games
│   ├── GameSummaryDto.cs      # DTO for listing games
│   └── GameDetailsDto.cs      # DTO for game details
├── Endpoints/            # API route handlers
│   └── GamesEndpoints.cs      # Game CRUD operations
├── Mapping/              # Entity to DTO mapping logic
│   └── GameMapping.cs         # Conversion methods
├── Program.cs            # Application startup & configuration
└── appsettings*.json     # Configuration files
```

## ✨ Key Features

### 1. **Data Validation**
- Games must have a name (max 50 characters)
- Price must be between 1 and 200
- Genre association is required
- Release date is mandatory

### 2. **Entity Relationships**
- Games belong to a Genre (one-to-many relationship)
- Pre-seeded genres: Fighting, Sports, Racing, Family

### 3. **RESTful API Design**
- Parameter validation middleware
- Proper HTTP status codes (200, 201, 204, 404)
- Efficient querying with no-tracking for read operations
- Entity change tracking for mutations

### 4. **Database Management**
- Automatic migrations on startup
- Seed data for genres
- PostgreSQL as the database backend


## 📡 API Endpoints

All endpoints are under the `/games` route group.

### Get All Games
```
GET /games
```
Returns a list of all games with their genre information.

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Street Fighter 6",
    "genreName": "Fighting",
    "price": 59.99
  }
]
```

### Get Game by ID
```
GET /games/{id}
```
Returns detailed information about a specific game.

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "Street Fighter 6",
  "genreId": 1,
  "genreName": "Fighting",
  "price": 59.99,
  "releaseDate": "2023-06-02"
}
```

**Response (404 Not Found):** Game not found

### Create a Game
```
POST /games
Content-Type: application/json

{
  "name": "Elden Ring",
  "genreId": 1,
  "price": 59.99,
  "releaseDate": "2022-02-25"
}
```

**Request Validation:**
- `name`: Required, max 50 characters
- `genreId`: Required, must exist in database
- `price`: Required, between 1 and 200
- `releaseDate`: Required

**Response (201 Created):** Game created successfully

### Update a Game
```
PUT /games/{id}
Content-Type: application/json

{
  "name": "Updated Game Name",
  "genreId": 2,
  "price": 49.99,
  "releaseDate": "2023-01-01"
}
```

**Response (204 No Content):** Game updated successfully

**Response (404 Not Found):** Game not found

### Delete a Game
```
DELETE /games/{id}
```

**Response (204 No Content):** Game deleted successfully

## 📊 Data Models

### Game Entity
```csharp
public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }
    
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
}
```

### Genre Entity
```csharp
public class Genre
{
    public int Id { get; set; }
    public required string Name { get; set; }
}
```

**Pre-seeded Genres:**
- 1: Fighting
- 2: Sports
- 3: Racing
- 4: Family

### DTOs (Data Transfer Objects)

**CreateGameDto** - Used for creating new games
- Name (string, required, max 50 chars)
- GenreId (int, required)
- Price (decimal, required, 1-200 range)
- ReleaseDate (DateOnly, required)

**UpdateGameDto** - Used for updating games
- Same fields as CreateGameDto

**GameSummaryDto** - Used in list responses
- Id, Name, GenreName, Price

**GameDetailsDto** - Used in single game responses
- Id, Name, GenreId, GenreName, Price, ReleaseDate

## 🏗️ Architecture

### Layered Architecture
The application follows a clean layered architecture:

```
API Layer (Endpoints)
    ↓
Mapping Layer (DTOs ↔ Entities)
    ↓
Data Access Layer (Entity Framework)
    ↓
Database (PostgreSQL)
```

### Key Design Patterns

1. **DTO Pattern**: DTOs separate the internal domain model from the public API contract
2. **Dependency Injection**: Services are injected via constructor parameters
3. **Entity Mapping**: Extensions convert between entities and DTOs
4. **Minimal APIs**: Lightweight, fast API endpoint definitions
5. **Parameter Validation Middleware**: Automatic request validation

### Data Access Pattern
- Uses Entity Framework Core's DbContext pattern
- Async/await for all database operations
- No-tracking queries for read operations (performance optimization)
- Change tracking for mutations (Create, Update, Delete)

## 🔌 Extension Points

The `DataExtensions.cs` provides convenient helper methods:
- Database initialization and migration on startup
- Can be extended with additional data services

