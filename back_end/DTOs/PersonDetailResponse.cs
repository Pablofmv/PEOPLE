namespace DTOs;

public record PersonDetailResponse(
    Guid Id,
    string Name,
    string Notes,
    string AiSummary
);