# Database Exercise Operations - SQL & Troubleshooting

## 🔍 SQL Queries for Exercise Data

### **1. Search Exercises**

```sql
-- Find exercises by keyword
SELECT 
	Id, 
	ExternalId, 
	Name, 
	Category, 
	Difficulty, 
	DurationMinutes,
	ShortDescription
FROM Exercises
WHERE IsActive = 1
  AND (
	Name LIKE '%breathing%'
	OR ShortDescription LIKE '%breathing%'
	OR Category LIKE '%breathing%'
  )
ORDER BY Name
LIMIT 20;

-- Search with category and difficulty filters
SELECT 
	Id, 
	ExternalId, 
	Name, 
	Category, 
	Difficulty,
	DurationMinutes
FROM Exercises
WHERE IsActive = 1
  AND Category = 'Anxiety Management'
  AND Difficulty = 'beginner'
  AND Name LIKE '%box%'
ORDER BY Name;

-- Count total exercises by category
SELECT 
	Category,
	Difficulty,
	COUNT(*) as ExerciseCount
FROM Exercises
WHERE IsActive = 1
GROUP BY Category, Difficulty
ORDER BY Category, Difficulty;
```

### **2. Get Exercise Details**

```sql
-- Get full exercise by ExternalId
SELECT 
	Id,
	ExternalId,
	Slug,
	Name,
	ShortDescription,
	FullDescription,
	Category,
	Difficulty,
	Type,
	DurationMinutes,
	Calories,
	Intensity,
	Equipment,
	TargetMuscles,
	Instructions,
	Steps,
	Tips,
	Warnings,
	Benefits,
	Notes,
	ThumbnailUrl,
	Images,
	VideoUrl,
	Tags,
	Metadata,
	IsPremium,
	IsFeatured,
	IsActive,
	CreatedAt,
	UpdatedAt
FROM Exercises
WHERE ExternalId = 'Box_Breathing_3min'
  AND IsActive = 1;

-- Get all active exercises sorted by creation date
SELECT 
	Id,
	ExternalId,
	Name,
	Category,
	CreatedAt,
	UpdatedAt
FROM Exercises
WHERE IsActive = 1
ORDER BY CreatedAt DESC
LIMIT 100;
```

### **3. User Suggested Exercises**

```sql
-- Get user's current suggestions
SELECT 
	se.Id,
	se.ExerciseId,
	se.ExerciseCode,
	se.Parameter,
	se.Score,
	se.ScoreRange,
	se.Reason,
	e.Id as ExerciseDBId,
	e.Name as ExerciseName,
	e.Category,
	e.DurationMinutes
FROM SuggestedExercises se
LEFT JOIN Exercises e ON se.ExerciseId = e.Id
WHERE se.UserId = 5  -- Replace with actual user ID
ORDER BY se.CreatedAt DESC;

-- Count suggestions per parameter for a user
SELECT 
	Parameter,
	COUNT(*) as SuggestionCount
FROM SuggestedExercises
WHERE UserId = 5
GROUP BY Parameter
ORDER BY SuggestionCount DESC;

-- Get suggestions linked to a specific journal
SELECT 
	se.Id,
	se.ExerciseCode,
	se.Parameter,
	se.Score,
	se.Reason,
	e.Name,
	e.Category
FROM SuggestedExercises se
LEFT JOIN Exercises e ON se.ExerciseId = e.Id
WHERE se.JournalEntryId = 42;  -- Replace with journal ID
```

### **4. Exercise Lookup Methods**

```sql
-- By ExternalId (Primary lookup method)
SELECT * FROM Exercises 
WHERE ExternalId = 'Box_Breathing_3min' 
  AND IsActive = 1;

-- By Slug (Alternative lookup)
SELECT * FROM Exercises 
WHERE Slug = 'box-breathing-3min' 
  AND IsActive = 1;

-- By Name (Fallback lookup)
SELECT * FROM Exercises 
WHERE Name = 'Box Breathing 3min' 
  AND IsActive = 1;

-- Check if exercise exists before creating suggestion
IF EXISTS (
	SELECT 1 FROM Exercises 
	WHERE ExternalId = 'Box_Breathing_3min' AND IsActive = 1
)
BEGIN
	PRINT 'Exercise exists - safe to create suggestion'
END
ELSE
BEGIN
	PRINT 'Exercise NOT found - suggestion will be skipped'
END;
```

### **5. Data Quality Checks**

```sql
-- Check for duplicate ExternalIds
SELECT 
	ExternalId, 
	COUNT(*) as DuplicateCount
FROM Exercises
WHERE ExternalId IS NOT NULL
GROUP BY ExternalId
HAVING COUNT(*) > 1
ORDER BY DuplicateCount DESC;

-- Check for exercises without ExternalId
SELECT 
	Id, 
	Name, 
	Slug,
	CreatedAt
FROM Exercises
WHERE ExternalId IS NULL 
   OR LTRIM(RTRIM(ExternalId)) = '';

-- Check for inactive exercises with suggestions
SELECT 
	se.Id,
	se.UserId,
	se.ExerciseCode,
	e.Id as ExerciseId,
	e.IsActive
FROM SuggestedExercises se
LEFT JOIN Exercises e ON se.ExerciseId = e.Id
WHERE e.IsActive = 0;  -- Might need cleanup

-- Verify all suggestion codes exist in exercises
SELECT DISTINCT se.ExerciseCode
FROM SuggestedExercises se
LEFT JOIN Exercises e ON se.ExerciseCode = e.ExternalId
WHERE e.Id IS NULL;  -- Orphaned suggestions
```

### **6. Performance Analysis**

```sql
-- Exercises by category (for filtering)
SELECT 
	Category,
	COUNT(*) as Count
FROM Exercises
WHERE IsActive = 1
GROUP BY Category
ORDER BY Count DESC;

-- Most recommended exercises
SELECT TOP 20
	e.Id,
	e.Name,
	COUNT(se.Id) as SuggestionCount
FROM Exercises e
LEFT JOIN SuggestedExercises se ON e.Id = se.ExerciseId
WHERE e.IsActive = 1
GROUP BY e.Id, e.Name
ORDER BY SuggestionCount DESC;

-- Exercise usage by parameter
SELECT 
	se.Parameter,
	COUNT(DISTINCT se.UserId) as UniqueUsers,
	COUNT(*) as TotalSuggestions,
	AVG(se.Score) as AvgScore
FROM SuggestedExercises se
GROUP BY se.Parameter
ORDER BY TotalSuggestions DESC;

-- Check index usage
SELECT 
	OBJECT_NAME(s.object_id) as TableName,
	i.name as IndexName,
	s.user_seeks,
	s.user_scans,
	s.user_lookups
FROM sys.dm_db_index_usage_stats s
JOIN sys.indexes i ON s.object_id = i.object_id 
  AND s.index_id = i.index_id
WHERE OBJECT_NAME(s.object_id) IN ('Exercises', 'SuggestedExercises')
ORDER BY s.user_seeks + s.user_scans + s.user_lookups DESC;
```

---

## 🛠️ Troubleshooting Guide

### **Issue 1: IDENTITY_INSERT Error**

```
Error: Cannot insert explicit value for identity column 'Id' 
when IDENTITY_INSERT is set to OFF
```

**Cause:** Code is trying to set Exercise.Id explicitly

**Solution:**
```csharp
// ❌ WRONG - Causes IDENTITY_INSERT error
var exercise = new Exercise { 
	Id = 5,  // Don't set this!
	Name = "Test",
	ExternalId = "Test_EX",
	Slug = "test-ex",
	IsActive = true
};
db.Exercises.Add(exercise);

// ✅ CORRECT - Let database auto-generate ID
var exercise = new Exercise { 
	Name = "Test",
	ExternalId = "Test_EX",
	Slug = "test-ex",
	IsActive = true
};
db.Exercises.Add(exercise);

// ✅ ALSO CORRECT - When referencing existing exercise
var suggested = new SuggestedExercise {
	UserId = userId,
	ExerciseId = exercise.Id,  // Foreign key only
	ExerciseCode = exercise.ExternalId,
	// Don't assign: Exercise = exercise (untracked)
};
```

**Verification:**
```sql
-- Check if IDENTITY_INSERT is OFF (should be)
SELECT 
	OBJECTPROPERTY(OBJECT_ID('[Exercises]'), 'TableHasIdentity') as HasIdentity,
	IDENT_CURRENT('[Exercises]') as CurrentIdentitySeed;
```

---

### **Issue 2: Exercise Not Found When Creating Suggestion**

```
Warning: Skipping unknown exercise 'Box_Breathing_3min' 
for user {UserId}
```

**Cause:** Exercise doesn't exist in database or is inactive

**Diagnosis:**
```sql
-- Check if exercise exists
SELECT * FROM Exercises 
WHERE ExternalId = 'Box_Breathing_3min';

-- Check if it's active
SELECT Id, Name, ExternalId, IsActive FROM Exercises 
WHERE ExternalId = 'Box_Breathing_3min';

-- Check EXX.json file location
SELECT TOP 10 * FROM Exercises ORDER BY CreatedAt DESC;
```

**Solution:**
1. Ensure EXX.json is in correct location:
   - `{ContentRootPath}/EXX.json` OR
   - `{ContentRootPath}/../EXX.json`

2. Verify configuration in `appsettings.json`:
   ```json
   {
	 "Exercises": {
	   "SourcePath": "EXX.json"  // or full path
	 }
   }
   ```

3. Seed exercises manually:
   ```csharp
   var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
   await ExerciseCatalogSyncService.SyncAsync(
	   db, 
	   "path/to/EXX.json", 
	   logger
   );
   ```

---

### **Issue 3: Duplicate Exercises**

```sql
-- Find duplicates
SELECT 
	ExternalId,
	COUNT(*) as Count
FROM Exercises
WHERE ExternalId IS NOT NULL
GROUP BY ExternalId
HAVING COUNT(*) > 1;

-- Remove duplicates (keep one)
DELETE FROM SuggestedExercises 
WHERE ExerciseId NOT IN (
	SELECT MIN(Id) FROM Exercises 
	WHERE ExternalId = 'Box_Breathing_3min'
)
AND ExerciseId IN (
	SELECT Id FROM Exercises 
	WHERE ExternalId = 'Box_Breathing_3min'
);

DELETE FROM Exercises
WHERE ExternalId = 'Box_Breathing_3min'
AND Id NOT IN (
	SELECT MIN(Id) FROM Exercises 
	WHERE ExternalId = 'Box_Breathing_3min'
	GROUP BY ExternalId
);
```

---

### **Issue 4: Untracked Exercise in Navigation Property**

```csharp
// ❌ WRONG - Untracked exercise causes issues
var exercise = await db.Exercises.AsNoTracking()
	.FirstOrDefaultAsync(e => e.ExternalId == code);

var suggestion = new SuggestedExercise {
	ExerciseId = exercise.Id,
	Exercise = exercise  // ❌ Untracked! Causes insert attempt
};

// ✅ CORRECT - Don't assign untracked entity
var exercise = await db.Exercises.AsNoTracking()
	.FirstOrDefaultAsync(e => e.ExternalId == code);

var suggestion = new SuggestedExercise {
	ExerciseId = exercise.Id,  // ✅ Only foreign key
	// Don't assign Exercise property
};

// ✅ ALSO CORRECT - Track the exercise if needed
var exercise = await db.Exercises
	.FirstOrDefaultAsync(e => e.ExternalId == code);  // No AsNoTracking()

var suggestion = new SuggestedExercise {
	ExerciseId = exercise.Id,
	Exercise = exercise  // ✅ Tracked entity - safe to assign
};
```

---

### **Issue 5: Missing Exercise IDs in Suggestions**

```sql
-- Find suggestions with null ExerciseId
SELECT 
	Id,
	UserId,
	ExerciseCode,
	ExerciseId,
	CreatedAt
FROM SuggestedExercises
WHERE ExerciseId IS NULL;

-- Check which exercise codes are missing
SELECT DISTINCT se.ExerciseCode
FROM SuggestedExercises se
LEFT JOIN Exercises e ON se.ExerciseId = e.Id
WHERE se.ExerciseId IS NULL;

-- Find matching exercises if code exists
SELECT 
	e.Id,
	e.ExternalId,
	e.Name
FROM Exercises e
WHERE e.ExternalId IN (
	SELECT DISTINCT se.ExerciseCode
	FROM SuggestedExercises se
	WHERE se.ExerciseId IS NULL
);

-- Update suggestions with correct ExerciseId
UPDATE SuggestedExercises se
SET se.ExerciseId = e.Id
FROM Exercises e
WHERE se.ExerciseCode = e.ExternalId
AND se.ExerciseId IS NULL;
```

---

## 📊 Database Maintenance

### **Regular Cleanup Queries**

```sql
-- 1. Remove orphaned suggestions (exercise deleted)
DELETE FROM SuggestedExercises
WHERE ExerciseId NOT IN (
	SELECT Id FROM Exercises
)
AND ExerciseId IS NOT NULL;

-- 2. Update suggestions for inactive exercises
UPDATE SuggestedExercises
SET ExerciseId = NULL
WHERE ExerciseId IN (
	SELECT Id FROM Exercises WHERE IsActive = 0
);

-- 3. Standardize ExternalIds
UPDATE Exercises
SET ExternalId = TRIM(ExternalId)
WHERE ExternalId IS NOT NULL;

-- 4. Fix null ExternalIds
UPDATE Exercises
SET ExternalId = CONCAT('EX_', Id)
WHERE ExternalId IS NULL 
   OR LTRIM(RTRIM(ExternalId)) = '';

-- 5. Archive old suggestions
DELETE FROM SuggestedExercises
WHERE CreatedAt < DATEADD(MONTH, -6, GETDATE())
AND JournalEntryId IS NOT NULL;  -- Keep recent ones

-- 6. Reindex exercise tables
ALTER INDEX ALL ON Exercises REBUILD;
ALTER INDEX ALL ON SuggestedExercises REBUILD;

-- 7. Update statistics
UPDATE STATISTICS Exercises;
UPDATE STATISTICS SuggestedExercises;
```

### **Database Health Check**

```sql
-- Full health report
SELECT 
	'Exercises' as TableName,
	COUNT(*) as RecordCount
FROM Exercises
UNION ALL
SELECT 
	'SuggestedExercises',
	COUNT(*)
FROM SuggestedExercises
UNION ALL
SELECT 
	'Exercises (Active)',
	COUNT(*)
FROM Exercises
WHERE IsActive = 1
UNION ALL
SELECT 
	'Suggestions (Linked)',
	COUNT(*)
FROM SuggestedExercises
WHERE ExerciseId IS NOT NULL;

-- Check for data integrity issues
SELECT 
	'Missing ExternalId' as Issue,
	COUNT(*) as Count
FROM Exercises
WHERE ExternalId IS NULL OR LTRIM(RTRIM(ExternalId)) = ''
UNION ALL
SELECT 
	'Duplicate ExternalId',
	COUNT(*)
FROM (
	SELECT ExternalId, COUNT(*) as Count
	FROM Exercises
	WHERE ExternalId IS NOT NULL
	GROUP BY ExternalId
	HAVING COUNT(*) > 1
) x
UNION ALL
SELECT 
	'Orphaned Suggestions',
	COUNT(*)
FROM SuggestedExercises
WHERE ExerciseId IS NOT NULL
  AND ExerciseId NOT IN (SELECT Id FROM Exercises)
UNION ALL
SELECT 
	'Inactive Exercise References',
	COUNT(*)
FROM SuggestedExercises se
JOIN Exercises e ON se.ExerciseId = e.Id
WHERE e.IsActive = 0;
```

---

## 📈 Query Performance Tips

### **Indexes to Create (if not exists)**

```sql
-- Primary indexes (usually exist)
CREATE UNIQUE INDEX IX_Exercises_Id ON Exercises(Id);
CREATE UNIQUE INDEX IX_Exercises_ExternalId ON Exercises(ExternalId);
CREATE UNIQUE INDEX IX_Exercises_Slug ON Exercises(Slug);

-- Search indexes
CREATE INDEX IX_Exercises_Name ON Exercises(Name);
CREATE INDEX IX_Exercises_IsActive ON Exercises(IsActive);
CREATE INDEX IX_Exercises_Category ON Exercises(Category);
CREATE INDEX IX_Exercises_Difficulty ON Exercises(Difficulty);

-- Composite indexes for common queries
CREATE INDEX IX_Exercises_IsActive_Category_Difficulty 
	ON Exercises(IsActive, Category, Difficulty);

-- Suggestion indexes
CREATE INDEX IX_SuggestedExercises_UserId ON SuggestedExercises(UserId);
CREATE INDEX IX_SuggestedExercises_ExerciseId ON SuggestedExercises(ExerciseId);
CREATE INDEX IX_SuggestedExercises_JournalEntryId ON SuggestedExercises(JournalEntryId);

-- Composite index for user suggestions
CREATE UNIQUE INDEX IX_SuggestedExercises_UserId_ExerciseId 
	ON SuggestedExercises(UserId, ExerciseId)
	WHERE ExerciseId IS NOT NULL;
```

### **Query Optimization Examples**

```sql
-- ❌ SLOW - Full table scan
SELECT * FROM Exercises
WHERE Name LIKE '%breathing%';

-- ✅ FAST - Uses index
SELECT * FROM Exercises
WHERE ExternalId = 'Box_Breathing_3min'
  AND IsActive = 1;

-- ❌ SLOW - Multiple JOINs, full scan
SELECT *
FROM SuggestedExercises
WHERE ExerciseCode LIKE 'Box%';

-- ✅ FAST - Direct foreign key join with index
SELECT 
	se.Id,
	se.Parameter,
	e.Name
FROM SuggestedExercises se
JOIN Exercises e ON se.ExerciseId = e.Id
WHERE se.UserId = 5;
```

---

## 🔐 Security Considerations

### **SQL Injection Prevention**

```csharp
// ❌ VULNERABLE - SQL Injection risk
var userInput = request.search;
var sql = $"SELECT * FROM Exercises WHERE Name LIKE '%{userInput}%'";

// ✅ SAFE - Parameterized query
var search = $"%{request.search}%";
var exercises = await db.Exercises
	.Where(e => e.Name.Contains(request.search))
	.ToListAsync();

// Or with raw SQL parameters
var exercises = await db.Exercises
	.FromSqlInterpolated(
		$"SELECT * FROM Exercises WHERE Name LIKE {'%' + request.search + '%'}"
	)
	.ToListAsync();
```

### **Data Access Control**

```csharp
// ❌ WRONG - User can see others' suggestions
var suggestions = await db.SuggestedExercises
	.Where(se => se.Id == id)
	.ToListAsync();

// ✅ CORRECT - User can only see own suggestions
var userId = User.GetUserId();
var suggestions = await db.SuggestedExercises
	.Where(se => se.Id == id && se.UserId == userId)
	.ToListAsync();
```

---

## 📋 Maintenance Checklist

- [ ] Weekly: Run health check query
- [ ] Weekly: Verify no orphaned records
- [ ] Monthly: Rebuild indexes
- [ ] Monthly: Update statistics
- [ ] Quarterly: Archive old suggestions
- [ ] Quarterly: Review query performance
- [ ] On update: Verify EXX.json integrity
- [ ] On error: Check error logs for patterns
- [ ] After migration: Validate data consistency
- [ ] Monitor: Database size and query times
