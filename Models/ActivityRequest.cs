using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class ActivityRequest
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string UserFirstName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string ActivityName { get; set; } = null!;

    public DateTime ActivityDate { get; set; }

    public string? Location { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public ActivityRequestStatus Status { get; set; }

    public bool EmailVerified { get; set; }

    public DateTime? EmailVerifiedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? ReviewedAtUtc { get; set; }

    public string? ReviewedByUserId { get; set; }

    public string? RejectionReason { get; set; }
}
