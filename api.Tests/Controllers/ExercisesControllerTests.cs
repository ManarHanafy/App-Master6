using api.Contracts.Common;
using api.Contracts.Exercises;
using api.Controllers;
using api.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace api.Tests.Controllers;

public class ExercisesControllerTests
{
    private readonly Mock<IExerciseService> _exerciseServiceMock = new();
    private readonly ExercisesController _sut;

    private static readonly PagedResponse<ExerciseListItemResponse> SampleCatalog =
        new(
            [
                new ExerciseListItemResponse(1, "Box Breathing", "box-breathing", null, "Anxiety & Stress Management", "beginner", "Calm the nervous system quickly", 3),
                new ExerciseListItemResponse(2, "Sleep Hygiene Checklist", "sleep-hygiene-checklist", null, "Sleep & Restorative Habits", "intermediate", "Improve anxiety-disrupted sleep", 0)
            ],
            1,
            20,
            2,
            1,
            false,
            false);

    private static readonly ExerciseDetailsResponse SampleExerciseDetails =
        new(
            1,
            "Box_Breathing_3min",
            "box-breathing-3min",
            "Box Breathing",
            "Calm the nervous system quickly",
            "Calm the nervous system quickly. Reduce anxiety in the moment",
            "Anxiety & Stress Management",
            "beginner",
            "Anxiety & Stress Management",
            3,
            null,
            null,
            [],
            [],
            "Frequency: During stress spikes or 1-2x daily",
            ["Calm the nervous system quickly", "Reduce anxiety in the moment"],
            [],
            [],
            ["Calm the nervous system quickly", "Reduce anxiety in the moment"],
            "During stress spikes or 1-2x daily",
            null,
            [],
            null,
            ["ANX", "STR"],
            "{}",
            false,
            false,
            true,
            DateTime.UtcNow,
            null);

    private static readonly List<SuggestedExerciseResponse> SampleSuggestedExercises =
    [
        new SuggestedExerciseResponse("Box_Breathing_3min", "Box_Breathing_3min", 1, "Box Breathing", "anx", 8, "8-10", "Calm the nervous system quickly")
    ];

    public ExercisesControllerTests()
    {
        _sut = new ExercisesController(_exerciseServiceMock.Object);
    }

    [Fact]
    public async Task GetAll_Returns200WithPagedCatalog()
    {
        var request = new ExerciseListQueryRequest();
        _exerciseServiceMock
            .Setup(s => s.GetAllAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(SampleCatalog);

        var result = await _sut.GetAll(request, CancellationToken.None) as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
        result.Value.Should().BeEquivalentTo(SampleCatalog);
    }

    [Fact]
    public async Task GetById_ExistingExercise_Returns200()
    {
        _exerciseServiceMock
            .Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(SampleExerciseDetails);

        var result = await _sut.GetById(1, CancellationToken.None) as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
        result.Value.Should().BeEquivalentTo(SampleExerciseDetails);
    }

    [Fact]
    public async Task GetById_NonExistentExercise_Returns404()
    {
        _exerciseServiceMock
            .Setup(s => s.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ExerciseDetailsResponse?)null);

        var result = await _sut.GetById(999, CancellationToken.None) as NotFoundObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task GetSuggested_Returns200WithSuggestions()
    {
        SetupAuthenticatedUser("1");
        _exerciseServiceMock
            .Setup(s => s.GetSuggestedExercisesAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(SampleSuggestedExercises);

        var result = await _sut.GetSuggested(CancellationToken.None) as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
        result.Value.Should().BeEquivalentTo(SampleSuggestedExercises);
    }

    [Fact]
    public async Task Update_ExistingSuggestion_Returns200()
    {
        SetupAuthenticatedUser("1");
        var request = new UpdateExerciseRequest("anx", 8, "8-10");
        var updated = new ExerciseResponse(1, "EX_ANX_01", "anx", 8, "8-10", 10);

        _exerciseServiceMock
            .Setup(s => s.UpdateAsync(1, 1, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updated);

        var result = await _sut.Update(1, request, CancellationToken.None) as OkObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task Update_InvalidParameter_Returns400()
    {
        SetupAuthenticatedUser("1");
        var request = new UpdateExerciseRequest("bad", 8, "8-10");

        var result = await _sut.Update(1, request, CancellationToken.None) as BadRequestObjectResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Delete_ExistingSuggestion_Returns204()
    {
        SetupAuthenticatedUser("1");

        _exerciseServiceMock
            .Setup(s => s.DeleteAsync(1, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.Delete(1, CancellationToken.None) as NoContentResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(204);
    }

    [Fact]
    public async Task DeleteByJournal_WithExistingSuggestions_Returns204()
    {
        SetupAuthenticatedUser("1");

        _exerciseServiceMock
            .Setup(s => s.DeleteByJournalAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        var result = await _sut.DeleteByJournal(10, CancellationToken.None) as NoContentResult;

        result.Should().NotBeNull();
        result!.StatusCode.Should().Be(204);
    }

    private void SetupAuthenticatedUser(string userId)
    {
        var identity = new ClaimsIdentity(new[] { new Claim("sub", userId) }, "Bearer");
        var principal = new ClaimsPrincipal(identity);
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }
}
