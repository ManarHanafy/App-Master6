# Exercise System - Visual Guides & Diagrams

## 🔄 Complete Data Flow Diagram

```
┌─────────────────────────────────────────────────────────────────────┐
│                        EXERCISE SYSTEM FLOW                         │
└─────────────────────────────────────────────────────────────────────┘

						  FRONTEND LAYER
								│
				┌───────────────┼───────────────┐
				│               │               │
			[Search]        [Journal]       [Chat]
				│               │               │
				│               │               │
				└───────────────┼───────────────┘
								│
						  API REQUEST
								│
					┌───────────┴───────────┐
					│                       │
			  /api/exercises           /api/journals
			  /api/exercises/{id}      /api/chats
			  /api/exercises/suggested
					│                       │
					│                       │
					└───────────────┬───────┘
									│
						  CONTROLLER LAYER
									│
					┌───────────────┴───────────────┐
					│                               │
			[ExercisesController]           [JournalsController]
					│                               │
					│                               │
					└───────────────┬───────────────┘
									│
						  SERVICE LAYER
									│
					┌───────────────┴───────────────┐
					│                               │
			[ExerciseService]          [JournalService]
			├─ GetAllAsync()          ├─ SubmitAsync()
			├─ GetByIdAsync()         ├─ UpdateAsync()
			├─ GetByExternalIdAsync() ├─ PersistAnalysisAsync()
			├─ GetSuggestedAsync()    └─ LoadOrCreateSnapshot()
			├─ UpdateAsync()
			└─ DeleteAsync()                    │
					│                           │
					│                    ┌──────▼──────┐
					│                    │             │
					│              [IAIService]   [ChatService]
					│              ├─ MockAI      ├─ ChatAsync()
					│              └─ RealAI      └─ SummarizeChatAsync()
					│                                 │
					│                                 │
					└────────────────┬────────────────┘
									 │
						  PERSISTENCE LAYER
									 │
					┌────────────────┼────────────────┐
					│                │                │
			  [Exercise]      [SuggestedExercise]  [JournalEntry]
			  ├─ Id                ├─ Id              ├─ Id
			  ├─ ExternalId        ├─ UserId          ├─ UserId
			  ├─ Name              ├─ ExerciseId      ├─ JournalText
			  ├─ Category          ├─ ExerciseCode    ├─ RiskLevel
			  ├─ Difficulty        ├─ Parameter       └─ CreatedAt
			  ├─ Steps             ├─ Score
			  └─ Benefits          └─ Reason
					│                │                │
					└────────────────┼────────────────┘
									 │
						  DATABASE LAYER
									 │
					┌────────────────┼────────────────┐
					│                │                │
			  [Exercises]      [SuggestedExercises]  [JournalEntries]
			  Table              Table                 Table
					│                │                │
					└────────────────┼────────────────┘
									 │
						SQL SERVER DATABASE
```

---

## 🎯 Search Flow Sequence Diagram

```
USER                FRONTEND            CONTROLLER           SERVICE             DATABASE
 │                     │                    │                  │                    │
 │──Search for────────▶│                    │                  │                    │
 │  "breathing"        │                    │                  │                    │
 │                     │──GET /api/───────▶│                  │                    │
 │                     │   exercises       │                  │                    │
 │                     │   ?search=        │                  │                    │
 │                     │   breathing       │──Validate────────│                    │
 │                     │                   │   params         │                    │
 │                     │                   │                  │──Query─────────────▶
 │                     │                   │                  │   Exercises WHERE
 │                     │                   │                  │   Name LIKE search
 │                     │                   │                  │
 │                     │                   │                  │◀──Results────────
 │                     │                   │◀─PagedResponse───│
 │                     │◀─200 OK──────────│   items[]
 │                     │  {items, total}
 │◀Display Results─────│
 │
 │──Click Exercise───▶│
 │                     │──GET /api/────────▶│                  │                    │
 │                     │   exercises/       │                  │                    │
 │                     │   id-name/Box_Br...├─Authorize───────│                    │
 │                     │                    │   user           │                    │
 │                     │                    │                  │──Query─────────────▶
 │                     │                    │                  │   BY ExternalId
 │                     │                    │                  │
 │                     │                    │                  │◀──Full Data────────
 │                     │◀─200 OK──────────│◀──Exercise────────│
 │                     │  ExerciseDetails   │   (with all
 │                     │                    │    fields)
 │◀Display Details────│
 │  (modal)
```

---

## 💡 AI Suggestions Flow Sequence Diagram

```
USER              FRONTEND          BACKEND             AI SERVICE         DATABASE
 │                   │                  │                   │                 │
 │─Write Journal─────▶│                  │                   │                 │
 │                    │─POST /journals─▶│                   │                 │
 │                    │  {journalText}  │                   │                 │
 │                    │                 │──Validate────────▶ [Validation]    │
 │                    │                 │                   │                 │
 │                    │                 │──Get User Scores──────────────────▶ 
 │                    │                 │                   │     (from DB)
 │                    │                 │◀──Scores───────────────────────────
 │                    │                 │                   │
 │                    │                 │──Call AI────────▶│ [MockAI]       │
 │                    │                 │  (analyze text) │ or             │
 │                    │                 │                 │ [RealAI HTTP]  │
 │                    │                 │                 │                │
 │                    │                 │◀──Suggestions──│                │
 │                    │                 │ - matched_items│                │
 │                    │                 │ - new_scores   │                │
 │                    │                 │ - exercises[]  │                │
 │                    │                 │ - risk_level   │                │
 │                    │                 │                │                │
 │                    │                 │──Match Exer────────────────────▶
 │                    │                 │  codes to DB   │                │
 │                    │                 │  (lookup by    │                │
 │                    │                 │   ExternalId)  │                │
 │                    │                 │                │                │
 │                    │                 │◀──Exercise Ids───────────────────
 │                    │                 │                │                │
 │                    │                 │──Save─────────────────────────▶
 │                    │                 │  JournalEntry │                │
 │                    │                 │  + Suggested  │                │
 │                    │                 │    Exercises  │                │
 │                    │                 │                │                │
 │                    │                 │◀──Success─────────────────────
 │                    │◀─201 Created───│                │                │
 │                    │  {journal,     │                │                │
 │                    │   exercises}   │                │                │
 │◀Show Results──────│                │                │                │
 │  + Suggestions    │                │                │                │
```

---

## 🎬 Component Architecture Diagram

```
FRONTEND ARCHITECTURE

┌─────────────────────────────────────────────────────────┐
│                    APP SHELL                             │
│  ┌───────────────────────────────────────────────────┐  │
│  │           Navigation / Layout                     │  │
│  └───────────────────────────────────────────────────┘  │
│                          │                               │
│  ┌──────────────┬────────┼────────┬────────────────────┐ │
│  │              │        │        │                    │ │
│  ▼              ▼        ▼        ▼                    ▼ │
│ ┌──────────┐ ┌──────────────────┐ ┌──────────┐ ┌──────────┐
│ │Exercise  │ │Dashboard         │ │Journal   │ │Chat      │
│ │Browser   │ │ ┌──────────────┐ │ │Page      │ │Page      │
│ │┌────────┐│ │ │Suggested     │ │ │┌───────┐ │ │┌───────┐ │
│ ││Search  ││ │ │Exercises     │ │ ││Journal│ │ ││Chat   │ │
│ ││Bar     ││ │ │Widget        │ │ ││Form   │ │ ││Input  │ │
│ │├────────┤│ │ │┌───────────┐ │ │ │├───────┤ │ ││Comp   │ │
│ ││Filters ││ │ ││Exercise   │ │ │ ││Submit │ │ │└───────┘ │
│ │├────────┤│ │ ││Cards      │ │ │ ││Button │ │ │          │
│ ││Results ││ │ │└───────────┘ │ │ │└───────┘ │ │          │
│ ││Grid    ││ │ │              │ │ │          │ │          │
│ ││Paged   ││ │ │              │ │ │          │ │          │
│ │└────────┘│ │ └──────────────┘ │ │          │ │          │
│ └──────────┘ └──────────────────┘ └──────────┘ └──────────┘
│        │                │               │           │
└────────┼────────────────┼───────────────┼───────────┼────
		 │                │               │           │
		 ▼                ▼               ▼           ▼
	┌──────────┐    ┌──────────┐    ┌──────────┐  ┌──────────┐
	│Exercise  │    │Journal   │    │Exercise  │  │Chat      │
	│Service   │    │Service   │    │Service   │  │Service   │
	└──────────┘    └──────────┘    └──────────┘  └──────────┘
		 │                │               │           │
		 └────────────────┼───────────────┼───────────┘
						  │
					┌─────▼─────┐
					│  HTTP API  │
					│ (axios)    │
					└────────────┘
						  │
					   BACKEND
```

---

## 📊 Database Relationships Diagram

```
USERS TABLE
┌─────────────┐
│ Id (PK)     │
│ Email       │
│ Username    │
│ ...         │
└─────────────┘
	  │ 1:N
	  │
	  ▼
┌─────────────────────────────┐
│ JOURNALENTRIES TABLE        │
├─────────────────────────────┤
│ Id (PK)                     │
│ UserId (FK) ────────────┐   │
│ JournalText             │   │
│ RiskLevel               │   │
│ CreatedAt               │   │
└─────────────────────────────┘
	  │ 1:N
	  │
	  ▼
┌─────────────────────────────┐
│ SUGGESTEDEXERCISES TABLE    │
├─────────────────────────────┤
│ Id (PK)                     │
│ UserId (FK) ────────────┬───┼──────────┐
│ JournalEntryId (FK) ────┼──▶[JOURNALS]│
│ ExerciseId (FK) ────────┼──▶[EXERCISES]
│ ExerciseCode            │   │
│ Parameter               │   │
│ Score                   │   │
│ ScoreRange              │   │
│ Reason                  │   │
│ CreatedAt               │   │
└─────────────────────────────┘
								 │
								 │ N:1
								 │
								 ▼
					┌─────────────────────────────┐
					│ EXERCISES TABLE             │
					├─────────────────────────────┤
					│ Id (PK)                     │
					│ ExternalId (UNIQUE)         │
					│ Slug (UNIQUE)               │
					│ Name                        │
					│ Category                    │
					│ Difficulty                  │
					│ DurationMinutes             │
					│ Description                 │
					│ Steps, Tips, Benefits       │
					│ IsActive                    │
					│ CreatedAt, UpdatedAt        │
					└─────────────────────────────┘

INDEXES FOR PERFORMANCE:
├─ PK: Exercises.Id
├─ UNIQUE: Exercises.ExternalId
├─ UNIQUE: Exercises.Slug
├─ INDEX: Exercises.Name
├─ INDEX: Exercises.IsActive
├─ INDEX: Exercises.Category, Difficulty
├─ INDEX: SuggestedExercises.UserId
├─ INDEX: SuggestedExercises.ExerciseId
├─ INDEX: SuggestedExercises.JournalEntryId
└─ UNIQUE: SuggestedExercises(UserId, ExerciseId)
```

---

## 🔐 Authentication & Authorization Flow

```
CLIENT                 API                    AUTHORIZATION
  │                    │                           │
  │─Login Request─────▶│                           │
  │                    │──Hash Password────────────│
  │                    │◀──Token Generated─────────│
  │◀─JWT Token────────│                           │
  │                    │                           │
  │─API Request───────▶│                           │
  │ +Bearer Token      │──Validate Token───────────│
  │                    │◀──User Claims─────────────│
  │                    │                           │
  │                    │──Check Policy             │
  │                    │  (ExercisesRead,etc)
  │                    │                           │
  │                    │──Query Data────────┐      │
  │                    │ (filtered by user)  │      │
  │                    │                     │      │
  │◀─Response─────────│◀─Data──────────────┘      │
  │  (user-specific)   │

TOKEN CONTENTS:
{
  "user_id": 5,
  "email": "user@app.com",
  "roles": ["User"],
  "permissions": ["ExercisesRead", "JournalsWrite"],
  "exp": 1234567890,
  "iss": "mentora-api",
  "aud": "mentora-app"
}

CLAIMS VALIDATION:
├─ Token signature valid?
├─ Token not expired?
├─ User still active?
├─ User has required policy?
└─ User owns the resource?
```

---

## 📈 API Response Flow

```
REQUEST
GET /api/exercises?search=breathing&category=Anxiety&pageSize=20

   │
   ▼
CONTROLLER
├─ Validate: pageSize ∈ [1, 100]
├─ Validate: search string not null
├─ Validate: category exists (optional)
│   │
│   ▼
SERVICE
├─ Query: Exercises.Where(e => e.IsActive)
├─ Filter: .Where(e => e.Name.Contains(search))
├─ Filter: .Where(e => e.Category == category)
├─ Sort: .OrderBy(sortBy, sortDirection)
├─ Paginate: .Skip((page-1)*size).Take(size)
├─ Project: Select lightweight DTO
│   │
│   ▼
DATABASE
└─ Execute query with indexes
   │
   ▼
RESPONSE
{
  "items": [
	{
	  "id": 1,
	  "name": "Box Breathing 3min",
	  "category": "Anxiety",
	  "difficulty": "beginner",
	  "durationMinutes": 3,
	  "shortDescription": "...",
	  ...
	}
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 45,
  "totalPages": 3,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

---

## 🎨 State Management Pattern

```
FRONTEND STATE MANAGEMENT

┌─────────────────────────────────────┐
│          COMPONENT STATE            │
├─────────────────────────────────────┤
│ ├─ exercises: Exercise[]            │
│ ├─ loading: boolean                 │
│ ├─ error: string | null             │
│ ├─ totalPages: number               │
│ ├─ currentPage: number              │
│ ├─ searchParams: SearchParams       │
│ └─ selectedExercise: Exercise | null│
└─────────────────────────────────────┘
		   │ (useState)
		   │
		   ▼
┌─────────────────────────────────────┐
│      USE EFFECTS                    │
├─────────────────────────────────────┤
│ ├─ [params]: Fetch exercises        │
│ ├─ [selectedId]: Fetch details      │
│ └─ []: Initialize on mount          │
└─────────────────────────────────────┘
		   │
		   ▼
┌─────────────────────────────────────┐
│      SERVICE LAYER                  │
├─────────────────────────────────────┤
│ └─ API calls via axios/fetch        │
└─────────────────────────────────────┘
		   │
		   ▼
┌─────────────────────────────────────┐
│         BACKEND API                 │
└─────────────────────────────────────┘

RENDER CYCLE:
  1. Component mounts
  2. useEffect runs → calls API
  3. setExercises() → state updates
  4. Component re-renders with data
  5. User interacts
  6. Handler calls API again
  7. Loop continues
```

---

## 🔄 Error Handling Flow

```
API CALL
   │
   ▼
RESPONSE ?
├─ 200 OK
│  ├─ Validate response schema
│  ├─ Transform data
│  └─ Update state
│
├─ 401 Unauthorized
│  ├─ Clear token
│  ├─ Redirect to login
│  └─ Show error
│
├─ 403 Forbidden
│  ├─ Show permission error
│  └─ Suggest upgrade
│
├─ 404 Not Found
│  ├─ Show "Not found"
│  └─ Suggest search
│
├─ 400 Bad Request
│  ├─ Show validation errors
│  └─ Highlight invalid fields
│
├─ 500 Server Error
│  ├─ Log error
│  ├─ Show generic error
│  └─ Suggest retry
│
└─ Network Error
   ├─ Show offline message
   ├─ Enable offline mode
   └─ Queue for retry

ERROR DISPLAY:
├─ Toast notification (temporary)
├─ Error banner (persistent)
├─ Inline validation (field-level)
├─ Modal (critical errors)
└─ Console log (dev debug)
```

---

## 📱 Responsive Design Breakpoints

```
MOBILE LAYOUT (< 768px)
┌─────────────┐
│  HEADER     │
├─────────────┤
│  SEARCH     │  (full width)
├─────────────┤
│ FILTER 1    │  (stacked vertically)
│ FILTER 2    │
│ FILTER 3    │
├─────────────┤
│EXERCISE     │
│ CARD 1      │  (single column)
├─────────────┤
│EXERCISE     │
│ CARD 2      │
├─────────────┤
│  PAGINATION │  (simple buttons)
└─────────────┘

TABLET LAYOUT (768px - 1024px)
┌───────────────────────────┐
│       HEADER              │
├───────────────────────────┤
│SEARCH  │ FILTERS (side)   │
├────────┤───────────────────
│        │EXERCISE GRID     │
│FILTERS │(2 columns)      │
│        │                  │
│        │PAGINATION       │
└────────┴──────────────────┘

DESKTOP LAYOUT (> 1024px)
┌─────────────────────────────────────┐
│         HEADER                      │
├─────────────────────────────────────┤
│SEARCH (top)                         │
├──────────────┬──────────────────────┤
│              │ EXERCISE GRID        │
│FILTERS       │ (3-4 columns)        │
│(sidebar)     │                      │
│              │ PAGINATION           │
└──────────────┴──────────────────────┘
```

---

## ⚡ Performance Optimization Strategy

```
OPTIMIZATION LEVELS

1. DATABASE LEVEL
   ├─ Indexes on: ExternalId, Slug, Name
   ├─ AsNoTracking() for read-only queries
   ├─ SELECT specific columns (projection)
   └─ Query results: ~50ms average

2. BACKEND LEVEL
   ├─ Pagination (not all results)
   ├─ Response compression (gzip)
   ├─ Request validation
   └─ API response: ~100-200ms

3. NETWORK LEVEL
   ├─ HTTP/2
   ├─ Gzip compression
   ├─ CDN for static assets
   └─ Network roundtrip: ~50-100ms

4. FRONTEND LEVEL
   ├─ Lazy loading components
   ├─ Virtual scrolling for lists
   ├─ Memoization (React.memo)
   ├─ Code splitting
   └─ Render time: ~50-100ms

TOTAL LATENCY: ~250-500ms typical
TARGET: < 500ms for user satisfaction

CACHING STRATEGY:
├─ Exercise catalog: 1 hour (rarely changes)
├─ User suggestions: No cache (personalized)
├─ Search results: 5 minutes
└─ Exercise details: 30 minutes
```

---

## 🔍 Monitoring & Logging

```
APPLICATION MONITORING

┌─────────────────────────────────────┐
│      REQUEST METRICS                │
├─────────────────────────────────────┤
│ ├─ Request count
│ ├─ Response time (p50, p95, p99)
│ ├─ Error rate
│ ├─ Success rate
│ └─ Endpoint performance
└─────────────────────────────────────┘
		 │
		 ▼
┌─────────────────────────────────────┐
│      DATABASE METRICS               │
├─────────────────────────────────────┤
│ ├─ Query count
│ ├─ Query time (avg, max)
│ ├─ Connection pool usage
│ ├─ Lock contention
│ └─ Index usage
└─────────────────────────────────────┘
		 │
		 ▼
┌─────────────────────────────────────┐
│      APPLICATION LOGS               │
├─────────────────────────────────────┤
│ ├─ Info: API calls
│ ├─ Warning: Slow queries
│ ├─ Error: Exceptions
│ └─ Debug: Detailed flow
└─────────────────────────────────────┘
		 │
		 ▼
┌─────────────────────────────────────┐
│      ALERTING                       │
├─────────────────────────────────────┤
│ ├─ Error rate > 5%
│ ├─ Response time > 1s
│ ├─ Database down
│ └─ Disk space low
└─────────────────────────────────────┘

LOG LEVELS:
DEBUG   - Detailed flow information
INFO    - Important events (API calls)
WARN    - Warning conditions (slow queries)
ERROR   - Error conditions (exceptions)
FATAL   - System failures (database down)
```

---

This completes the visual guide documentation for the Exercise System!
