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

    public int ActivityPlaces { get; set; }

    public string? Location { get; set; }

    public string ActivityDescription { get; set; } = null!;

    public string ActivityImage { get; set; } = null!;

    public string Status { get; set; } = null!;

    public bool EmailVerified { get; set; }

    public DateTime? EmailVerifiedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? ReviewedAtUtc { get; set; }

    public string? ReviewedByUserId { get; set; }

    public string? RejectionReason { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public virtual ICollection<ActivityRequestDocument> ActivityRequestDocuments { get; set; } = new List<ActivityRequestDocument>();
}
