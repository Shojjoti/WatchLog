# Software Requirements Specification (SRS)

# Watchlog
### Your Screen. Your Story. Your History.

| Document Information | Details |
|---|---|
| Project Name | Watchlog |
| Document Type | Software Requirements Specification |
| Version | 1.0 |
| Project Type | Full-Stack Web Application |
| Backend | ASP.NET Core Web API (C#) |
| Frontend | HTML, CSS, JavaScript |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| External API | TMDB API |
| Architecture | Layered Architecture |

---

# 1. Introduction

## 1.1 Purpose

The purpose of this document is to define the functional and non-functional requirements of Watchlog, a web-based movie and TV series tracking platform.

Watchlog allows users to manage their entertainment activities by maintaining personal watchlists, recording viewing history, tracking TV episodes, rating and reviewing content, and exploring viewing statistics.

The platform also introduces social networking features that allow users to follow others, discover public profiles, and interact with community content.

This document provides a clear guideline for the design, development, implementation, and testing of the Watchlog application.

## 1.2 Project Scope

Watchlog is designed as a centralized platform for managing and sharing movie and television viewing experiences.

The system will provide two major categories of functionality:

**Personal Tracking**
- Manage personal movie and TV watchlists.
- Record movie viewing history.
- Track individual TV episodes.
- Maintain personal ratings and reviews.
- View monthly and yearly statistics.
- Organize movies and series into custom collections.

**Social Interaction**
- Create and manage user profiles.
- Follow and unfollow other users.
- Explore public profiles.
- View community activity.
- Like and comment on reviews.
- Manage privacy settings.

The application will use TMDB API to retrieve movie and television metadata, while PostgreSQL will store user information, personal tracking records, reviews, and social interactions.

## 1.3 Objectives

The primary objectives of Watchlog are:

1. Develop a user-friendly platform for tracking movies and TV series.
2. Provide an organized personal viewing diary.
3. Allow users to track individual TV episodes and series progress.
4. Provide meaningful viewing statistics and yearly recaps.
5. Encourage community interaction through reviews and social features.
6. Demonstrate practical knowledge of full-stack application development.
7. Implement secure authentication, database relationships, and layered software architecture.

## 1.4 Intended Audience

This document is intended for:

- Project developers.
- Software testers.
- Project supervisors.
- UI/UX designers.
- Academic evaluators.
- Future contributors.

## 1.5 Definitions and Abbreviations

| Term | Description |
|---|---|
| Watchlist | A collection of titles a user plans to watch or is watching |
| Watch Entry | A record of a particular viewing occasion |
| Media | A movie or TV series |
| TMDB | The Movie Database |
| API | Application Programming Interface |
| JWT | JSON Web Token |
| ORM | Object Relational Mapping |
| CRUD | Create, Read, Update, Delete |
| SRS | Software Requirements Specification |
| UI | User Interface |
| DBMS | Database Management System |

---

# 2. Overall Description

## 2.1 Product Perspective

Watchlog is a standalone web application consisting of a frontend, backend API, relational database, and external media metadata service.

The frontend communicates with the backend through RESTful APIs. The backend processes requests, applies business logic, manages authentication, and interacts with PostgreSQL through Entity Framework Core.

TMDB API provides external movie and TV series information.

### System Overview

User → Frontend → ASP.NET Core Web API → Application Services → Infrastructure Layer → PostgreSQL

The backend also communicates with TMDB API to retrieve media information.

## 2.2 Product Functions

The major functions of Watchlog include:

- User registration and authentication.
- User profile management.
- Movie and TV series discovery.
- Media search and filtering.
- Personal watchlist management.
- Movie viewing history.
- TV episode tracking.
- Ratings and reviews.
- Monthly and yearly statistics.
- Custom collections.
- Social networking.
- Community interactions.
- Privacy management.

## 2.3 User Classes

### 2.3.1 Guest User

A guest user is someone who visits Watchlog without creating an account.

Permissions:
- View the landing page.
- Explore publicly available movie and TV information.
- Search for media titles.
- View public user profiles and public reviews.

A guest user cannot manage personal watchlists or viewing history.

### 2.3.2 Registered User

A registered user has an authenticated account.

Permissions:
- Manage personal profiles.
- Add and remove watchlist items.
- Track movies and TV episodes.
- Record viewing history.
- Rate and review media.
- Create custom collections.
- Follow other users.
- Interact with public content.
- View personal statistics.
- Configure privacy settings.

### 2.3.3 Administrator

An administrator is responsible for platform moderation and management.

Planned permissions:
- Review reported content.
- Manage inappropriate user-generated content.
- Monitor platform activity.
- Handle user reports.
- Manage moderation-related actions.

Administrative features may be introduced in a later development phase.

## 2.4 Operating Environment

The application is expected to operate in the following environment:

| Component | Environment |
|---|---|
| Frontend | Modern web browsers |
| Backend | ASP.NET Core |
| Programming Language | C# |
| Database | PostgreSQL |
| Database Deployment | Docker |
| ORM | Entity Framework Core |
| External Service | TMDB API |
| Development IDE | Visual Studio / Visual Studio Code |
| Version Control | Git and GitHub |
| Operating System | Windows, Linux, or macOS |

## 2.5 Design Constraints

- The backend must use ASP.NET Core Web API.
- PostgreSQL must be used as the primary database.
- Entity Framework Core must handle database operations.
- Authentication must use secure password hashing and JWT-based authorization.
- External movie and TV metadata must be retrieved through TMDB API.
- The application must follow a layered architecture.
- Sensitive credentials must not be committed to the source repository.
- The frontend must support responsive layouts.

## 2.6 Assumptions and Dependencies

- Users have access to an internet connection.
- Users have a supported modern web browser.
- TMDB API is available for retrieving media information.
- PostgreSQL is running and accessible to the backend.
- Docker is available in the development environment.
- Users provide valid information during registration.
- External API availability may affect media search and metadata retrieval.

---

# 3. Functional Requirements

Functional requirements describe what the Watchlog system must do.

Priority definitions:

- **Must:** Essential for the first usable version.
- **Should:** Important, but can be implemented after core functionality.
- **Could:** Optional enhancement.

## 3.1 User Authentication and Profile Management

| ID | Requirement | Priority |
|---|---|---|
| FR-01 | The system shall allow new users to register using a username, email, and password. | Must |
| FR-02 | The system shall allow registered users to log in securely. | Must |
| FR-03 | The system shall allow users to log out. | Must |
| FR-04 | The system shall allow users to view and update their profiles. | Must |
| FR-05 | The system shall allow users to change their passwords. | Should |
| FR-06 | The system shall allow users to upload profile pictures. | Should |
| FR-07 | The system shall allow users to configure profile privacy. | Should |

## 3.2 Movie and TV Series Catalogue

| ID | Requirement | Priority |
|---|---|---|
| FR-08 | The system shall display available movies. | Must |
| FR-09 | The system shall display available TV series. | Must |
| FR-10 | The system shall allow users to search for movies and TV series by title. | Must |
| FR-11 | The system shall display detailed information about selected media. | Must |
| FR-12 | The system shall display movie posters, descriptions, genres, and release information when available. | Must |
| FR-13 | The system shall allow users to filter media by genre and release year. | Should |
| FR-14 | The system shall display seasons and episodes of TV series. | Must |
| FR-15 | The system shall retrieve media metadata from TMDB API. | Must |

## 3.3 Watchlist Management

| ID | Requirement | Priority |
|---|---|---|
| FR-16 | The system shall allow users to add movies and TV series to their watchlists. | Must |
| FR-17 | The system shall allow users to view their personal watchlists. | Must |
| FR-18 | The system shall allow users to update the status of watchlist items. | Must |
| FR-19 | The system shall support Planned, Watching, Completed, and Dropped statuses. | Must |
| FR-20 | The system shall allow users to remove items from their watchlists. | Must |
| FR-21 | The system shall prevent duplicate active watchlist entries for the same user and media title. | Must |

## 3.4 Viewing History and Diary

| ID | Requirement | Priority |
|---|---|---|
| FR-22 | The system shall allow users to record a movie as watched. | Must |
| FR-23 | The system shall allow users to record the date of viewing. | Must |
| FR-24 | The system shall allow users to track individual TV episodes. | Must |
| FR-25 | The system shall maintain a personal viewing history. | Must |
| FR-26 | The system shall allow users to record multiple viewing occasions for the same movie. | Should |
| FR-27 | The system shall allow users to record multiple viewing occasions for the same TV episode. | Should |
| FR-28 | The system shall allow users to view and manage their viewing diary. | Must |

## 3.5 Ratings and Reviews

| ID | Requirement | Priority |
|---|---|---|
| FR-29 | The system shall allow users to rate movies and TV series. | Must |
| FR-30 | The system shall allow users to write reviews. | Must |
| FR-31 | The system shall allow users to edit their own reviews. | Must |
| FR-32 | The system shall allow users to delete their own reviews. | Must |
| FR-33 | The system shall allow users to mark reviews as containing spoilers. | Should |
| FR-34 | The system shall display public reviews associated with media titles. | Must |

## 3.6 Statistics and Yearly Recap

| ID | Requirement | Priority |
|---|---|---|
| FR-35 | The system shall calculate the total number of movie viewing events. | Must |
| FR-36 | The system shall calculate the total number of TV episode viewing events. | Must |
| FR-37 | The system shall calculate monthly viewing activity. | Must |
| FR-38 | The system shall generate yearly viewing statistics. | Must |
| FR-39 | The system shall identify completed TV series based on released episodes. | Should |
| FR-40 | The system shall display viewing duration when reliable runtime information is available. | Should |
| FR-41 | The system shall display users' most-watched genres. | Should |
| FR-42 | The system shall generate a personalized yearly recap. | Should |

## 3.7 Social Networking

| ID | Requirement | Priority |
|---|---|---|
| FR-43 | The system shall allow users to follow other users. | Should |
| FR-44 | The system shall allow users to unfollow other users. | Should |
| FR-45 | The system shall allow users to explore public profiles. | Should |
| FR-46 | The system shall display activity from followed users according to privacy settings. | Should |
| FR-47 | The system shall allow users to like reviews. | Could |
| FR-48 | The system shall allow users to comment on reviews. | Could |
| FR-49 | The system shall allow users to report inappropriate content. | Should |

## 3.8 Custom Collections

| ID | Requirement | Priority |
|---|---|---|
| FR-50 | The system shall allow users to create custom media collections. | Should |
| FR-51 | The system shall allow users to add or remove media from their collections. | Should |
| FR-52 | The system shall allow users to update collection names and descriptions. | Should |
| FR-53 | The system shall allow users to make collections public or private. | Should |

---

# 4. Non-Functional Requirements

Non-functional requirements describe how well the system should operate.

## 4.1 Performance

| ID | Requirement |
|---|---|
| NFR-01 | The application should respond to normal API requests within a reasonable time under typical development workloads. |
| NFR-02 | Media search results should be returned efficiently. |
| NFR-03 | Database queries should use appropriate indexes. |
| NFR-04 | The application should support multiple users accessing the system simultaneously. |
| NFR-05 | External API requests should handle delays and failures gracefully. |

## 4.2 Security

| ID | Requirement |
|---|---|
| NFR-06 | User passwords must be securely hashed using ASP.NET Core Identity. |
| NFR-07 | Protected API endpoints must require valid authentication. |
| NFR-08 | Users must not access or modify another user's private records. |
| NFR-09 | Sensitive configuration values must not be exposed in source code. |
| NFR-10 | The application must validate user inputs. |
| NFR-11 | Authentication tokens must be handled securely. |
| NFR-12 | API access must be protected against unauthorized requests. |

## 4.3 Usability

| ID | Requirement |
|---|---|
| NFR-13 | The user interface must be easy to understand and navigate. |
| NFR-14 | The application must provide clear validation and error messages. |
| NFR-15 | The application must follow a consistent dark cinematic design. |
| NFR-16 | Important user actions should require minimal navigation. |

## 4.4 Reliability and Availability

| ID | Requirement |
|---|---|
| NFR-17 | The application must handle unexpected errors without exposing sensitive technical information. |
| NFR-18 | Database operations must maintain data consistency. |
| NFR-19 | Failed external API requests must not cause the entire application to crash. |
| NFR-20 | The system should support database backup and recovery procedures. |

## 4.5 Maintainability

| ID | Requirement |
|---|---|
| NFR-21 | The backend must follow a layered architecture. |
| NFR-22 | Application logic must be separated from API controllers and database access. |
| NFR-23 | Database changes must be managed through Entity Framework Core migrations. |
| NFR-24 | The source code must follow consistent naming conventions. |
| NFR-25 | Important application modules should have automated tests. |

## 4.6 Scalability

| ID | Requirement |
|---|---|
| NFR-26 | The database design should support future feature expansion. |
| NFR-27 | The application should allow additional social features without major architectural changes. |
| NFR-28 | The API should support future deployment and increased user traffic. |

## 4.7 Compatibility

| ID | Requirement |
|---|---|
| NFR-29 | The frontend should support modern versions of Chrome, Edge, and Firefox. |
| NFR-30 | The interface should work on desktop, tablet, and mobile screens. |

---

# 5. Business Rules

The following rules define how the Watchlog application should process user activities.

| ID | Business Rule |
|---|---|
| BR-01 | A user can have only one active watchlist record for a particular media title. |
| BR-02 | A user can watch the same movie multiple times. Each viewing must be recorded separately. |
| BR-03 | TV series progress must be calculated using individual episode viewing records. |
| BR-04 | A user can rewatch an already watched episode. Each occasion must be recorded separately. |
| BR-05 | Yearly statistics must use the actual viewing date, not the media release date. |
| BR-06 | A TV series should be considered completed only when all currently released, included episodes have been watched at least once. |
| BR-07 | A user can maintain only one current review per media title. |
| BR-08 | Users can only edit or delete their own reviews and personal records. |
| BR-09 | Private user activity must not appear in public community feeds. |
| BR-10 | A user cannot follow their own account. |
| BR-11 | A collection must belong to its creator. |
| BR-12 | A user cannot add the same media title multiple times to the same collection. |
| BR-13 | Ratings must be within the allowed range of 0.5 to 5.0. |
| BR-14 | A TV episode must belong to a valid season and series. |
| BR-15 | Movie viewing records must not reference TV episodes. |

---

# 6. External Interface Requirements

## 6.1 User Interface

The application will use a dark cinematic interface.

### Main Pages

1. Landing Page
2. Login Page
3. Registration Page
4. Dashboard
5. Explore Movies and TV Series
6. Movie Details
7. TV Series Details
8. Watchlist
9. My Diary
10. Statistics
11. User Profile
12. Community Feed

### Navigation

The primary navigation menu will contain:

- Dashboard
- Explore
- Watchlist
- My Diary
- Statistics
- Community
- My Profile

## 6.2 Software Interfaces

| Interface | Purpose |
|---|---|
| ASP.NET Core Web API | Handles frontend requests |
| PostgreSQL | Stores application data |
| Entity Framework Core | Manages database operations |
| TMDB API | Retrieves movie and TV metadata |
| JWT | Provides token-based authentication |
| Chart.js | Displays viewing statistics |

## 6.3 Communication Interfaces

- Frontend and backend communication will use HTTP/HTTPS.
- Backend APIs will follow REST principles.
- Data will be exchanged using JSON.
- PostgreSQL communication will use the configured database connection.
- External metadata will be retrieved through TMDB API.

---

# 7. Database Requirements

## 7.1 Database Management System

Watchlog will use PostgreSQL as its primary database management system.

The database will be named:

`watchlog_db`

The development database environment will use Docker to simplify setup and maintain consistency across development environments.

## 7.2 Main Database Entities

| Entity | Purpose |
|---|---|
| Users | User account and profile information |
| Media | Movie and TV series information |
| Genres | Available media genres |
| MediaGenres | Many-to-many media and genre relationship |
| Seasons | TV series season information |
| Episodes | Individual TV episodes |
| WatchlistItems | Personal watchlist information |
| WatchEntries | Viewing history records |
| Reviews | User ratings and reviews |
| Follows | User-following relationships |
| Collections | Custom media collections |
| CollectionItems | Media items inside collections |
| Comments | Comments on reviews |

## 7.3 Database Integrity

- Every user must have a unique identifier.
- Email addresses and usernames must be unique.
- Every media title must have a unique TMDB identifier within its media type.
- Foreign key relationships must maintain referential integrity.
- Duplicate watchlist entries must be prevented.
- Duplicate collection items must be prevented.
- Ratings must follow the defined validation rules.
- Viewing records must reference valid media or episodes.
- Appropriate indexes must be created for frequently queried fields.

---

# 8. System Architecture

Watchlog will follow a layered architecture to separate responsibilities.

## 8.1 Presentation Layer

**Project:** Watchlog.API

Responsibilities:
- Handle HTTP requests.
- Manage API controllers.
- Apply authentication and authorization.
- Validate incoming requests.
- Return appropriate API responses.

## 8.2 Application Layer

**Project:** Watchlog.Application

Responsibilities:
- Implement application services.
- Process business logic.
- Manage DTOs.
- Apply validation rules.
- Coordinate application operations.

## 8.3 Core Layer

**Project:** Watchlog.Core

Responsibilities:
- Define domain entities.
- Define enums.
- Define core interfaces.
- Represent the main business concepts.

## 8.4 Infrastructure Layer

**Project:** Watchlog.Infrastructure

Responsibilities:
- Manage PostgreSQL connections.
- Implement Entity Framework Core configurations.
- Handle repositories.
- Manage database migrations.
- Integrate with TMDB API.
- Implement external service communication.

## 8.5 Testing Layer

**Project:** Watchlog.Tests

Responsibilities:
- Unit testing.
- Service testing.
- API testing.
- Database-related testing.
- Validation of business rules.

---

# 9. Use Case Overview

## 9.1 Guest User Use Cases

- View landing page.
- Browse public media information.
- Search movies and TV series.
- View public profiles and reviews.

## 9.2 Registered User Use Cases

- Register and log in.
- Update personal profile.
- Search and explore media.
- Add movies and series to watchlists.
- Update watching status.
- Record movie viewings.
- Track individual episodes.
- Rate and review media.
- View personal statistics.
- Create custom collections.
- Follow other users.
- Interact with community content.
- Configure privacy settings.

## 9.3 Administrator Use Cases

- Review reported content.
- Moderate inappropriate content.
- Manage moderation-related actions.

---

# 10. Acceptance Criteria

The first usable version of Watchlog will be considered successful when the following conditions are met:

1. A user can successfully register and log in.
2. Authenticated users can manage their profiles.
3. Users can search for movies and TV series.
4. Media details can be retrieved and displayed.
5. Users can add titles to their watchlists.
6. Users can update their watchlist statuses.
7. Users can record movie viewing history.
8. Users can track individual TV episodes.
9. Users can submit ratings and reviews.
10. Users can view their personal viewing statistics.
11. Unauthorized users cannot modify protected records.
12. PostgreSQL correctly stores and retrieves application data.
13. The frontend works on common desktop and mobile screen sizes.

Social features and advanced yearly recaps will be evaluated in later development phases.

---

# 11. Future Enhancements

The following features may be considered for future releases:

- Personalized media recommendations.
- AI-assisted movie discovery.
- Advanced search and filtering.
- Watching challenges and achievements.
- Detailed viewing analytics.
- Personalized yearly recap cards.
- Enhanced community feeds.
- Notification systems.
- Advanced collection customization.
- Mobile application support.

---

# 12. Conclusion

Watchlog aims to provide a complete platform for organizing, tracking, and sharing movie and TV series viewing experiences.

By combining personal viewing history, watchlist management, ratings, reviews, statistics, and social networking, the platform provides more than a simple media catalogue.

The project will demonstrate practical software engineering concepts through ASP.NET Core Web API, C#, PostgreSQL, Entity Framework Core, REST API development, external API integration, and layered architecture.

This SRS document will serve as the primary requirements reference throughout the design, development, testing, and maintenance of Watchlog.

---

**End of Document**

*Watchlog — Your Screen. Your Story. Your History.*