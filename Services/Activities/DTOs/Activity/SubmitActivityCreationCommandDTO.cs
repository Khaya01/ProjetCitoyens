
using Microsoft.AspNetCore.Components.Forms;

namespace ProjetCitoyens.Services.Activities.DTOs.Activity;
public sealed record SubmitActivityCreationCommandDTO(
    string ActivityName,
    DateTime ActivityDate,
    int ActivityPlaces,
    string ActivityDescription,
    IBrowserFile ActivityImage,
    IReadOnlyList<IBrowserFile> AdditionalDocuments,
    string? ActivityLocation,
    decimal? Latitude,
    decimal? Longitude);
    