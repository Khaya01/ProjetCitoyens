namespace ProjetCitoyens.Services.Activities.ActivityCreation;
using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Services.Activities.DTOs;
using ProjetCitoyens.Services.Activities.DTOs.Activity;

public interface IActivityRequestService
{
    Task<SubmitActivityRequestResult> SubmitAsync(
        SubmitActivityRequestCommandDTO command,
        CancellationToken cancellationToken = default);

    Task<VerifyEmailResult> VerifyEmailAsync(
        string token,
        CancellationToken cancellationToken = default);

    // Task ApproveAsync(
    //     int requestId,
    //     string adminUserId,
    //     CancellationToken cancellationToken = default);

    // Task RejectAsync(
    //     int requestId,
    //     string adminUserId,
    //     string reason,
    //     CancellationToken cancellationToken = default);
}