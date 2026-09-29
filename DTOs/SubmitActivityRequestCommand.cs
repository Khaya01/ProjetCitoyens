public sealed record SubmitActivityRequestCommand(
    string UserName,
    string UserFirstName,
    string Email,
    string ActivityName,
    DateTime ActivityDate,
    int ActivityPlaces,
    string ActivityDescription,
    string ActivityImage,
    string? ActivityLocation,
    decimal? Latitude,
    decimal? Longitude);
    