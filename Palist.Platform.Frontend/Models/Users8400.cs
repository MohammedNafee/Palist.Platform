using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Users8400
{
    /// <summary>
    /// ID
    /// </summary>
    public int Id { get; set; }

    public DateTime? DateModified { get; set; }

    public int AdminAddId { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime TimeStamp { get; set; }

    public bool Deleted { get; set; }

    public bool Restricted { get; set; }

    /// <summary>
    /// Username
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Password
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Email Address
    /// </summary>
    public string? EmailAddress { get; set; }

    /// <summary>
    /// Profile Photo
    /// </summary>
    public string? ProfilePhoto { get; set; }

    /// <summary>
    /// Active
    /// </summary>
    public bool? Active { get; set; }

    /// <summary>
    /// Full Name
    /// </summary>
    public string? FullName { get; set; }

    public string? FullNameEn { get; set; }

    /// <summary>
    /// Date of Birth
    /// </summary>
    public DateOnly? DateOfBirth { get; set; }

    /// <summary>
    /// Province
    /// </summary>
    public int? Province { get; set; }

    /// <summary>
    /// Id Number
    /// </summary>
    public int? IdNumber { get; set; }

    /// <summary>
    /// Gender
    /// </summary>
    public int? Gender { get; set; }

    /// <summary>
    /// Employment Status
    /// </summary>
    public int? EmploymentStatus { get; set; }

    /// <summary>
    /// Organisation
    /// </summary>
    public string? Organisation { get; set; }

    /// <summary>
    /// Business type
    /// </summary>
    public int? BusinessType { get; set; }

    /// <summary>
    /// work nature
    /// </summary>
    public string? WorkNature { get; set; }
}
