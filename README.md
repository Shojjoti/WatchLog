# 🎬 Watchlog

### Your Screen. Your Story. Your History.

Watchlog is a full-stack movie and TV series tracking platform designed for people who love watching films and television shows. It allows users to organize their watchlists, maintain a personal viewing diary, rate and review titles, explore content, and track their viewing habits through personalized statistics.

Inspired by platforms like Goodreads, Letterboxd, and Trakt, Watchlog combines personal media tracking with social networking features in one place.

---

## 📌 Project Overview

Watchlog aims to make entertainment tracking more organized, meaningful, and interactive.

Users can keep track of what they have watched, what they are currently watching, and what they plan to watch next. They can also record individual TV episodes, revisit their viewing history, share opinions through reviews, and discover what other users are watching.

The platform focuses on both personal tracking and community interaction.

## ✨ Key Features

### 1. User Authentication & Profile
- User registration and login.
- Secure authentication using JWT.
- Personalized user profiles.
- Profile information management.
- Privacy settings for user profiles.

### 2. Movie & TV Series Catalogue
- Browse movies and TV series.
- Search for titles.
- View detailed information about movies and series.
- Explore genres, release dates, descriptions, and posters.
- Browse TV seasons and individual episodes.
- Movie and TV metadata integration through TMDB API.

### 3. Personal Watchlist
- Add movies and TV series to a watchlist.
- Organize titles by watching status:
  - Plan to Watch
  - Currently Watching
  - Completed
  - Dropped
- Update or remove watchlist entries.
- Keep track of personal viewing progress.

### 4. Viewing History & Diary
- Record watched movies.
- Track individual TV episodes.
- Save viewing dates.
- Maintain a personal viewing diary.
- Record multiple viewing occasions for rewatches.

### 5. Ratings & Reviews
- Rate movies and TV series.
- Write personal reviews.
- Edit or delete personal reviews.
- Mark reviews containing spoilers.
- Explore reviews written by other users.

### 6. Statistics & Yearly Recap
- Track the number of movies watched.
- Calculate TV episodes watched.
- View monthly and yearly activity.
- Track completed TV series.
- Explore personal viewing patterns.
- Generate personalized yearly watching statistics.

### 7. Social Networking
- Follow and unfollow other users.
- Explore public profiles.
- View community activity.
- Interact with reviews and user-generated content.
- Build a community around movies and television.

---

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| HTML5 | Frontend structure |
| CSS3 | Styling |
| JavaScript | Frontend functionality |
| Bootstrap / Tailwind CSS | Responsive UI |
| C# | Backend programming |
| ASP.NET Core Web API | Backend API development |
| PostgreSQL | Relational database |
| Entity Framework Core | ORM and database management |
| Npgsql | PostgreSQL integration |
| ASP.NET Core Identity | User authentication management |
| JWT | Token-based authentication |
| TMDB API | Movie and TV series information |
| Chart.js | Statistics and data visualization |
| Git & GitHub | Version control |

---

## 🏗️ Project Architecture

Watchlog follows a layered architecture to keep the application organized, maintainable, and scalable.

```text
Watchlog/
│
├── backend/
│   ├── Watchlog.API/
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   └── Program.cs
│   │
│   ├── Watchlog.Core/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Interfaces/
│   │
│   ├── Watchlog.Application/
│   │   ├── DTOs/
│   │   ├── Services/
│   │   ├── Validators/
│   │   └── Interfaces/
│   │
│   ├── Watchlog.Infrastructure/
│   │   ├── Data/
│   │   ├── Configurations/
│   │   ├── Repositories/
│   │   ├── ExternalServices/
│   │   └── Migrations/
│   │
│   └── Watchlog.Tests/
│
├── frontend/
│   ├── css/
│   ├── js/
│   ├── images/
│   └── pages/
│
├── docs/
│   ├── SRS.md
│   ├── DATABASE.md
│   └── API_DOCUMENTATION.md
│
├── README.md
└── .gitignore
```

## 🗄️ Database Design

Watchlog uses PostgreSQL as its primary relational database.

The database is designed to manage users, media information, viewing activities, reviews, and social interactions.

### Main Database Entities

| Entity | Description |
|---|---|
| Users | Stores user account and profile information |
| Media | Stores movie and TV series information |
| Genres | Stores available media genres |
| MediaGenres | Connects media titles with genres |
| Seasons | Stores TV series season information |
| Episodes | Stores individual TV episodes |
| WatchlistItems | Manages users' watchlists and statuses |
| WatchEntries | Records individual viewing activities |
| Reviews | Stores ratings and written reviews |
| Follows | Manages user-following relationships |
| Collections | Stores custom media collections |
| CollectionItems | Connects media titles with collections |
| Comments | Stores comments on reviews |

Additional entities, such as Likes and Reports, may be introduced as social features are developed.

---

## 🔗 API Modules

The backend API is organized into functional modules.

| Module | Main Responsibilities |
|---|---|
| Authentication | Registration, login, and token management |
| Users | Profile management and privacy |
| Media | Movie and TV catalogue, search, and details |
| Watchlist | Watchlist creation and status updates |
| Watch History | Recording and retrieving viewing activities |
| Reviews | Ratings and written reviews |
| Statistics | Monthly and yearly viewing statistics |
| Social | Following, community feeds, and interactions |
| Collections | Creating and managing custom lists |

### Example API Endpoints

```http
POST   /api/auth/register
POST   /api/auth/login

GET    /api/users/me
PUT    /api/users/me

GET    /api/media
GET    /api/media/{id}
GET    /api/media/search?query=batman

GET    /api/watchlist
POST   /api/watchlist
PUT    /api/watchlist/{id}
DELETE /api/watchlist/{id}

GET    /api/watch-history
POST   /api/watch-history

GET    /api/reviews/media/{mediaId}
POST   /api/reviews

GET    /api/statistics/yearly/{year}
GET    /api/statistics/monthly/{year}
```

*These endpoints describe the planned API structure and are subject to change during implementation.*
---


### 3. Configure TMDB API

Obtain an API key from [The Movie Database (TMDB)](https://developer.themoviedb.org/docs).

Store the API credentials securely in your application configuration.

### 4. Install Dependencies

Restore the .NET project dependencies:

```bash
dotnet restore
```

### 5. Apply Database Migrations

After configuring the database connection and creating the initial migrations, apply them using:



## 🔐 Security Considerations

- Passwords are managed using secure ASP.NET Core Identity password hashing.
- JWT-based authentication protects authorized API endpoints.
- Database credentials and API keys are stored outside source control.
- Users can only modify their own personal records.
- Input validation is applied to user-submitted information.
- Privacy settings control the visibility of personal activity.

---

## 🧪 Testing

Testing is an important part of Watchlog development.

Planned testing areas include:

- User registration and authentication.
- Watchlist operations.
- Movie and episode tracking.
- Review creation and modification.
- Database relationships and constraints.
- API validation and error handling.
- Statistics calculation.
- Authorization and privacy rules.

---


## 🔮 Future Improvements

Potential future enhancements include:

- Personalized movie recommendations.
- Advanced filtering and discovery.
- Custom yearly watching challenges.
- Interactive community feeds.
- Achievement and milestone systems.
- Advanced viewing analytics.
- Improved recommendation algorithms.

---

## 🎯 Project Goal

The main goal of Watchlog is to develop a complete full-stack application that demonstrates practical knowledge of software architecture, REST API development, database design, authentication, third-party API integration, and modern frontend development.

It is designed as a portfolio project that demonstrates the ability to plan, develop, test, and maintain a real-world software application.

---

## 🙌 Acknowledgements

- [The Movie Database (TMDB)](https://www.themoviedb.org/) for movie and TV metadata.
- [ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/) for backend development.
- [PostgreSQL](https://www.postgresql.org/) for database management.
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/) for data access.

---

**Watchlog — Your Screen. Your Story. Your History.**
