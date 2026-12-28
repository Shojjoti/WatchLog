# Watchlog – API Documentation

## 1. Overview

Watchlog provides a RESTful Web API built with ASP.NET Core Web API and C#.

The API handles communication between the frontend application, PostgreSQL database, and external TMDB service.

The API supports user authentication, media discovery, watchlist management, viewing history, reviews, statistics, and social interactions.

### API Information

| Property | Value |
|---|---|
| Project | Watchlog |
| API Type | RESTful Web API |
| Backend Framework | ASP.NET Core |
| Programming Language | C# |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Authentication | JWT |
| Response Format | JSON |
| External API | TMDB |

---

## 2. Base URL

During local development, the API base URL will be provided by the ASP.NET Core application.

Example:

```text
https://localhost:7001/api
```

The actual port may differ depending on the launch configuration.

---

## 3. HTTP Methods

| Method | Purpose |
|---|---|
| GET | Retrieve data |
| POST | Create a new resource |
| PUT | Update an existing resource |
| PATCH | Partially update a resource, where supported |
| DELETE | Delete a resource |

---

## 4. Authentication and Authorization

Watchlog uses ASP.NET Core Identity for user management and JWT for API authentication.

After a successful login, the API returns an access token.

Protected endpoints require the following HTTP header:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

### Authorization Levels

| User Type | Access |
|---|---|
| Guest | Public endpoints |
| Registered User | Authenticated endpoints |
| Administrator | Authorized moderation endpoints |

Users can only manage their own personal records unless a specific public interaction is permitted.

---

# 5. Authentication APIs

Base route: `/api/auth`

## 5.1 Register User

**Endpoint:**

```http
POST /api/auth/register
```

**Description:** Creates a new Watchlog account.

**Request Body:**

```json
{
  "username": "moviefan",
  "email": "user@example.com",
  "password": "StrongPassword123!"
}
```

**Successful Response: 201 Created**

```json
{
  "message": "Registration successful."
}
```

**Possible Errors:**
- 400 Bad Request – Invalid registration information.
- 409 Conflict – Username or email already exists.

## 5.2 Login User

**Endpoint:**

```http
POST /api/auth/login
```

**Description:** Authenticates an existing user.

**Request Body:**

```json
{
  "email": "user@example.com",
  "password": "StrongPassword123!"
}
```

**Successful Response: 200 OK**

```json
{
  "accessToken": "JWT_ACCESS_TOKEN",
  "tokenType": "Bearer",
  "expiresIn": 3600,
  "user": {
    "userId": "00000000-0000-0000-0000-000000000001",
    "username": "moviefan",
    "email": "user@example.com"
  }
}
```

**Possible Errors:**
- 400 Bad Request – Missing or invalid fields.
- 401 Unauthorized – Invalid credentials.

## 5.3 Refresh Token

**Endpoint:**

```http
POST /api/auth/refresh
```

**Description:** Issues a new access token using a valid refresh token.

**Request Body:**

```json
{
  "refreshToken": "REFRESH_TOKEN"
}
```

**Successful Response: 200 OK**

```json
{
  "accessToken": "NEW_ACCESS_TOKEN",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

A secure refresh-token implementation must validate, rotate, and revoke refresh tokens appropriately.

## 5.4 Logout

**Endpoint:**

```http
POST /api/auth/logout
```

**Description:** Ends the authenticated session and revokes the associated refresh token when refresh-token functionality is implemented.

**Authentication:** Required.

**Successful Response: 200 OK**

```json
{
  "message": "Logout successful."
}
```

---

# 6. User Profile APIs

Base route: `/api/users`

## 6.1 Get Current User Profile

**Endpoint:**

```http
GET /api/users/me
```

**Description:** Retrieves the authenticated user's profile.

**Authentication:** Required.

**Successful Response: 200 OK**

```json
{
  "userId": "00000000-0000-0000-0000-000000000001",
  "username": "moviefan",
  "email": "user@example.com",
  "bio": "Movies and series enthusiast.",
  "profileImage": null,
  "isPrivate": false
}
```

## 6.2 Update Profile

**Endpoint:**

```http
PUT /api/users/me
```

**Description:** Updates the authenticated user's profile information.

**Authentication:** Required.

**Request Body:**

```json
{
  "username": "cinemafan",
  "bio": "Exploring the world of cinema.",
  "isPrivate": false
}
```

**Successful Response: 200 OK**

```json
{
  "message": "Profile updated successfully."
}
```

## 6.3 Get Public User Profile

**Endpoint:**

```http
GET /api/users/{userId}
```

**Description:** Retrieves information from a public user profile, subject to privacy settings.

**Successful Response: 200 OK**

```json
{
  "userId": "00000000-0000-0000-0000-000000000001",
  "username": "moviefan",
  "bio": "Movies and series enthusiast.",
  "isPrivate": false
}
```

---

# 7. Media APIs

Base route: `/api/media`

These endpoints manage movie and TV series information.

## 7.1 Get All Media

**Endpoint:**

```http
GET /api/media
```

**Description:** Retrieves available movies and TV series.

**Query Parameters:**

| Parameter | Description |
|---|---|
| type | Movie or TV |
| genre | Filter by genre |
| year | Filter by release year |
| page | Page number |
| pageSize | Number of results |

**Example:**

```http
GET /api/media?type=Movie&page=1&pageSize=20
```

**Successful Response: 200 OK**

```json
{
  "items": [
    {
      "mediaId": 1,
      "tmdbId": 550,
      "title": "Fight Club",
      "mediaType": "Movie",
      "releaseDate": "1999-10-15",
      "posterPath": "/example.jpg"
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 1
}
```

## 7.2 Get Media Details

**Endpoint:**

```http
GET /api/media/{id}
```

**Description:** Retrieves detailed information about a movie or TV series.

**Successful Response: 200 OK**

```json
{
  "mediaId": 1,
  "tmdbId": 550,
  "title": "Fight Club",
  "mediaType": "Movie",
  "overview": "Media description.",
  "releaseDate": "1999-10-15",
  "runtimeMinutes": 139,
  "genres": [
    "Drama",
    "Thriller"
  ]
}
```

## 7.3 Search Media

**Endpoint:**

```http
GET /api/media/search?query=batman
```

**Description:** Searches movies and TV series by title.

**Query Parameters:**

| Parameter | Required | Description |
|---|---|---|
| query | Yes | Search keyword |
| type | No | Movie or TV |
| page | No | Page number |

**Successful Response: 200 OK**

```json
{
  "items": [
    {
      "mediaId": 2,
      "title": "The Batman",
      "mediaType": "Movie"
    }
  ],
  "totalCount": 1
}
```

## 7.4 Get TV Series Seasons

**Endpoint:**

```http
GET /api/media/{mediaId}/seasons
```

**Description:** Retrieves the seasons of a TV series.

**Successful Response: 200 OK**

```json
{
  "mediaId": 10,
  "seasons": [
    {
      "seasonId": 1,
      "seasonNumber": 1,
      "name": "Season 1",
      "episodeCount": 10
    }
  ]
}
```

## 7.5 Get Season Episodes

**Endpoint:**

```http
GET /api/media/{mediaId}/seasons/{seasonId}/episodes
```

**Description:** Retrieves the episodes belonging to a particular season.

**Successful Response: 200 OK**

```json
{
  "seasonId": 1,
  "episodes": [
    {
      "episodeId": 101,
      "episodeNumber": 1,
      "name": "Pilot",
      "runtimeMinutes": 45
    }
  ]
}
```

---

# 8. Watchlist APIs

Base route: `/api/watchlist`

All watchlist endpoints require authentication.

## 8.1 Get User Watchlist

**Endpoint:**

```http
GET /api/watchlist
```

**Description:** Retrieves the authenticated user's watchlist.

**Optional Query Parameter:**

```text
status=Planned
```

**Successful Response: 200 OK**

```json
{
  "items": [
    {
      "watchlistItemId": 1,
      "mediaId": 10,
      "title": "Interstellar",
      "mediaType": "Movie",
      "watchStatus": "Planned"
    }
  ]
}
```

## 8.2 Add Media to Watchlist

**Endpoint:**

```http
POST /api/watchlist
```

**Request Body:**

```json
{
  "mediaId": 10,
  "watchStatus": "Planned"
}
```

**Successful Response: 201 Created**

```json
{
  "message": "Media added to watchlist.",
  "watchlistItemId": 1
}
```

## 8.3 Update Watchlist Status

**Endpoint:**

```http
PUT /api/watchlist/{id}
```

**Request Body:**

```json
{
  "watchStatus": "Watching"
}
```

**Successful Response: 200 OK**

```json
{
  "message": "Watchlist status updated successfully."
}
```

## 8.4 Remove from Watchlist

**Endpoint:**

```http
DELETE /api/watchlist/{id}
```

**Successful Response: 204 No Content**

---

# 9. Watch History APIs

Base route: `/api/watch-history`

All endpoints require authentication.

## 9.1 Get Viewing History

**Endpoint:**

```http
GET /api/watch-history
```

**Description:** Retrieves the authenticated user's viewing history.

**Optional Query Parameters:**

| Parameter | Description |
|---|---|
| year | Filter by viewing year |
| type | Movie or TV |
| page | Page number |
| pageSize | Number of records |

**Successful Response: 200 OK**

```json
{
  "items": [
    {
      "watchEntryId": 1,
      "mediaId": 10,
      "episodeId": null,
      "title": "Interstellar",
      "watchedAt": "2026-12-20T18:00:00Z"
    }
  ]
}
```

For a TV episode, the response includes its episode identifier and related series information.

## 9.2 Record Movie Viewing

**Endpoint:**

```http
POST /api/watch-history
```

**Description:** Records a movie viewing event.

**Request Body:**

```json
{
  "mediaId": 10,
  "episodeId": null,
  "watchedAt": "2026-12-20T18:00:00Z",
  "notes": "Watched again."
}
```

**Successful Response: 201 Created**

```json
{
  "message": "Viewing history recorded successfully.",
  "watchEntryId": 1
}
```

## 9.3 Record TV Episode Viewing

**Endpoint:**

```http
POST /api/watch-history
```

**Description:** Records an individual TV episode viewing event.

**Request Body:**

```json
{
  "mediaId": null,
  "episodeId": 101,
  "watchedAt": "2026-12-21T19:00:00Z",
  "notes": "First viewing."
}
```

**Successful Response: 201 Created**

```json
{
  "message": "Episode viewing recorded successfully.",
  "watchEntryId": 2
}
```

## 9.4 Delete Viewing Record

**Endpoint:**

```http
DELETE /api/watch-history/{id}
```

**Description:** Deletes an individual viewing record owned by the authenticated user.

**Successful Response: 204 No Content**

---

# 10. Reviews APIs

Base route: `/api/reviews`

## 10.1 Get Reviews for Media

**Endpoint:**

```http
GET /api/reviews/media/{mediaId}
```

**Description:** Retrieves public reviews associated with a movie or TV series.

**Successful Response: 200 OK**

```json
{
  "items": [
    {
      "reviewId": 1,
      "username": "moviefan",
      "rating": 4.5,
      "reviewText": "An excellent movie.",
      "containsSpoiler": false
    }
  ]
}
```

## 10.2 Create Review

**Endpoint:**

```http
POST /api/reviews
```

**Authentication:** Required.

**Request Body:**

```json
{
  "mediaId": 10,
  "rating": 4.5,
  "reviewText": "An excellent movie.",
  "containsSpoiler": false
}
```

**Successful Response: 201 Created**

```json
{
  "message": "Review created successfully.",
  "reviewId": 1
}
```

## 10.3 Update Review

**Endpoint:**

```http
PUT /api/reviews/{id}
```

**Authentication:** Required.

**Request Body:**

```json
{
  "rating": 5.0,
  "reviewText": "Updated review.",
  "containsSpoiler": false
}
```

**Successful Response: 200 OK**

```json
{
  "message": "Review updated successfully."
}
```

## 10.4 Delete Review

**Endpoint:**

```http
DELETE /api/reviews/{id}
```

**Authentication:** Required.

**Successful Response: 204 No Content**

---

# 11. Statistics APIs

Base route: `/api/statistics`

All statistics endpoints require authentication.

## 11.1 Get Yearly Statistics

**Endpoint:**

```http
GET /api/statistics/yearly/{year}
```

**Example:**

```http
GET /api/statistics/yearly/2026
```

**Description:** Retrieves viewing statistics for a particular year.

**Successful Response: 200 OK**

```json
{
  "year": 2026,
  "totalMovieViewingEvents": 25,
  "uniqueMoviesWatched": 20,
  "totalEpisodeViewingEvents": 80,
  "uniqueEpisodesWatched": 75,
  "completedSeries": 4
}
```

## 11.2 Get Monthly Statistics

**Endpoint:**

```http
GET /api/statistics/monthly/{year}
```

**Example:**

```http
GET /api/statistics/monthly/2026
```

**Successful Response: 200 OK**

```json
{
  "year": 2026,
  "monthlyActivity": [
    {
      "month": "January",
      "movieViewingEvents": 3,
      "episodeViewingEvents": 10
    },
    {
      "month": "February",
      "movieViewingEvents": 2,
      "episodeViewingEvents": 8
    }
  ]
}
```

Statistics must be calculated from actual viewing records rather than media release dates.

---

# 12. Social Networking APIs

These features are planned for later development.

## 12.1 Follow User

**Endpoint:**

```http
POST /api/follows/{userId}
```

**Authentication:** Required.

**Successful Response: 201 Created**

```json
{
  "message": "User followed successfully."
}
```

## 12.2 Unfollow User

**Endpoint:**

```http
DELETE /api/follows/{userId}
```

**Authentication:** Required.

**Successful Response: 204 No Content**

## 12.3 Get Followers

**Endpoint:**

```http
GET /api/follows/{userId}/followers
```

**Description:** Retrieves a user's followers, subject to privacy rules.

## 12.4 Get Following

**Endpoint:**

```http
GET /api/follows/{userId}/following
```

**Description:** Retrieves the users followed by a particular user, subject to privacy rules.

## 12.5 Get Community Feed

**Endpoint:**

```http
GET /api/feed
```

**Authentication:** Required.

**Description:** Retrieves permitted public activities from followed users.

---

# 13. Collections APIs

These features are planned for a later development phase.

## 13.1 Get Collections

**Endpoint:**

```http
GET /api/collections
```

**Description:** Retrieves the authenticated user's collections.

## 13.2 Create Collection

**Endpoint:**

```http
POST /api/collections
```

**Request Body:**

```json
{
  "name": "My Favorite Movies",
  "description": "Movies I enjoyed watching.",
  "isPublic": true
}
```

**Successful Response: 201 Created**

```json
{
  "message": "Collection created successfully.",
  "collectionId": 1
}
```

## 13.3 Add Media to Collection

**Endpoint:**

```http
POST /api/collections/{collectionId}/items
```

**Request Body:**

```json
{
  "mediaId": 10
}
```

## 13.4 Remove Media from Collection

**Endpoint:**

```http
DELETE /api/collections/{collectionId}/items/{mediaId}
```

---

# 14. Standard HTTP Status Codes

| Status Code | Meaning |
|---|---|
| 200 OK | Request successful |
| 201 Created | Resource created |
| 204 No Content | Request successful without response body |
| 400 Bad Request | Invalid request data |
| 401 Unauthorized | Authentication required or invalid |
| 403 Forbidden | User does not have permission |
| 404 Not Found | Requested resource does not exist |
| 409 Conflict | Duplicate or conflicting resource |
| 500 Internal Server Error | Unexpected server error |
| 503 Service Unavailable | Service temporarily unavailable |

---

# 15. Error Response Format

The API should use a consistent error response structure.

**Example: 400 Bad Request**

```json
{
  "status": 400,
  "message": "Validation failed.",
  "errors": {
    "rating": [
      "Rating must be between 0.5 and 5.0."
    ]
  }
}
```

**Example: 404 Not Found**

```json
{
  "status": 404,
  "message": "The requested resource was not found."
}
```

Error responses must not expose passwords, access tokens, database credentials, or internal exception details.

---

# 16. API Validation Rules

The following validations must be applied:

| Field | Validation |
|---|---|
| Username | Required, unique, maximum 50 characters |
| Email | Required, valid email format, unique |
| Password | Must satisfy configured password policy |
| MediaId | Must reference an existing media record |
| EpisodeId | Must reference an existing episode |
| WatchStatus | Must be an allowed status |
| Rating | Between 0.5 and 5.0, in 0.5 increments |
| ReviewText | Must satisfy configured text-length limits |
| Collection Name | Required, maximum 150 characters |
| CommentText | Required, must not be empty |

---

# 17. External API Integration

Watchlog uses TMDB API to retrieve movie and TV series information.

### Main Integration Responsibilities

- Search movies.
- Search TV series.
- Retrieve media details.
- Retrieve genres.
- Retrieve season information.
- Retrieve episode information.
- Retrieve poster and backdrop image paths.

### Integration Flow

1. User searches for a movie or TV series.
2. Frontend sends a request to Watchlog API.
3. Backend communicates with TMDB API.
4. Backend processes and maps the returned information.
5. Relevant metadata is stored or cached in PostgreSQL.
6. Backend returns the required information to the frontend.

The application must handle TMDB API failures, rate limits, and unavailable metadata.

---

# 18. API Security

The following security practices will be implemented:

- JWT authentication for protected endpoints.
- Role-based authorization where required.
- Ownership checks for personal records.
- Request validation.
- Secure password management through ASP.NET Core Identity.
- HTTPS during deployment.
- Secure configuration management.
- Appropriate CORS configuration.
- Protection against unauthorized resource access.

---

# 19. API Testing

The API will be tested using tools such as Postman and automated testing frameworks.

### Main Testing Areas

1. Registration and login.
2. JWT authentication.
3. User profile operations.
4. Media search and retrieval.
5. Watchlist CRUD operations.
6. Movie viewing history.
7. TV episode tracking.
8. Review creation and modification.
9. Statistics calculations.
10. Authorization and ownership validation.
11. Invalid request handling.
12. External API error handling.

---

# 20. API Development Roadmap

| Phase | API Module | Status |
|---|---|---|
| Phase 1 | Authentication | Planned |
| Phase 1 | User Profiles | Planned |
| Phase 2 | Media Catalogue | Planned |
| Phase 2 | TMDB Integration | Planned |
| Phase 3 | Watchlist | Planned |
| Phase 3 | Viewing History | Planned |
| Phase 4 | Reviews and Ratings | Planned |
| Phase 4 | Statistics | Planned |
| Phase 5 | Collections | Planned |
| Phase 5 | Social Networking | Planned |
| Phase 6 | Testing and Optimization | Planned |

---

# 21. Conclusion

The Watchlog API provides the communication layer between the frontend, backend business logic, PostgreSQL database, and external media services.

The API is designed to support secure user management, media discovery, personal tracking, statistics, and social interaction.

The endpoint definitions in this document represent the planned API contract. Actual routes, DTO properties, and response formats should be updated as implementation decisions are finalized.

**Document Status:** Initial API Design – Version 1.0