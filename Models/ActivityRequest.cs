using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

[Table("activity_request")]
public partial class ActivityRequest
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;
    public string UserFirstName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string ActivityName { get; set; } = string.Empty;
    public DateTime ActivityDate { get; set; }
    public int ActivityPlaces { get; set; }
    public string ActivityDescription { get; set; } = string.Empty;
    public string ActivityImage { get; set; } = string.Empty;

    public ActivityRequestStatus Status { get; set; }

    public bool EmailVerified { get; set; }
    public DateTime? EmailVerifiedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }

    public string? ReviewedByUserId { get; set; }
    public string? RejectionReason { get; set; }
}