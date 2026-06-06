using api.Contracts.Exercises;
using api.Contracts.Common;

namespace api.Services;

public interface IExerciseService
{
    Task<PagedResponse<ExerciseListItemResponse>> GetAllAsync(ExerciseListQueryRequest request, CancellationToken cancellationToken = default);
    Task<ExerciseDetailsResponse?> GetByIdAsync(int exerciseId, CancellationToken cancellationToken = default);
    Task<ExerciseDetailsResponse?> GetByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);
    Task<List<SuggestedExerciseResponse>> GetSuggestedExercisesAsync(int userId, CancellationToken cancellationToken = default);
    Task<ExerciseResponse?> UpdateAsync(int userId, int exerciseId, UpdateExerciseRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int userId, int exerciseId, CancellationToken cancellationToken = default);
    Task<int> DeleteByJournalAsync(int userId, int journalId, CancellationToken cancellationToken = default);
}
