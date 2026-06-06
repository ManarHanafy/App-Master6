using Microsoft.AspNetCore.Authorization;
using api.Contracts.Common;
using api.Extensions;

namespace api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ExercisesController(IExerciseService exerciseService) : ControllerBase
{
    private static readonly string[] _validParameters = ["anx", "dep", "str", "slp", "soc", "cdt", "safe", "eng"];

    [HttpGet]
    [Authorize(Policy = "ExercisesRead")]
    [ProducesResponseType(typeof(PagedResponse<ExerciseListItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll([FromQuery] ExerciseListQueryRequest request, CancellationToken cancellationToken)
    {
        var exercises = await exerciseService.GetAllAsync(request, cancellationToken);
        return Ok(exercises);
    }

    [HttpGet("{exerciseId:int}")]
    [Authorize(Policy = "ExercisesRead")]
    [ProducesResponseType(typeof(ExerciseDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int exerciseId, CancellationToken cancellationToken)
    {
        var exercise = await exerciseService.GetByIdAsync(exerciseId, cancellationToken);
        return exercise is null ? NotFound(new { error = $"Exercise {exerciseId} not found." }) : Ok(exercise);
    }

    [HttpGet("id-name/{idName}")]
    [Authorize(Policy = "ExercisesRead")]
    [ProducesResponseType(typeof(ExerciseDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByExternalId(string idName, CancellationToken cancellationToken)
    {
        var exercise = await exerciseService.GetByExternalIdAsync(idName, cancellationToken);
        return exercise is null ? NotFound(new { error = $"Exercise {idName} not found." }) : Ok(exercise);
    }

    [HttpGet("suggested")]
    [Authorize(Policy = "ExercisesRead")]
    [ProducesResponseType(typeof(List<SuggestedExerciseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetSuggested(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
            return Unauthorized(new { error = "Invalid token claims." });

        var suggestions = await exerciseService.GetSuggestedExercisesAsync(userId.Value, cancellationToken);
        return Ok(suggestions);
    }

    [HttpPut("{exerciseId:int}")]
    [Authorize(Policy = "ExercisesWrite")]
    [ProducesResponseType(typeof(ExerciseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int exerciseId, [FromBody] UpdateExerciseRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
            return Unauthorized(new { error = "Invalid token claims." });

        if (string.IsNullOrWhiteSpace(request.Parameter) || !_validParameters.Contains(request.Parameter.Trim().ToLowerInvariant()))
            return BadRequest(new { error = $"Invalid parameter '{request.Parameter}'. Valid codes: {string.Join(", ", _validParameters)}" });

        var updated = await exerciseService.UpdateAsync(userId.Value, exerciseId, request, cancellationToken);
        return updated is null ? NotFound(new { error = $"Exercise {exerciseId} not found." }) : Ok(updated);
    }

    [HttpDelete("{exerciseId:int}")]
    [Authorize(Policy = "ExercisesDelete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int exerciseId, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
            return Unauthorized(new { error = "Invalid token claims." });

        var deleted = await exerciseService.DeleteAsync(userId.Value, exerciseId, cancellationToken);
        return deleted ? NoContent() : NotFound(new { error = $"Exercise {exerciseId} not found." });
    }

    [HttpDelete("journal/{journalId:int}")]
    [Authorize(Policy = "ExercisesDelete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteByJournal(int journalId, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
            return Unauthorized(new { error = "Invalid token claims." });

        var deletedCount = await exerciseService.DeleteByJournalAsync(userId.Value, journalId, cancellationToken);
        return deletedCount == 0
            ? NotFound(new { error = $"No exercises found for journal {journalId}." })
            : NoContent();
    }
}
