# Frontend Exercise Integration Guide

## 🎯 Quick Start - Frontend Implementation

### **Installation & Setup**

```typescript
// 1. Install dependencies
npm install axios  // or use fetch, got, etc.

// 2. Create Exercise Service
// services/exerciseService.ts

import axios from 'axios';

const API_BASE = 'https://api.yourapp.com';
const headers = {
  'Authorization': `Bearer ${localStorage.getItem('token')}`,
  'Content-Type': 'application/json'
};

export const exerciseService = {
  // Search exercises
  searchExercises(params: {
	pageNumber?: number;
	pageSize?: number;
	search?: string;
	category?: string;
	difficulty?: string;
	sortBy?: string;
	sortDirection?: string;
  }) {
	return axios.get(`${API_BASE}/api/exercises`, { 
	  params,
	  headers 
	});
  },

  // Get exercise by ID
  getExerciseById(id: number) {
	return axios.get(`${API_BASE}/api/exercises/${id}`, { headers });
  },

  // Get exercise by external ID/name
  getExerciseByExternalId(externalId: string) {
	return axios.get(`${API_BASE}/api/exercises/id-name/${externalId}`, { headers });
  },

  // Get user's suggested exercises
  getSuggestedExercises() {
	return axios.get(`${API_BASE}/api/exercises/suggested`, { headers });
  },

  // Update suggested exercise
  updateSuggestedExercise(id: number, data: {
	parameter?: string;
	score?: number;
	scoreRange?: string;
  }) {
	return axios.put(`${API_BASE}/api/exercises/${id}`, data, { headers });
  },

  // Delete suggested exercise
  deleteSuggestedExercise(id: number) {
	return axios.delete(`${API_BASE}/api/exercises/${id}`, { headers });
  },

  // Delete all exercises for a journal
  deleteJournalExercises(journalId: number) {
	return axios.delete(`${API_BASE}/api/exercises/journal/${journalId}`, { headers });
  }
};
```

---

## 🔍 Exercise Search Implementation

### **React Component Example**

```typescript
// components/ExerciseBrowser.tsx

import React, { useState, useEffect } from 'react';
import { exerciseService } from '../services/exerciseService';

interface Exercise {
  id: number;
  name: string;
  slug: string;
  category: string;
  difficulty: string;
  durationMinutes: number;
  shortDescription: string;
  thumbnailUrl: string;
}

interface SearchParams {
  pageNumber: number;
  pageSize: number;
  search: string;
  category: string;
  difficulty: string;
  sortBy: string;
  sortDirection: string;
}

export const ExerciseBrowser: React.FC = () => {
  const [exercises, setExercises] = useState<Exercise[]>([]);
  const [loading, setLoading] = useState(false);
  const [totalPages, setTotalPages] = useState(0);
  const [params, setParams] = useState<SearchParams>({
	pageNumber: 1,
	pageSize: 20,
	search: '',
	category: '',
	difficulty: '',
	sortBy: 'name',
	sortDirection: 'asc'
  });

  // Fetch exercises
  useEffect(() => {
	fetchExercises();
  }, [params]);

  const fetchExercises = async () => {
	try {
	  setLoading(true);
	  const response = await exerciseService.searchExercises(params);

	  setExercises(response.data.items);
	  setTotalPages(response.data.totalPages);

	} catch (error) {
	  console.error('Failed to fetch exercises:', error);
	} finally {
	  setLoading(false);
	}
  };

  // Handle search
  const handleSearch = (searchTerm: string) => {
	setParams({ ...params, search: searchTerm, pageNumber: 1 });
  };

  // Handle filter
  const handleFilterChange = (filterKey: keyof SearchParams, value: string) => {
	setParams({ 
	  ...params, 
	  [filterKey]: value, 
	  pageNumber: 1  // Reset to first page
	});
  };

  // Handle pagination
  const handlePageChange = (pageNumber: number) => {
	setParams({ ...params, pageNumber });
  };

  // Handle sort
  const handleSort = (sortBy: string, sortDirection: string) => {
	setParams({ ...params, sortBy, sortDirection });
  };

  return (
	<div className="exercise-browser">
	  {/* SEARCH HEADER */}
	  <div className="search-section">
		<input
		  type="text"
		  placeholder="Search exercises... (e.g., 'breathing', 'anxiety')"
		  value={params.search}
		  onChange={(e) => handleSearch(e.target.value)}
		  className="search-input"
		/>
	  </div>

	  {/* FILTERS */}
	  <div className="filters-section">
		<div className="filter-group">
		  <label>Category</label>
		  <select 
			value={params.category}
			onChange={(e) => handleFilterChange('category', e.target.value)}
		  >
			<option value="">All Categories</option>
			<option value="Anxiety Management">Anxiety Management</option>
			<option value="Depression Support">Depression Support</option>
			<option value="Stress Management">Stress Management</option>
			<option value="Sleep & Restorative">Sleep & Restorative</option>
			<option value="Social Connection">Social Connection</option>
		  </select>
		</div>

		<div className="filter-group">
		  <label>Difficulty</label>
		  <select 
			value={params.difficulty}
			onChange={(e) => handleFilterChange('difficulty', e.target.value)}
		  >
			<option value="">All Levels</option>
			<option value="beginner">Beginner</option>
			<option value="intermediate">Intermediate</option>
			<option value="advanced">Advanced</option>
		  </select>
		</div>

		<div className="filter-group">
		  <label>Sort By</label>
		  <select 
			value={params.sortBy}
			onChange={(e) => handleFilterChange('sortBy', e.target.value)}
		  >
			<option value="name">Name</option>
			<option value="duration">Duration</option>
			<option value="difficulty">Difficulty</option>
			<option value="category">Category</option>
			<option value="createdat">Newest</option>
		  </select>
		</div>

		<div className="filter-group">
		  <label>Order</label>
		  <select 
			value={params.sortDirection}
			onChange={(e) => handleFilterChange('sortDirection', e.target.value)}
		  >
			<option value="asc">Ascending</option>
			<option value="desc">Descending</option>
		  </select>
		</div>
	  </div>

	  {/* LOADING STATE */}
	  {loading && <div className="loading">Loading exercises...</div>}

	  {/* EXERCISE LIST */}
	  {!loading && exercises.length > 0 && (
		<div className="exercises-grid">
		  {exercises.map((exercise) => (
			<ExerciseCard 
			  key={exercise.id} 
			  exercise={exercise}
			  onViewDetails={() => handleViewDetails(exercise)}
			/>
		  ))}
		</div>
	  )}

	  {/* EMPTY STATE */}
	  {!loading && exercises.length === 0 && (
		<div className="empty-state">
		  <p>No exercises found. Try adjusting your filters.</p>
		</div>
	  )}

	  {/* PAGINATION */}
	  {totalPages > 1 && (
		<div className="pagination">
		  {Array.from({ length: totalPages }, (_, i) => i + 1).map((page) => (
			<button
			  key={page}
			  className={page === params.pageNumber ? 'active' : ''}
			  onClick={() => handlePageChange(page)}
			>
			  {page}
			</button>
		  ))}
		</div>
	  )}
	</div>
  );
};

interface ExerciseCardProps {
  exercise: Exercise;
  onViewDetails: () => void;
}

const ExerciseCard: React.FC<ExerciseCardProps> = ({ exercise, onViewDetails }) => {
  return (
	<div className="exercise-card">
	  <img src={exercise.thumbnailUrl} alt={exercise.name} />
	  <div className="card-content">
		<h3>{exercise.name}</h3>
		<p className="category">{exercise.category}</p>
		<p className="description">{exercise.shortDescription}</p>

		<div className="card-meta">
		  <span className="difficulty">{exercise.difficulty}</span>
		  <span className="duration">{exercise.durationMinutes} min</span>
		</div>

		<button 
		  className="btn-details"
		  onClick={onViewDetails}
		>
		  View Details
		</button>
	  </div>
	</div>
  );
};

const handleViewDetails = async (exercise: Exercise) => {
  // Show modal or navigate to details page
  try {
	const response = await exerciseService.getExerciseByExternalId(exercise.slug);
	showExerciseModal(response.data);
  } catch (error) {
	console.error('Failed to load exercise details:', error);
  }
};

const showExerciseModal = (exercise: any) => {
  // Render modal with full exercise details
  console.log('Showing exercise:', exercise);
};
```

---

## 💡 Suggested Exercises Widget

### **React Component**

```typescript
// components/SuggestedExercisesWidget.tsx

import React, { useState, useEffect } from 'react';
import { exerciseService } from '../services/exerciseService';

interface SuggestedExercise {
  exerciseCode: string;
  exerciseId: number;
  exerciseName: string;
  parameter: string;
  score: number;
  scoreRange: string;
  reason: string;
}

export const SuggestedExercisesWidget: React.FC = () => {
  const [suggestions, setSuggestions] = useState<SuggestedExercise[]>([]);
  const [loading, setLoading] = useState(true);
  const [editingId, setEditingId] = useState<number | null>(null);

  useEffect(() => {
	loadSuggestions();
  }, []);

  const loadSuggestions = async () => {
	try {
	  setLoading(true);
	  const response = await exerciseService.getSuggestedExercises();
	  setSuggestions(response.data);
	} catch (error) {
	  console.error('Failed to load suggestions:', error);
	} finally {
	  setLoading(false);
	}
  };

  const handleStartExercise = (exerciseName: string) => {
	// Navigate to exercise execution page
	window.location.href = `/exercises/${exerciseName}`;
  };

  const handleViewDetails = async (externalId: string) => {
	try {
	  const response = await exerciseService.getExerciseByExternalId(externalId);
	  showDetailModal(response.data);
	} catch (error) {
	  console.error('Failed to load details:', error);
	}
  };

  const handleRemove = async (id: number) => {
	if (!window.confirm('Remove this suggestion?')) return;

	try {
	  await exerciseService.deleteSuggestedExercise(id);
	  setSuggestions(suggestions.filter(s => s.exerciseId !== id));
	} catch (error) {
	  console.error('Failed to remove suggestion:', error);
	}
  };

  const handleUpdate = async (id: number, updates: any) => {
	try {
	  await exerciseService.updateSuggestedExercise(id, updates);
	  setEditingId(null);
	  await loadSuggestions(); // Refresh
	} catch (error) {
	  console.error('Failed to update suggestion:', error);
	}
  };

  if (loading) return <div className="widget-loading">Loading suggestions...</div>;

  if (suggestions.length === 0) {
	return (
	  <div className="widget-empty">
		<p>No suggestions yet. Submit a journal or chat to get recommendations.</p>
	  </div>
	);
  }

  return (
	<div className="suggested-exercises-widget">
	  <h2>Recommended for You</h2>

	  <div className="suggestions-list">
		{suggestions.map((suggestion) => (
		  <SuggestionCard
			key={suggestion.exerciseId}
			suggestion={suggestion}
			isEditing={editingId === suggestion.exerciseId}
			onStartExercise={() => handleStartExercise(suggestion.exerciseCode)}
			onViewDetails={() => handleViewDetails(suggestion.exerciseCode)}
			onEdit={() => setEditingId(suggestion.exerciseId)}
			onUpdate={(updates) => handleUpdate(suggestion.exerciseId, updates)}
			onRemove={() => handleRemove(suggestion.exerciseId)}
		  />
		))}
	  </div>
	</div>
  );
};

interface SuggestionCardProps {
  suggestion: SuggestedExercise;
  isEditing: boolean;
  onStartExercise: () => void;
  onViewDetails: () => void;
  onEdit: () => void;
  onUpdate: (updates: any) => void;
  onRemove: () => void;
}

const SuggestionCard: React.FC<SuggestionCardProps> = ({
  suggestion,
  isEditing,
  onStartExercise,
  onViewDetails,
  onEdit,
  onUpdate,
  onRemove
}) => {
  const [score, setScore] = useState(suggestion.score);
  const [parameter, setParameter] = useState(suggestion.parameter);

  const handleSave = () => {
	onUpdate({ score, parameter, scoreRange: suggestion.scoreRange });
  };

  const parameterLabel = {
	'ANX': '😰 Anxiety',
	'DEP': '😢 Depression',
	'STR': '😤 Stress',
	'SLP': '😴 Sleep',
	'SOC': '👥 Social',
	'CDT': '🧠 Thinking',
	'SAFE': '🛡️ Safety',
	'ENG': '✨ Engagement'
  }[suggestion.parameter] || suggestion.parameter;

  return (
	<div className="suggestion-card">
	  <div className="card-header">
		<div className="exercise-info">
		  <h3>{suggestion.exerciseName}</h3>
		  <p className="reason">{suggestion.reason}</p>
		</div>

		<div className="parameter-badge">
		  {parameterLabel}
		  <span className="score">{suggestion.score}/21</span>
		</div>
	  </div>

	  {!isEditing ? (
		<div className="card-actions">
		  <button 
			className="btn-start"
			onClick={onStartExercise}
		  >
			▶ Start Now
		  </button>

		  <button 
			className="btn-details"
			onClick={onViewDetails}
		  >
			ℹ Details
		  </button>

		  <button 
			className="btn-edit"
			onClick={onEdit}
		  >
			✏ Edit
		  </button>

		  <button 
			className="btn-remove"
			onClick={onRemove}
		  >
			✕ Remove
		  </button>
		</div>
	  ) : (
		<div className="card-edit-form">
		  <div className="form-group">
			<label>Parameter</label>
			<input 
			  type="text"
			  value={parameter}
			  onChange={(e) => setParameter(e.target.value.toUpperCase())}
			  placeholder="ANX, DEP, STR, SLP, SOC, CDT, SAFE, ENG"
			/>
		  </div>

		  <div className="form-group">
			<label>Score ({score})</label>
			<input 
			  type="range"
			  min="0"
			  max="21"
			  value={score}
			  onChange={(e) => setScore(parseInt(e.target.value))}
			/>
		  </div>

		  <div className="form-actions">
			<button className="btn-save" onClick={handleSave}>
			  ✓ Save
			</button>
			<button className="btn-cancel" onClick={() => handleSave()}>
			  ✕ Cancel
			</button>
		  </div>
		</div>
	  )}
	</div>
  );
};

const showDetailModal = (exercise: any) => {
  console.log('Exercise Details:', exercise);
  // Implement modal display
};
```

---

## 📝 Journal Submission with Suggestions

### **React Component**

```typescript
// components/JournalSubmission.tsx

import React, { useState } from 'react';
import axios from 'axios';

interface SuggestedExercise {
  exerciseCode: string;
  exerciseName: string;
  parameter: string;
  score: number;
  reason: string;
}

export const JournalSubmission: React.FC = () => {
  const [journalText, setJournalText] = useState('');
  const [loading, setLoading] = useState(false);
  const [suggestions, setSuggestions] = useState<SuggestedExercise[]>([]);
  const [submitted, setSubmitted] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
	e.preventDefault();

	if (!journalText.trim()) {
	  alert('Please write something in your journal.');
	  return;
	}

	try {
	  setLoading(true);

	  // Submit journal
	  const response = await axios.post(
		'https://api.yourapp.com/api/journals',
		{ journalText },
		{
		  headers: {
			'Authorization': `Bearer ${localStorage.getItem('token')}`,
			'Content-Type': 'application/json'
		  }
		}
	  );

	  // Extract suggestions from response
	  const { suggestedExercises, riskLevel } = response.data;

	  setSuggestions(suggestedExercises || []);
	  setSubmitted(true);

	  // Show notification
	  showNotification(
		riskLevel === 'crisis' ? 'warning' : 'success',
		`Journal submitted. Risk level: ${riskLevel}`
	  );

	  // Clear form
	  setJournalText('');

	} catch (error) {
	  console.error('Failed to submit journal:', error);
	  showNotification('error', 'Failed to submit journal. Please try again.');
	} finally {
	  setLoading(false);
	}
  };

  return (
	<div className="journal-submission">
	  <form onSubmit={handleSubmit}>
		<textarea
		  value={journalText}
		  onChange={(e) => setJournalText(e.target.value)}
		  placeholder="Write about your day, feelings, and experiences..."
		  rows={6}
		  disabled={loading}
		  className="journal-input"
		/>

		<button 
		  type="submit" 
		  disabled={loading || !journalText.trim()}
		  className="btn-submit"
		>
		  {loading ? 'Analyzing...' : 'Submit Journal'}
		</button>
	  </form>

	  {/* SUGGESTIONS DISPLAY */}
	  {submitted && suggestions.length > 0 && (
		<div className="suggestions-result">
		  <h3>✨ Recommended Exercises</h3>
		  <p>Based on your journal, here are some exercises that might help:</p>

		  <div className="suggestions-grid">
			{suggestions.map((ex) => (
			  <div key={ex.exerciseCode} className="suggestion-item">
				<h4>{ex.exerciseName}</h4>
				<p className="parameter">{ex.parameter}</p>
				<p className="reason">{ex.reason}</p>
				<p className="score">Score: {ex.score}</p>

				<button 
				  className="btn-start-now"
				  onClick={() => window.location.href = `/exercises/${ex.exerciseCode}`}
				>
				  Start Now
				</button>
			  </div>
			))}
		  </div>
		</div>
	  )}

	  {submitted && suggestions.length === 0 && (
		<div className="no-suggestions">
		  <p>No new exercise recommendations at this time.</p>
		</div>
	  )}
	</div>
  );
};

const showNotification = (type: 'success' | 'error' | 'warning', message: string) => {
  // Implement toast/notification
  console.log(`[${type.toUpperCase()}] ${message}`);
};
```

---

## 🎬 Chat with Exercises

### **Chat Component with Exercise Integration**

```typescript
// components/ChatExercises.tsx

import React, { useState } from 'react';
import axios from 'axios';

export const ChatWithExercises: React.FC<{ chatId: number }> = ({ chatId }) => {
  const [suggestions, setSuggestions] = useState<any[]>([]);
  const [showingResults, setShowingResults] = useState(false);

  const handleEndChat = async () => {
	try {
	  const response = await axios.post(
		`https://api.yourapp.com/api/chats/${chatId}/summarize`,
		{},
		{
		  headers: {
			'Authorization': `Bearer ${localStorage.getItem('token')}`
		  }
		}
	  );

	  const { summary, suggestedExercises } = response.data;

	  setSuggestions(suggestedExercises);
	  setShowingResults(true);

	  // Show summary modal
	  showSummaryModal(summary, suggestedExercises);

	} catch (error) {
	  console.error('Failed to end chat:', error);
	}
  };

  return (
	<div className="chat-container">
	  {/* Chat messages here */}

	  <button onClick={handleEndChat} className="btn-end-chat">
		End Chat & Get Exercises
	  </button>
	</div>
  );
};

const showSummaryModal = (summary: string, exercises: any[]) => {
  console.log('Summary:', summary);
  console.log('Suggested Exercises:', exercises);
};
```

---

## 🎨 CSS Styles

```css
/* Exercise Browser */
.exercise-browser {
  padding: 20px;
}

.search-section {
  margin-bottom: 20px;
}

.search-input {
  width: 100%;
  padding: 12px;
  font-size: 16px;
  border: 2px solid #e0e0e0;
  border-radius: 8px;
  transition: border-color 0.3s;
}

.search-input:focus {
  outline: none;
  border-color: #4a90e2;
}

.filters-section {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 15px;
  margin-bottom: 20px;
}

.filter-group {
  display: flex;
  flex-direction: column;
}

.filter-group label {
  font-weight: 600;
  margin-bottom: 5px;
  color: #333;
}

.filter-group select {
  padding: 8px;
  border: 1px solid #e0e0e0;
  border-radius: 6px;
  font-size: 14px;
}

.exercises-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 20px;
  margin-bottom: 30px;
}

.exercise-card {
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  overflow: hidden;
  transition: transform 0.3s, box-shadow 0.3s;
  cursor: pointer;
}

.exercise-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.exercise-card img {
  width: 100%;
  height: 200px;
  object-fit: cover;
}

.card-content {
  padding: 15px;
}

.card-content h3 {
  margin: 0 0 5px 0;
  color: #333;
}

.category {
  color: #666;
  font-size: 12px;
  margin: 5px 0;
}

.description {
  color: #555;
  font-size: 14px;
  margin: 10px 0;
  line-height: 1.4;
}

.card-meta {
  display: flex;
  gap: 10px;
  margin-top: 10px;
  font-size: 12px;
}

.difficulty {
  background: #f0f0f0;
  padding: 4px 8px;
  border-radius: 4px;
  color: #666;
}

.duration {
  background: #e3f2fd;
  padding: 4px 8px;
  border-radius: 4px;
  color: #1976d2;
}

.btn-details {
  width: 100%;
  margin-top: 10px;
  padding: 8px;
  background: #4a90e2;
  color: white;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
}

.btn-details:hover {
  background: #357abd;
}

/* Suggested Exercises Widget */
.suggested-exercises-widget {
  padding: 20px;
  background: #f9f9f9;
  border-radius: 8px;
}

.suggested-exercises-widget h2 {
  margin-top: 0;
  color: #333;
}

.suggestions-list {
  display: flex;
  flex-direction: column;
  gap: 15px;
}

.suggestion-card {
  background: white;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 15px;
  transition: box-shadow 0.3s;
}

.suggestion-card:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 15px;
}

.exercise-info h3 {
  margin: 0;
  color: #333;
  font-size: 18px;
}

.reason {
  color: #666;
  font-size: 14px;
  margin: 5px 0 0 0;
}

.parameter-badge {
  background: #e3f2fd;
  padding: 8px 12px;
  border-radius: 6px;
  text-align: center;
  font-size: 12px;
  min-width: 80px;
}

.score {
  display: block;
  font-weight: 600;
  color: #1976d2;
  font-size: 14px;
  margin-top: 4px;
}

.card-actions {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.btn-start, .btn-details, .btn-edit, .btn-remove {
  flex: 1;
  min-width: 100px;
  padding: 8px;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 12px;
  font-weight: 600;
  transition: all 0.3s;
}

.btn-start {
  background: #4caf50;
  color: white;
}

.btn-start:hover {
  background: #388e3c;
}

.btn-details {
  background: #2196f3;
  color: white;
}

.btn-details:hover {
  background: #1565c0;
}

.btn-edit {
  background: #ff9800;
  color: white;
}

.btn-edit:hover {
  background: #e65100;
}

.btn-remove {
  background: #f44336;
  color: white;
}

.btn-remove:hover {
  background: #c62828;
}

/* Pagination */
.pagination {
  display: flex;
  gap: 5px;
  justify-content: center;
  margin-top: 20px;
}

.pagination button {
  padding: 8px 12px;
  border: 1px solid #e0e0e0;
  background: white;
  cursor: pointer;
  border-radius: 4px;
  transition: all 0.3s;
}

.pagination button.active {
  background: #4a90e2;
  color: white;
  border-color: #4a90e2;
}

.pagination button:hover {
  border-color: #4a90e2;
}

/* Loading & Empty States */
.loading, .widget-loading {
  text-align: center;
  padding: 40px 20px;
  color: #666;
  font-size: 16px;
}

.empty-state, .widget-empty {
  text-align: center;
  padding: 40px 20px;
  color: #999;
  background: #f9f9f9;
  border-radius: 8px;
}

.no-suggestions {
  text-align: center;
  padding: 20px;
  color: #666;
  margin-top: 20px;
}

@media (max-width: 768px) {
  .exercises-grid {
	grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  }

  .filters-section {
	grid-template-columns: 1fr;
  }

  .card-actions {
	flex-direction: column;
  }

  .btn-start, .btn-details, .btn-edit, .btn-remove {
	width: 100%;
  }
}
```

---

## 🔄 Data Flow Diagram

```
FRONTEND USER INTERACTION
		↓
	[Search]  [Journal]  [Chat]  [Suggested]
		↓         ↓         ↓          ↓
		└─────────┼─────────┼──────────┘
				  ↓
			API CALL
				  ↓
	┌─────────────────────────────────┐
	│  BACKEND PROCESSING             │
	│                                 │
	│  1. Authorization Check         │
	│  2. Input Validation            │
	│  3. Database Query/Analysis     │
	│  4. AI Processing (if needed)   │
	│  5. Response Building           │
	└─────────────────────────────────┘
				  ↓
			API RESPONSE
				  ↓
	┌──────────────────────────┐
	│  FRONTEND DISPLAY        │
	│  - Load states           │
	│  - Render data           │
	│  - Handle interactions   │
	│  - Update UI             │
	└──────────────────────────┘
```

---

## ✅ Checklist for Frontend Implementation

- [ ] Create `exerciseService.ts` with all API methods
- [ ] Build `ExerciseBrowser` component with search and filters
- [ ] Build `SuggestedExercisesWidget` component
- [ ] Integrate `JournalSubmission` component
- [ ] Add CSS styles (or use CSS framework)
- [ ] Handle error states and loading indicators
- [ ] Add authentication headers to all requests
- [ ] Test search, filtering, and pagination
- [ ] Test suggested exercises display
- [ ] Test exercise details modal
- [ ] Test edit/update functionality
- [ ] Test delete functionality
- [ ] Mobile responsiveness
- [ ] Performance optimization (lazy loading, pagination)
- [ ] Analytics tracking (optional)
