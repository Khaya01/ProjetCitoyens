namespace ProjetCitoyens.Services.Email;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
public interface IEmailSendingService
{       
    Task SendActivityCreationVerificationAsync(
        string email,
        string firstName,
        string verificationUrl,
        CancellationToken cancellationToken);

    Task SendInscriptionVerificationAsync(
        string email,
        string firstName,
        string activityName,
        string verificationUrl,
        CancellationToken cancellationToken);

    Task SendActivityReminderAsync(
        string email,
        string firstName,
        string activityName,
        DateTime activityDate,
        string activityLocation,
        string statusTitle,
        string details,
        CancellationToken cancellationToken);

    Task SendActivityReminderAsync(
    string email,
    string firstName,
    string activityName,
    DateTime activityDate,
    string activityLocation,
    IEnumerable<string> participants,
    CancellationToken cancellationToken);

    Task SendActivityStatusAsync(
        string email,
        string activityName,
        string statusTitle,
        string details,
        CancellationToken cancellationToken);
}