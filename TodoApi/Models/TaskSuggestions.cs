using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

public record SuggestTasksRequest(
    [Required, MaxLength(1000, ErrorMessage = "goal can not be more than 1000 characters")] string Goal);

public record SuggestTasksResponse(List<string> Tasks);
