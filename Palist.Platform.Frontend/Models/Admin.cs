using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Admin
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
    public string Username { get; set; } = null!;

    /// <summary>
    /// Password
    /// </summary>
    public string Password { get; set; } = null!;

    /// <summary>
    /// Email
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// Phone
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// First Name
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Last Name
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Position
    /// </summary>
    public string? Position { get; set; }

    /// <summary>
    /// Language
    /// </summary>
    public int? LanguageId { get; set; }

    /// <summary>
    /// Country
    /// </summary>
    public int? Country { get; set; }

    /// <summary>
    /// Menu Style
    /// </summary>
    public string? MenuStyle { get; set; }

    /// <summary>
    /// Photo
    /// </summary>
    public string? Photo { get; set; }

    /// <summary>
    /// Dark Mode
    /// </summary>
    public bool? DarkMode { get; set; }
}
