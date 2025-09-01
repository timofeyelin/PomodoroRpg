using PomodoroRpg.Domain.Enums;

public sealed record CreateGoalRequest(
    string Title,
    string? Description,
    TimeSpan TargetDuration,
    DifficultiesTypes Difficulty
);