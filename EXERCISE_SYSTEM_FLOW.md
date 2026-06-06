# Exercise System - Complete Flow Guide

## 📋 Table of Contents
1. [API Endpoints](#api-endpoints)
2. [Exercise Search Flow](#exercise-search-flow)
3. [AI Suggested Exercises Flow](#ai-suggested-exercises-flow)
4. [Data Models](#data-models)
5. [Frontend Integration Points](#frontend-integration-points)
6. [Database Schema](#database-schema)

---

## 🔌 API Endpoints

### **GET /api/exercises** - Search All Exercises
**Purpose:** Browse and search the exercise catalog with filtering and pagination

**Request Query Parameters:**
```
GET /api/exercises?pageNumber=1&pageSize=20&sortBy=name&sortDirection=asc&search=breathing&category=Anxiety&difficulty=beginner&isActive=true
```

| Parameter | Type | Description | Example |
|-----------|------|-------------|---------|
| `pageNumber` | int | Page number (default: 1) | 1 |
| `pageSize` | int | Items per page (1-100, default: 20) | 20 |
| `sortBy` | string | Sort field: name, duration, difficulty, category, createdat | "name" |
| `sortDirection` | string | asc or desc | "asc" |
| `search` | string | Search in name, description, category | "breathing" |
| `category` | string | Filter by category | "Anxiety" |
| `difficulty` | string | beginner, intermediate, advanced | "beginner" |
| `isActive` | bool | Active exercises only | true |

**Response:**
```json
{
  "items": [
	{
	  "id": 1,
	  "name": "Box Breathing 3min",
	  "slug": "box-breathing-3min",
	  "thumbnailUrl": "https://...",
	  "category": "Anxiety Management",
	  "difficulty": "beginner",
	  "shortDescription": "Quick anxiety relief technique",
	  "durationMinutes": 3
	}
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 150,
  "totalPages": 8,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

---

### **GET /api/exercises/id-name/{idName}** - Get Single Exercise by Code
**Purpose:** Get detailed information about a specific exercise

**Request:**
```
GET /api/exercises/id-name/Box_Breathing_3min
```

**Response:**
```json
{
  "id": 1,
  "externalId": "Box_Breathing_3min",
  "slug": "box-breathing-3min",
  "name": "Box Breathing 3min",
  "shortDescription": "Quick anxiety relief technique",
  "fullDescription": "Box breathing is a grounding technique...",
  "category": "Anxiety Management",
  "difficulty": "beginner",
  "type": "Breathing Technique",
  "durationMinutes": 3,
  "calories": null,
  "intensity": "low",
  "equipment": [],
  "targetMuscles": [],
  "instructions": "Follow 4-4-4-4 count",
  "steps": ["Inhale for 4 counts", "Hold for 4 counts", "Exhale for 4 counts", "Hold for 4 counts"],
  "tips": ["Practice in a quiet space", "Repeat 5-10 times"],
  "warnings": ["Stop if dizzy"],
  "benefits": ["Reduces anxiety", "Improves focus"],
  "notes": "Do daily for best results",
  "thumbnailUrl": "https://...",
  "images": ["https://...", "https://..."],
  "videoUrl": "https://...",
  "tags": ["ANX", "STR"],
  "metadata": "{...}",
  "isPremium": false,
  "isFeatured": true,
  "isActive": true,
  "createdAt": "2026-01-15T10:30:00Z",
  "updatedAt": "2026-02-20T15:45:00Z"
}
```

---

### **GET /api/exercises/{exerciseId}** - Get Exercise by ID
**Purpose:** Get exercise details using numeric ID

**Request:**
```
GET /api/exercises/1
```

**Response:** Same as above

---

### **GET /api/exercises/suggested** - Get User's Suggested Exercises
**Purpose:** Get AI-recommended exercises for the current user

**Authentication:** Required (Bearer token)

**Response:**
```json
[
  {
	"exerciseCode": "Box_Breathing_3min",
	"externalId": "Box_Breathing_3min",
	"exerciseId": 1,
	"exerciseName": "Box Breathing 3min",
	"parameter": "ANX",
	"score": 8,
	"scoreRange": "1-9",
	"reason": "Recommended for ANX (Anxiety) support."
  },
  {
	"exerciseCode": "Worry_Scheduling_15min",
	"externalId": "Worry_Scheduling_15min",
	"exerciseId": 2,
	"exerciseName": "Worry Scheduling 15min",
	"parameter": "ANX",
	"score": 8,
	"scoreRange": "1-9",
	"reason": "Recommended based on your latest analysis."
  }
]
```

---

### **PUT /api/exercises/{exerciseId}** - Update Suggested Exercise
**Purpose:** Update a user's suggested exercise recommendation

**Request:**
```json
PUT /api/exercises/1
{
  "parameter": "DEP",
  "score": 12,
  "scoreRange": "10-15"
}
```

**Response:**
```json
{
  "id": 1,
  "userId": 5,
  "journalEntryId": null,
  "exerciseId": 1,
  "exerciseCode": "Box_Breathing_3min",
  "parameter": "DEP",
  "score": 12,
  "scoreRange": "10-15",
  "reason": "Recommended for DEP (Depression) support."
}
```

---

### **DELETE /api/exercises/{exerciseId}** - Remove Suggested Exercise
**Purpose:** Delete a suggested exercise from user's list

**Request:**
```
DELETE /api/exercises/1
```

**Response:** 204 No Content

---

### **DELETE /api/exercises/journal/{journalId}** - Clear Journal Exercises
**Purpose:** Clear all suggested exercises linked to a specific journal entry

**Request:**
```
DELETE /api/exercises/journal/42
```

**Response:** 204 No Content

---

## 🧠 Exercise Search Flow

### **Frontend Search User Journey**

```
User Interface
	↓
[Search Input: "breathing" + Filters: category="Anxiety", difficulty="beginner"]
	↓
Frontend → API Request
	GET /api/exercises?search=breathing&category=Anxiety&difficulty=beginner&pageSize=20
	↓
ExercisesController.GetAll()
	↓
ExerciseService.GetAllAsync()
	├─ Query: db.Exercises.AsNoTracking()
	├─ Filter by: search term, category, difficulty, isActive
	├─ Sort by: sortBy parameter (default: name)
	├─ Pagination: (pageNumber-1)*pageSize
	└─ Project to: ExerciseListItemResponse (lightweight)
	↓
Database Query (SQL)
	SELECT [Id], [Name], [Slug], [ThumbnailUrl], [Category], [Difficulty], 
		   [ShortDescription], [DurationMinutes]
	FROM [Exercises]
	WHERE [IsActive] = 1
	  AND [Category] = 'Anxiety'
	  AND [Difficulty] = 'beginner'
	  AND ([Name] LIKE '%breathing%' OR [ShortDescription] LIKE '%breathing%')
	ORDER BY [Name]
	OFFSET 0 ROWS FETCH NEXT 20 ROWS ONLY
	↓
Response: Paginated Exercise List
	↓
Frontend Displays: Search Results with pagination controls
```

### **Code Example - Frontend (Pseudocode)**

```typescript
// In Angular/React/Vue Component

async function searchExercises() {
  const params = {
	pageNumber: 1,
	pageSize: 20,
	search: 'breathing',
	category: 'Anxiety',
	difficulty: 'beginner',
	sortBy: 'name',
	sortDirection: 'asc'
  };

  try {
	const response = await fetch(`/api/exercises?${new URLSearchParams(params)}`, {
	  method: 'GET',
	  headers: {
		'Authorization': `Bearer ${token}`,
		'Content-Type': 'application/json'
	  }
	});

	const data = await response.json();

	// data.items = [{ id, name, slug, ... }]
	// data.totalPages, data.pageNumber, data.hasNextPage...

	displayExercises(data.items);
	setupPagination(data);

  } catch (error) {
	console.error('Search failed:', error);
  }
}

// Get detailed exercise info
async function viewExerciseDetails(externalId: string) {
  const response = await fetch(`/api/exercises/id-name/${externalId}`, {
	headers: { 'Authorization': `Bearer ${token}` }
  });
  const exercise = await response.json();

  // Display full details: steps, tips, warnings, video, images, etc.
  showExerciseModal(exercise);
}
```

---

## 🤖 AI Suggested Exercises Flow

### **Complete Suggestion Generation Flow**

```
1. USER SUBMITS JOURNAL OR CHAT MESSAGE
		↓
2. Collect Current Scores
		├─ Load UserParameterSnapshot from DB
		└─ Current scores: {ANX: 8, DEP: 5, STR: 7, SLP: 6, SOC: 4, CDT: 3, SAFE: 0, ENG: 2}
		↓
3. Call AI Service (Mock or Real)
		├─ Input: journal_text + current_scores
		├─ MockAIService: Analyzes keywords, applies random deltas
		└─ RealAIService: Calls Mentora AI API (HTTP POST)
		↓
4. AI Response Received
		{
		  "matched_items": [
			{
			  "parameter": "ANX",
			  "items": [{"id": "ANX1", "intensity": 2, "match_text": "anxious"}]
			}
		  ],
		  "new_scores": {ANX: 10, DEP: 5, STR: 8, SLP: 6, SOC: 4, CDT: 3, SAFE: 0, ENG: 2},
		  "deltas": {ANX: +2, DEP: 0, STR: +1, ...},
		  "tags": ["anxiety", "stress"],
		  "suggested_exercises": [
			{"id": "Box_Breathing_3min", "parameter": "ANX", "score": 10, "score_range": "1-9"},
			{"id": "Worry_Scheduling_15min", "parameter": "ANX", "score": 10, "score_range": "1-9"},
			{"id": "Simple_Breathing_1xDay", "parameter": "STR", "score": 8, "score_range": "1-9"}
		  ],
		  "risk_level": "elevated"
		}
		↓
5. Persist Analysis
		└─ JournalService.PersistAnalysisAsync() / ChatService.UpdateChatSummaryAsync()
		↓
6. Resolve Exercises
		├─ For each suggested exercise: {"id": "Box_Breathing_3min", ...}
		├─ Query DB: SELECT * FROM Exercises WHERE 
		│           ExternalId='Box_Breathing_3min' OR 
		│           Slug='box-breathing-3min' OR 
		│           Name='Box Breathing 3min'
		├─ Found: Exercise with Id=1, ExternalId="Box_Breathing_3min", Name="Box Breathing 3min"
		└─ Store Exercise reference
		↓
7. Create SuggestedExercise Records
		├─ SuggestedExercise {
		│   UserId: 5,
		│   JournalEntryId: 42 (or null for chat),
		│   ExerciseId: 1,        ← Foreign key to Exercise table
		│   ExerciseCode: "Box_Breathing_3min",
		│   Parameter: "ANX",
		│   Score: 10,
		│   ScoreRange: "1-9",
		│   Reason: "Recommended for ANX (Anxiety) support."
		│ }
		└─ db.SuggestedExercises.Add(record)
		↓
8. Save to Database
		├─ INSERT INTO SuggestedExercises (...) VALUES (...)
		└─ Exercises table NOT modified (only referenced)
		↓
9. Update UserParameterSnapshot
		└─ new_scores → UserParameterSnapshot
		↓
10. Return Response to Frontend
		{
		  "suggested_exercises": [
			{
			  "exerciseCode": "Box_Breathing_3min",
			  "exerciseName": "Box Breathing 3min",
			  "exerciseId": 1,
			  "parameter": "ANX",
			  "score": 10,
			  "scoreRange": "1-9",
			  "reason": "Recommended for ANX support."
			}
		  ]
		}
		↓
11. Frontend Displays Suggestions
		└─ User sees recommended exercises with reason
```

### **Code Flow Example**

```csharp
// 1. User submits journal
public async Task<JournalResponse> SubmitAsync(int userId, SubmitJournalRequest request)
{
	// Get current scores from DB
	var snapshot = await LoadOrCreateUserSnapshotAsync(userId);
	var currentScores = snapshot.ToParametersDictionary();

	// Call AI (MockAIService or RealAIService)
	var analysis = await ai.AnalyseAsync(request.JournalText, currentScores);
	// Returns: MentoraAnalyzeResponse with suggested_exercises

	// Create journal entry
	var entry = new JournalEntry { UserId = userId, JournalText = request.JournalText };
	db.JournalEntries.Add(entry);
	await db.SaveChangesAsync();

	// Process suggestions from AI response
	var persistedSuggestions = await PersistAnalysisAsync(
		entry.Id, userId, analysis.Response);

	// Update user scores
	snapshot.UpdateFromDictionary(analysis.Response.NewScores);
	await db.SaveChangesAsync();

	return ToJournalResponse(analysis.Response, persistedSuggestions);
}

// 2. Persist suggested exercises
private async Task<List<SuggestedExercise>> PersistAnalysisAsync(
	int journalId, int userId, MentoraAnalyzeResponse response)
{
	// Get exercise codes from AI: ["Box_Breathing_3min", "Worry_Scheduling_15min", ...]
	var suggestionKeys = response.SuggestedExercises
		.Select(s => s.Id.Trim())
		.ToHashSet();

	// Query DB for exercises (AsNoTracking for performance)
	var knownExercises = await db.Exercises
		.AsNoTracking()
		.Where(e => e.IsActive)
		.Where(e => suggestionKeys.Contains(e.ExternalId) || 
					suggestionKeys.Contains(e.Slug) || 
					suggestionKeys.Contains(e.Name))
		.ToListAsync();

	// Build lookup dictionaries
	var byExternalId = knownExercises.ToDictionary(e => e.ExternalId);
	var bySlug = knownExercises.ToDictionary(e => e.Slug);
	var byName = knownExercises.ToDictionary(e => e.Name);

	// For each AI suggestion
	foreach (var suggestion in response.SuggestedExercises)
	{
		// Try to find matching exercise
		if (!TryResolveExercise(byExternalId, bySlug, byName, 
							   suggestion.Id, out var exercise))
		{
			// Not found - skip this suggestion
			logger.LogWarning("Exercise '{code}' not found", suggestion.Id);
			continue;
		}

		// Create SuggestedExercise record
		var suggested = new SuggestedExercise
		{
			UserId = userId,
			JournalEntryId = journalId,
			ExerciseId = exercise.Id,           // ← Foreign key
			ExerciseCode = exercise.ExternalId,
			Parameter = suggestion.Parameter,
			Score = suggestion.Score,
			ScoreRange = suggestion.ScoreRange,
			Reason = BuildReason(exercise, suggestion.Parameter)
		};

		db.SuggestedExercises.Add(suggested);
	}

	await db.SaveChangesAsync();
	return mappedExercises;
}
```

---

## 📦 Data Models

### **Exercise Entity** (Exercise Catalog)
```csharp
public class Exercise
{
	public int Id { get; set; }                      // PK: Auto-increment
	public string ExternalId { get; set; }           // Unique: "Box_Breathing_3min"
	public string Slug { get; set; }                 // Unique: "box-breathing-3min"
	public string Name { get; set; }                 // "Box Breathing 3min"
	public string? ShortDescription { get; set; }    // Brief summary
	public string? FullDescription { get; set; }     // Detailed description
	public string? Category { get; set; }            // "Anxiety Management"
	public string? Difficulty { get; set; }          // "beginner", "intermediate", "advanced"
	public string? Type { get; set; }                // "Breathing Technique"
	public int? DurationMinutes { get; set; }        // 3, 5, 15, etc.
	public int? Calories { get; set; }
	public string? Intensity { get; set; }           // "low", "medium", "high"
	public List<string> Equipment { get; set; }      // []
	public List<string> TargetMuscles { get; set; }  // []
	public string? Instructions { get; set; }
	public List<string> Steps { get; set; }          // ["Step 1", "Step 2", ...]
	public List<string> Tips { get; set; }
	public List<string> Warnings { get; set; }
	public List<string> Benefits { get; set; }
	public string? Notes { get; set; }
	public string? ThumbnailUrl { get; set; }
	public List<string> Images { get; set; }
	public string? VideoUrl { get; set; }
	public List<string> Tags { get; set; }           // ["ANX", "STR"]
	public string? Metadata { get; set; }            // JSON metadata
	public bool IsPremium { get; set; }
	public bool IsFeatured { get; set; }
	public bool IsActive { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? UpdatedAt { get; set; }
}

// Database Indexes:
// - PK: Id
// - UNIQUE: ExternalId
// - UNIQUE: Slug
// - INDEX: Name
// - INDEX: IsActive, Category, Difficulty
```

### **SuggestedExercise Entity** (User Recommendations)
```csharp
public class SuggestedExercise
{
	public int Id { get; set; }                      // PK: Auto-increment
	public int UserId { get; set; }                  // FK to User
	public int? JournalEntryId { get; set; }         // FK to JournalEntry (nullable)
	public int? ExerciseId { get; set; }             // FK to Exercise (nullable)
	public string ExerciseCode { get; set; }         // "Box_Breathing_3min"
	public string Parameter { get; set; }            // "ANX", "DEP", etc.
	public int Score { get; set; }                   // Current parameter score
	public string ScoreRange { get; set; }           // "1-9", "10-15"
	public string? Reason { get; set; }              // "Recommended for ANX support"

	// Navigation properties
	public User? User { get; set; }
	public JournalEntry? JournalEntry { get; set; }
	public Exercise? Exercise { get; set; }          // Lazy-loaded when needed
}

// Database Indexes:
// - PK: Id
// - FK: UserId, ExerciseId, JournalEntryId
// - UNIQUE: UserId + ExerciseId (one suggestion per exercise per user)
// - UNIQUE: UserId + ExerciseCode (for legacy matching)
// - INDEX: JournalEntryId
```

---

## 🎨 Frontend Integration Points

### **1. Exercise Search/Browse Page**

**Component Flow:**
```
┌─ ExerciseBrowserComponent
│  ├─ SearchInput (text, filters)
│  ├─ FilterPanel
│  │  ├─ CategoryDropdown
│  │  ├─ DifficultySelector
│  │  └─ DurationSlider
│  ├─ ExerciseList (paginated)
│  │  └─ ExerciseCard (clickable)
│  └─ Pagination Controls
└─ ExerciseDetailModal (on click)
   ├─ Title, Description, Video
   ├─ Steps, Tips, Warnings
   ├─ Benefits, Duration
   └─ "Start Now" / "Save" button
```

**API Calls:**
```typescript
// Search with filters
GET /api/exercises?search=breathing&category=Anxiety&difficulty=beginner&pageSize=20

// View details
GET /api/exercises/id-name/Box_Breathing_3min
```

---

### **2. Suggested Exercises Widget**

**Component Flow:**
```
┌─ SuggestedExercisesWidget
│  └─ SuggestedExerciseList
│     ├─ ExerciseRecommendationCard
│     │  ├─ Exercise Name
│     │  ├─ Reason (Why recommended)
│     │  ├─ Parameter & Score
│     │  └─ Action Buttons
│     │     ├─ "Start Now" → Navigate to exercise
│     │     ├─ "View Details" → Show modal
│     │     ├─ "Edit" → PUT /api/exercises/{id}
│     │     └─ "Dismiss" → DELETE /api/exercises/{id}
```

**API Calls:**
```typescript
// Get user's suggested exercises
GET /api/exercises/suggested

// Trigger when journal submitted or chat ended
// (Backend automatically generates suggestions via AI)

// Edit a suggestion
PUT /api/exercises/1
{ "parameter": "DEP", "score": 12, "scoreRange": "10-15" }

// Remove a suggestion
DELETE /api/exercises/1
```

---

### **3. Journal Submission Flow**

**Component Flow:**
```
User writes journal text
	↓
[Submit Button]
	↓
POST /api/journals
{ "journalText": "I'm feeling very anxious today..." }
	↓
Backend:
1. Call AI with journal text
2. AI returns suggestions
3. Save to DB
4. Return response
	↓
Response includes:
{
  "journal": {...},
  "suggestedExercises": [
	{
	  "exerciseCode": "Box_Breathing_3min",
	  "exerciseName": "Box Breathing 3min",
	  "reason": "Recommended for ANX support"
	}
  ],
  "riskLevel": "elevated"
}
	↓
Frontend displays suggestions card
```

---

### **4. Chat Summary with Exercises**

**Component Flow:**
```
User completes chat conversation
	↓
[End Chat / Generate Summary]
	↓
POST /api/chats/{chatId}/summarize
	↓
Backend:
1. Call AI to summarize chat
2. AI returns memory update + suggestions
3. Save to DB
4. Return response
	↓
Frontend displays:
- Summary of conversation
- Suggested exercises based on chat
- Memory notes
```

---

## 🗄️ Database Schema

### **Table Relationships**

```
┌─────────────────┐
│   Users         │
│─────────────────│
│ Id (PK)         │
│ Email           │
│ ...             │
└────────┬────────┘
		 │
		 │ 1:N
		 │
	┌────▼─────────────────┐     
	│ SuggestedExercises   │     
	│──────────────────────│     
	│ Id (PK)              │     
	│ UserId (FK) ────┐    │     
	│ ExerciseId (FK)─┼────┼──┐
	│ JournalEntryId   │    │  │
	│ Parameter        │    │  │
	│ Score            │    │  │
	│ ScoreRange       │    │  │
	│ Reason           │    │  │
	└────┬─────────────┘    │  │
		 │                  │  │
		 │ N:1              │  │
		 └──────────────────┘  │
								│
					┌───────────▼─────────────┐
					│   Exercises             │
					│─────────────────────────│
					│ Id (PK)                 │
					│ ExternalId (UNIQUE)     │
					│ Slug (UNIQUE)           │
					│ Name                    │
					│ Category                │
					│ Difficulty              │
					│ Description             │
					│ Steps, Tips, Benefits   │
					│ DurationMinutes         │
					│ IsActive                │
					└─────────────────────────┘

SuggestedExercises.ExerciseId → Exercises.Id
SuggestedExercises.UserId → Users.Id
SuggestedExercises.JournalEntryId → JournalEntries.Id
```

### **Key Indexes for Performance**

```sql
-- Exercise Lookups (Search)
CREATE INDEX IX_Exercises_Name ON Exercises(Name)
CREATE INDEX IX_Exercises_ExternalId ON Exercises(ExternalId) UNIQUE
CREATE INDEX IX_Exercises_Slug ON Exercises(Slug) UNIQUE
CREATE INDEX IX_Exercises_IsActive_Category_Difficulty 
	ON Exercises(IsActive, Category, Difficulty)

-- Suggestion Queries
CREATE UNIQUE INDEX IX_SuggestedExercises_UserId_ExerciseId 
	ON SuggestedExercises(UserId, ExerciseId)
	WHERE ExerciseId IS NOT NULL

CREATE INDEX IX_SuggestedExercises_JournalEntryId 
	ON SuggestedExercises(JournalEntryId)

CREATE INDEX IX_SuggestedExercises_UserId_ExerciseCode 
	ON SuggestedExercises(UserId, ExerciseCode)
```

---

## 🔄 Search vs AI Suggestions - Comparison

| Feature | Search | AI Suggestions |
|---------|--------|-----------------|
| **Initiated By** | User click/search | System (journal/chat) |
| **Data Source** | User query | AI analysis + parameter scores |
| **Endpoint** | GET /api/exercises | GET /api/exercises/suggested |
| **Filtering** | Manual (category, difficulty) | Automatic (based on scores) |
| **Personalization** | General catalog | User-specific |
| **Purpose** | Browse/learn | Targeted intervention |
| **Storage** | None | SuggestedExercises table |
| **Persistence** | Temporary (state) | Database record |

---

## 🚀 Complete User Journey Example

### **Scenario: User Reports Anxiety**

```
1. USER ACTION
   └─ Opens app, writes journal: "I'm feeling very anxious and can't sleep"

2. FRONTEND
   └─ POST /api/journals
	  {
		"journalText": "I'm feeling very anxious and can't sleep"
	  }

3. BACKEND - JournalService.SubmitAsync()
   ├─ Load current scores: {ANX: 5, SLP: 3, ...}
   ├─ Call AI: AnalyseAsync("I'm feeling very anxious...", scores)
   └─ AI Response:
	  {
		"new_scores": {ANX: 10, SLP: 2, ...},
		"suggested_exercises": [
		  {"id": "Box_Breathing_3min", "parameter": "ANX", "score": 10},
		  {"id": "Sleep_Schedule_Builder", "parameter": "SLP", "score": 2},
		  {"id": "Simple_Breathing_1xDay", "parameter": "STR", "score": 8}
		]
	  }

4. BACKEND - PersistAnalysisAsync()
   ├─ Query exercises from DB
   ├─ Match: "Box_Breathing_3min" → Exercise.Id = 1
   ├─ Match: "Sleep_Schedule_Builder" → Exercise.Id = 15
   ├─ Create SuggestedExercise records
   └─ Save to database

5. FRONTEND RESPONSE
   {
	 "journalId": 42,
	 "suggestedExercises": [
	   {
		 "exerciseName": "Box Breathing 3min",
		 "reason": "Recommended for ANX (Anxiety) support",
		 "parameter": "ANX",
		 "score": 10
	   },
	   {
		 "exerciseName": "Sleep Schedule Builder",
		 "reason": "Recommended for SLP (Sleep) support",
		 "parameter": "SLP",
		 "score": 2
	   }
	 ]
   }

6. FRONTEND DISPLAY
   └─ Shows suggestion card:
	  "Based on your journal, we recommend:
	   • Box Breathing 3min - For anxiety
	   • Sleep Schedule Builder - For sleep"

7. USER ACTION - Click "View Details"
   └─ GET /api/exercises/id-name/Box_Breathing_3min
	  → Shows full exercise details, video, steps, tips

8. USER ACTION - Click "Start Now"
   └─ Navigate to exercise execution screen
   └─ Begin 3-minute guided breathing exercise

9. USER ACTION - Click "Dismiss"
   └─ DELETE /api/exercises/{suggestedExerciseId}
   └─ Exercise removed from suggestions

10. LATER - Check suggested exercises
	└─ GET /api/exercises/suggested
	   → Returns user's active suggestions with reasons
```

---

## 🔍 Search Features in Detail

### **Full-Text Search**
```csharp
// Searches across multiple fields
GET /api/exercises?search=breathing

// Matches:
// - Name: "Box Breathing" ✓
// - ShortDescription: "A breathing technique..." ✓
// - Category: "Breathing Management" ✓
```

### **Filter Combinations**
```
// Anxiety + Beginner Level + Short Duration
GET /api/exercises?category=Anxiety&difficulty=beginner&durationMax=5

// By Difficulty
GET /api/exercises?difficulty=advanced

// Premium Only
GET /api/exercises?isPremium=true

// Active Exercises
GET /api/exercises?isActive=true (default)
```

### **Sorting Options**
```
// By Name (default)
GET /api/exercises?sortBy=name&sortDirection=asc

// By Duration
GET /api/exercises?sortBy=duration&sortDirection=desc

// By Difficulty Level
GET /api/exercises?sortBy=difficulty

// By Creation Date
GET /api/exercises?sortBy=createdat&sortDirection=desc

// By Category
GET /api/exercises?sortBy=category
```

---

## 📊 Performance Optimization

### **Database Query Optimization**
```csharp
// ✅ GOOD - Uses AsNoTracking for read-only queries
var exercises = await db.Exercises
	.AsNoTracking()
	.Where(e => e.IsActive)
	.OrderBy(e => e.Name)
	.Take(20)
	.ToListAsync();

// ✅ GOOD - Uses SELECT projection (lightweight)
var suggestions = await db.SuggestedExercises
	.AsNoTracking()
	.Include(se => se.Exercise)
	.Where(se => se.UserId == userId)
	.Select(se => new SuggestedExerciseResponse(
		se.ExerciseCode,
		se.ExerciseId,
		se.Exercise.Name,  // Loaded via Include
		...))
	.ToListAsync();

// ✅ GOOD - Indexes used for quick lookup
var exercise = await db.Exercises
	.FirstOrDefaultAsync(e => e.ExternalId == "Box_Breathing_3min");
// Uses: INDEX ON ExternalId
```

### **Caching Strategy**
```csharp
// Exercise catalog can be cached (rarely changes)
// Cache key: "exercises:all"
// Invalidated when exercises updated

// User suggestions should NOT be cached
// Fresh data important for personalization
```

---

## ✅ Summary

**To use Exercises in your frontend:**

1. **Browse/Search**: `GET /api/exercises?search=...&filters...`
2. **View Details**: `GET /api/exercises/id-name/{externalId}`
3. **Get Suggestions**: `GET /api/exercises/suggested`
4. **Update Suggestion**: `PUT /api/exercises/{id}`
5. **Remove Suggestion**: `DELETE /api/exercises/{id}`

**AI Integration:**
- Automatic when journal submitted or chat summarized
- AI returns exercise recommendations
- System links to Exercise catalog
- User sees personalized suggestions

**Data Flow:**
- Exercise Catalog → Search/Browse (read-only)
- User Actions → Journal/Chat (triggers AI)
- AI Response → Suggestions → SuggestedExercises (stored)
- Suggestions → User Dashboard (personalized)
