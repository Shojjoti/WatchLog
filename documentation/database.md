# Watchlog – Database Documentation

## 1. Overview

Watchlog uses **PostgreSQL** as its primary relational database management system.

The database stores user accounts, movie and TV series information, personal watchlists, viewing history, reviews, collections, and social interactions.

Entity Framework Core is used as the Object-Relational Mapping (ORM) tool to communicate with PostgreSQL.

### Database Information

| Property | Value |
|---|---|
| Database Name | watchlog_db |
| Database System | PostgreSQL |
| ORM | Entity Framework Core |
| Backend | ASP.NET Core Web API |
| PostgreSQL Provider | Npgsql |
| Database Deployment | Docker |

---

## 2. Database Design Principles

The database follows these principles:

- Use relational database normalization.
- Maintain data consistency through primary keys and foreign keys.
- Prevent duplicate records using unique constraints.
- Use appropriate indexes for frequently queried columns.
- Separate media information from personal user activities.
- Store timestamps consistently in UTC.
- Use Entity Framework Core migrations to manage database changes.

---

## 3. Database Tables

The initial database design contains the following tables:

1. Users
2. Media
3. Genres
4. MediaGenres
5. Seasons
6. Episodes
7. WatchlistItems
8. WatchEntries
9. Reviews
10. Follows
11. Collections
12. CollectionItems
13. Comments

Additional tables such as Likes and Reports may be introduced in later development phases.

---

## 4. Table Structures

### 4.1 Users

Stores user account and profile information.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| UserId | UUID | Primary Key | Unique user identifier |
| Username | VARCHAR(50) | Unique, Not Null | User's display name |
| Email | VARCHAR(255) | Unique, Not Null | User's email |
| PasswordHash | TEXT | Not Null | Secure password hash |
| Bio | TEXT | Nullable | User biography |
| ProfileImage | TEXT | Nullable | Profile image reference |
| IsPrivate | BOOLEAN | Default FALSE | Profile privacy setting |
| CreatedAt | TIMESTAMPTZ | Not Null | Account creation time |

**Implementation Note:** The application will use ASP.NET Core Identity for authentication and password management. Identity-managed fields and password hashing should be used instead of implementing custom password storage.

### 4.2 Media

Stores movie and TV series information retrieved from TMDB.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| MediaId | BIGINT | Primary Key | Internal media identifier |
| TMDBId | INT | Not Null | External TMDB identifier |
| Title | VARCHAR(255) | Not Null | Movie or series title |
| MediaType | VARCHAR(10) | Not Null | Movie or TV |
| Overview | TEXT | Nullable | Media description |
| PosterPath | TEXT | Nullable | Poster image path |
| ReleaseDate | DATE | Nullable | Original release date |
| RuntimeMinutes | INT | Nullable | Movie runtime |
| Status | VARCHAR(50) | Nullable | Release or production status |
| CreatedAt | TIMESTAMPTZ | Not Null | Record creation time |

**Constraints:**
- Unique combination of TMDBId and MediaType.
- MediaType must be either Movie or TV.
- RuntimeMinutes must not be negative.

### 4.3 Genres

Stores available media genres.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| GenreId | BIGINT | Primary Key | Genre identifier |
| TMDBGenreId | INT | Unique, Not Null | TMDB genre identifier |
| Name | VARCHAR(100) | Not Null | Genre name |

### 4.4 MediaGenres

Creates a many-to-many relationship between media and genres.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| MediaId | BIGINT | PK, FK | References Media |
| GenreId | BIGINT | PK, FK | References Genres |

**Primary Key:** (MediaId, GenreId)

### 4.5 Seasons

Stores season information for TV series.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| SeasonId | BIGINT | Primary Key | Season identifier |
| MediaId | BIGINT | Foreign Key | References Media |
| SeasonNumber | INT | Not Null | Season number |
| Name | VARCHAR(255) | Nullable | Season name |
| AirDate | DATE | Nullable | Season release date |
| EpisodeCount | INT | Nullable | Number of episodes |

**Constraints:**
- A season must belong to a TV series.
- A series cannot have duplicate season numbers.

### 4.6 Episodes

Stores individual TV episodes.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| EpisodeId | BIGINT | Primary Key | Episode identifier |
| SeasonId | BIGINT | Foreign Key | References Seasons |
| TMDBEpisodeId | INT | Not Null | TMDB episode identifier |
| EpisodeNumber | INT | Not Null | Episode number |
| Name | VARCHAR(255) | Nullable | Episode title |
| RuntimeMinutes | INT | Nullable | Episode duration |
| AirDate | DATE | Nullable | Episode release date |

**Constraints:**
- Every episode must belong to a valid season.
- Episode numbers must be unique within a season.

### 4.7 WatchlistItems

Stores personal watchlist information.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| WatchlistItemId | BIGINT | Primary Key | Watchlist record identifier |
| UserId | UUID | Foreign Key | References Users |
| MediaId | BIGINT | Foreign Key | References Media |
| WatchStatus | VARCHAR(20) | Not Null | Current watching status |
| AddedAt | TIMESTAMPTZ | Not Null | Date added |
| UpdatedAt | TIMESTAMPTZ | Not Null | Last update time |

**Available Statuses:**
- Planned
- Watching
- Completed
- Dropped

**Constraints:**
- A user can have only one watchlist record per media title.
- WatchStatus must contain an allowed value.

### 4.8 WatchEntries

Stores individual viewing events.

This table is important because a user may watch the same movie or TV episode multiple times.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| WatchEntryId | BIGINT | Primary Key | Viewing record identifier |
| UserId | UUID | Foreign Key | References Users |
| MediaId | BIGINT | Nullable Foreign Key | References Media for movie viewing |
| EpisodeId | BIGINT | Nullable Foreign Key | References Episodes for TV viewing |
| WatchedAt | TIMESTAMPTZ | Not Null | Actual viewing date and time |
| Notes | TEXT | Nullable | Personal viewing notes |
| CreatedAt | TIMESTAMPTZ | Not Null | Record creation time |

**Important Design Rule:**

Each WatchEntry must represent exactly one viewing target:

- For a movie, MediaId must be provided and EpisodeId must be NULL.
- For a TV episode, EpisodeId must be provided and MediaId must be NULL.

This can be enforced using a PostgreSQL CHECK constraint:

```sql
CHECK (
    (MediaId IS NOT NULL AND EpisodeId IS NULL)
    OR
    (MediaId IS NULL AND EpisodeId IS NOT NULL)
)
```

The application must also verify that MediaId references a movie and EpisodeId belongs to a valid TV series.

Every viewing occasion creates a separate record. Rewatching must never overwrite an earlier viewing event.

### 4.9 Reviews

Stores user ratings and written reviews.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| ReviewId | BIGINT | Primary Key | Review identifier |
| UserId | UUID | Foreign Key | References Users |
| MediaId | BIGINT | Foreign Key | References Media |
| Rating | NUMERIC(2,1) | Not Null | User rating |
| ReviewText | TEXT | Nullable | Written review |
| ContainsSpoiler | BOOLEAN | Default FALSE | Spoiler indicator |
| CreatedAt | TIMESTAMPTZ | Not Null | Creation time |
| UpdatedAt | TIMESTAMPTZ | Not Null | Last update time |

**Constraints:**
- Rating must be between 0.5 and 5.0.
- Rating must use increments of 0.5.
- A user can have only one current review per media title.

### 4.10 Follows

Manages relationships between users.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| FollowId | BIGINT | Primary Key | Follow record identifier |
| FollowerId | UUID | Foreign Key | User who follows |
| FollowingId | UUID | Foreign Key | User being followed |
| CreatedAt | TIMESTAMPTZ | Not Null | Follow date |

**Constraints:**
- A user cannot follow themselves.
- Duplicate follow relationships are not allowed.

### 4.11 Collections

Stores custom media collections created by users.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| CollectionId | BIGINT | Primary Key | Collection identifier |
| UserId | UUID | Foreign Key | Collection owner |
| Name | VARCHAR(150) | Not Null | Collection name |
| Description | TEXT | Nullable | Collection description |
| IsPublic | BOOLEAN | Default TRUE | Visibility setting |
| CreatedAt | TIMESTAMPTZ | Not Null | Creation time |

### 4.12 CollectionItems

Connects media titles with custom collections.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| CollectionItemId | BIGINT | Primary Key | Collection item identifier |
| CollectionId | BIGINT | Foreign Key | References Collections |
| MediaId | BIGINT | Foreign Key | References Media |
| AddedAt | TIMESTAMPTZ | Not Null | Date added |

**Constraints:**
- The same media title cannot appear twice in one collection.

### 4.13 Comments

Stores comments written on reviews.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| CommentId | BIGINT | Primary Key | Comment identifier |
| ReviewId | BIGINT | Foreign Key | References Reviews |
| UserId | UUID | Foreign Key | Comment author |
| CommentText | TEXT | Not Null | Comment content |
| CreatedAt | TIMESTAMPTZ | Not Null | Comment creation time |

---

## 5. Entity Relationships

The main database relationships are:

| Relationship | Type |
|---|---|
| Users → WatchlistItems | One-to-Many |
| Users → WatchEntries | One-to-Many |
| Users → Reviews | One-to-Many |
| Users → Collections | One-to-Many |
| Users → Comments | One-to-Many |
| Users → Follows | One-to-Many in both follower and following roles |
| Media → WatchlistItems | One-to-Many |
| Media → Reviews | One-to-Many |
| Media → Seasons | One-to-Many |
| Media ↔ Genres | Many-to-Many |
| Seasons → Episodes | One-to-Many |
| Episodes → WatchEntries | One-to-Many |
| Collections → CollectionItems | One-to-Many |
| Media → CollectionItems | One-to-Many |
| Reviews → Comments | One-to-Many |

---

## 6. Database Indexes and Constraints

The following indexes and constraints should be implemented:

| Table | Constraint / Index |
|---|---|
| Users | Unique Username |
| Users | Unique Email |
| Media | Unique (TMDBId, MediaType) |
| Genres | Unique TMDBGenreId |
| MediaGenres | Composite Primary Key |
| Seasons | Unique (MediaId, SeasonNumber) |
| Episodes | Unique (SeasonId, EpisodeNumber) |
| WatchlistItems | Unique (UserId, MediaId) |
| WatchEntries | Index on (UserId, WatchedAt) |
| Reviews | Unique (UserId, MediaId) |
| Reviews | Rating CHECK constraint |
| Follows | Unique (FollowerId, FollowingId) |
| Collections | Index on UserId |
| CollectionItems | Unique (CollectionId, MediaId) |
| Comments | Index on ReviewId |

Additional indexes should be introduced based on actual query patterns.

---

## 7. Important Business Rules

1. A user can have one active watchlist record per media title.
2. A movie can be watched multiple times.
3. Every viewing occasion must create a new WatchEntry.
4. TV progress is calculated using individual episode viewing records.
5. Rewatching an episode creates another WatchEntry.
6. Yearly statistics are calculated using WatchedAt.
7. A series is completed only when all currently released included episodes have been watched at least once.
8. A user can maintain one current review per media title.
9. Users cannot modify another user's private records.
10. Private activities must not appear in public feeds.

---

## 8. Data Integrity and Security

- Use foreign keys to maintain relationships.
- Use unique constraints to prevent duplicate records.
- Use database-level checks for important validation rules.
- Use ASP.NET Core Identity for password management.
- Use authorization to protect user-specific data.
- Store timestamps as UTC instants using TIMESTAMPTZ.
- Keep connection strings and API keys outside Git.
- Use Entity Framework Core migrations for schema changes.

**Deletion policy:** Personal records may be deleted when a user account is deleted, according to the selected account-deletion policy. Shared media catalogue records should not be deleted simply because one user removes a personal record.

---

## 9. Database Migration Strategy

Database schema changes will be managed through Entity Framework Core migrations.

Planned workflow:

1. Create or modify entity classes.
2. Configure relationships and constraints.
3. Update the DbContext.
4. Create a migration.
5. Review the generated migration.
6. Apply the migration to PostgreSQL.
7. Verify the database structure.

Example commands:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 10. Future Database Enhancements

The following tables may be introduced in later versions:

| Table | Purpose |
|---|---|
| Likes | Stores likes on reviews or other supported content |
| Reports | Stores user-submitted content reports |
| Notifications | Stores user notifications |
| Achievements | Stores user achievements |
| UserPreferences | Stores additional user preferences |

---

## 11. Conclusion

The Watchlog database is designed to support personal media tracking and social interaction while maintaining data consistency and scalability.

PostgreSQL and Entity Framework Core provide the foundation for reliable relational data management.

The database structure may be refined during implementation as application requirements become clearer.

**Document Status:** Initial Database Design – Version 1.0