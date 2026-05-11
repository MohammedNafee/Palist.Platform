using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Pages1478423482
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
    /// Title
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Slug
    /// </summary>
    public string Slug { get; set; } = null!;

    /// <summary>
    /// Content
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Photo
    /// </summary>
    public string? Photo { get; set; }

    /// <summary>
    /// Files
    /// </summary>
    public string? Files { get; set; }

    /// <summary>
    /// Additional File
    /// </summary>
    public string? AdditionalFile { get; set; }

    /// <summary>
    /// Signin Required
    /// </summary>
    public int? SigninRequired { get; set; }

    /// <summary>
    /// With Share Functionality
    /// </summary>
    public bool? WithShareFunctionality { get; set; }

    /// <summary>
    /// With Messenger
    /// </summary>
    public bool? WithMessenger { get; set; }
}
